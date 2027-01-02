# Stage 5 — Paladin Class for Strength

Approved 2026-12-28; final plan only (no code/assets). Replaces `class_3` with Paladin using
Strength + Standard gear. Builds on Stage 1 (names/tooltips), Stage 3 (shared shield/heal
feedback), and Stage 4 (roster/loadout views).

### 5.1 Roster and docs

- `Classes.All[2]`: `id = "paladin"`, `name = "Paladin (Strength)"`,
  `affinity = Affinity.Strength`, description `"Shields, holy fire and self-healing; turns defense
  and blocked blows into damage."`
- Migrate old saves: normalize `activeClass`/`run.classId` `"class_3"` to `"paladin"` in
  `Classes.Find`/`OrDefault` or the load paths (`GameController.Start`/`Equipment.Prepare`);
  `Skills.Unlearned` must use the normalized id so old runs offer Paladin skills. Keep three cards.
- Implementation docs: new `ClassDesign/Paladin.md`; update `classes.md`, `design.md`, `items.md`; move
  Juggernaut/Ironclad to planned notes.

### 5.2 Skill kit (initial numbers; tune after playtest)

Effects live in `PaladinBattle.cs`; Strength uses Strength + Standard items. Shield/heal math uses
shared `AddShield`/`Heal` and Stage 3 feedback. Radiant Ward is strictly in-battle: hooks
`Battle.Heal`, never `RunRules.Heal`, so Chance Space healers, potions, and other out-of-battle
healing never grant shield.

| Base skill | Rarity / ranks | Effect per rank |
|---|---|---|
| **Sacred Shield** | Common, 3 | At battle start, gain a shield equal to 10% / 14% / 18% of max HP. |
| **Lay on Hands** | Common, 3 | Once per battle, when below 50% HP (including at battle start), heal 12% / 16% / 20% of max HP. |
| **Crusader's Smite** | Common, 3 | Attacks have a 20% / 25% / 30% chance to deal +30% / +40% / +50% damage and gain a shield of 3% / 4% / 5% max HP. |
| **Consecration** | Common, 3 | At the start of each round while shielded, deal damage split equally across all enemies equal to 40% / 55% / 70% of attack plus 150% of defense, with per-target defense mitigation scaled by 1/N. |
| **Aegis of Faith** | Uncommon, 3 | While you have a shield, take 8% / 12% / 16% less damage. |
| **Retribution** | Uncommon, 3 | When your shield absorbs damage from an attack, deal 35% / 50% / 65% of your attack to the attacker. |
| **Devout Strike** | Uncommon, 3 | Every 4th / 3rd / 2nd landed attack you make heals you for 4% / 5% / 6% of max HP. |
| **Radiant Ward** | Rare, 3 | In battle, healing you receive also grants a shield equal to 25% / 35% / 45% of the amount healed. |
| **Judgment** | Rare, 2 | Every 5th / 4th landed attack deals +60% / +90% damage and skips the target's next attack (subject to `CanStop`/boss immunity). |
| **Avatar of Light** | Legendary, 2 | While shielded, your attacks deal +20% / +30% damage. Once per battle when your shield breaks, heal 10% / 15% max HP and gain a 15% / 20% max HP shield. |

Initial modifiers (one to two per base; unique IDs; `requires`/`modifies` like existing mods):

| Base | Modifier | Effect |
|---|---|---|
| Sacred Shield | **Sanctuary** (2) | Sacred Shield grants +3% / +5% max HP more shield. |
| Sacred Shield | **Faithful Aegis** (2) | While shielded, take 3% / 5% less damage. |
| Lay on Hands | **Divine Grace** (1) | Threshold becomes 60% HP. |
| Lay on Hands | **Tender Mercy** (2) | Heal amount +4% / +6% max HP. |
| Crusader's Smite | **Zealotry** (2) | Smite chance +8% / +12%. |
| Crusader's Smite | **Radiant Edge** (2) | Smite bonus damage +15% / +25%. |
| Consecration | **Hallowed Ground** (2) | Consecration damage +25% / +40%. |
| Consecration | **Sacred Renewal** (1) | Consecration heals 1% max HP per enemy hit, once per cast. |
| Aegis of Faith | **Steadfast** (2) | Aegis reduction +4% / +6%. |
| Retribution | **Vengeful Light** (2) | Retribution damage +15% / +25%. |
| Retribution | **Wrathful Shield** (1) | Retribution also deals 25% of its damage to other enemies (AoE; benefits from AoE bonus). |
| Devout Strike | **Fervor** (2) | Reduces number of attacks needed by 1 / 2 (minimum 1). |
| Devout Strike | **Blessed Vigor** (2) | Devout Strike heal +2% / +3% max HP. |
| Radiant Ward | **Brilliant Ward** (2) | Conversion +10% / +15% of healed amount. |
| Judgment | **Final Verdict** (2) | Reduces number of attacks needed by 1 / 2 (minimum 1). |
| Judgment | **Weight of Law** (1) | Judgment bonus damage +30%. |
| Avatar of Light | **Dawnbringer** (2) | Shielded damage bonus +10% / +15%. |
| Avatar of Light | **Second Dawn** (1) | Shield-break trigger can happen twice per battle. |

`Skills.cs`:

- `Paladin(...)` helper sets `classId = "paladin"`. Only Smite has `trigger = 0`:
  `Skill(CrusaderSmite)` = chance `20/25/30`, value `1` = bonus `30/40/50`, value `2` = shield
  `3/4/5`. Judgment/Devout are `trigger = -1`: first arrays = attacks needed (`5/4`, `4/3/2`),
  second = bonus (`60/90%`, `4/5/6%`). Fervor/Final Verdict first array = reduction `1/2`.
  Zealotry is dynamic and shown in its own modifier text.
- Names as written; placeholder values per Stage 1 tooltip rules. No new item data.

### 5.3 `PaladinBattle.cs` hooks

Fields: `int paladinAttackCount; bool layOnHandsUsed; int avatarBreaks;` plus `Has`/`Skill` checks.
Small hooks go in `Combat.cs` / `SpellweaverBattle.cs`:

- **Battle start:** `Battle.Run()` after `CheckVanish()` calls `PaladinStartBattle()`.
  - Sacred Shield: `AddShield(Skill(SacredShield) + SanctuaryBonus)`; shared log/HUD.
  - Lay on Hands: check at battle start too (mirrors Vanish turn 1): alive (`hp > 0`, no death
    save), once per battle, strict `<` threshold (50%, or 60% with Divine Grace); heal before
    round 1; log/popup only when restored > 0.
- **Round start:** at the top of each round before any turn, run hero-side `PaladinRoundStart()`.
  Future start-of-round effects order by the side taking the first turn (speed/ambush; hero wins
  ties). No enemy start effects exist now; Consecration runs before the first turn and can end the
  battle before any turn.
  - If alive, `shield > 0`, Consecration: `N = living.Count`; per target
    `ed = target.defense / N` (full/50%/33% at 1/2/3), and
    `share = max(1, round(((max(1, hero.attack - ed) * pct / 100 + hero.defense * 1.5) * (1 + HallowedGround / 100) * Area) / N))`
    with `pct` 40/55/70. Call `Damage` per living enemy as `StrikeKind.Tick` (no miss/crit/lifesteal/
    count) with `Consecration burns {target} for {n}.`.
  - Sacred Renewal: after hits, if any hit, one `Heal(maxHp * hitEnemies / 100)` per cast (triggers
    Radiant Ward; silent if restored 0).
- **Attack pre-damage:** in `Attack`, after the miss check (misses never increment or trigger):
  - Landed `swing` attacks only (main/extra/off-hand; not counters/spells) increment
    `paladinAttackCount`.
  - Smite: `SkillRoll(Skill(CrusaderSmite) + ZealotryBonus)`; on success multiply power by
    `1 + (smite bonus + RadiantEdge) / 100`; grant `maxHp * smiteShield% / 100` shield after the hit
    even on a kill (none on miss).
  - Judgment: `required = max(1, Skill(Judgment) - Skill(FinalVerdict))`; when
    `paladinAttackCount % required == 0`, multiply power by
    `1 + (Judgment bonus + WeightOfLaw) / 100`; after a surviving hit set `target.silenced` if
    `CanStop(target)` and log `{target} is stunned.`.
  - Avatar of Light: while `shield > 0`, multiply power by `1 + avatar bonus` for every hero
    `Attack` call including counters. Applies to attack damage only, never separate skill/tick
    `Damage` (Consecration, Retribution, DoT, spells).
  - Combine Smite/Judgment with crit/overcharge/backstab multipliers before `raw`; if both trigger,
    apply both and append both notes.
- **After attack / heal:** in-battle `Battle.Heal` returns restored HP and calls
  `PaladinOnHealed(restored)` only when restored > 0.
  - Radiant Ward: add `conversion%` of restored HP as shield via `AddShieldAmount` (shared
    ShieldPower/cap/log); shield gain does not heal, so no recursion. Never hook `RunRules.Heal`.
  - Devout Strike: `required = max(1, Skill(DevoutStrike) - Skill(Fervor))`; when
    `paladinAttackCount % required == 0`, call `Heal(maxHp * heal% / 100)` after the attack resolves,
    even on a kill (before end-of-battle cleanup). This can trigger Radiant Ward; log only if
    restored > 0.
- **Enemy hit / shield:** in `EnemyHit`:
  - After defense/floor/deflect/gear DR and before shield absorption, if `shield > 0` (checked
    before consumption), apply Aegis + Steadfast + Faithful Aegis as one reduction (max 27%).
  - After `blocked` and the HP/log update, callbacks run only if `hero.hp > 0` (no death saves):
    - Retribution: if `blocked > 0`, once per absorbed hit, deal
      `attack * (base + VengefulLight) / 100` to the attacker (ignore defense; `Tick`; no count/
      counter). Wrathful Shield deals 25% of that damage to each other living enemy as `Tick`,
      multiplied by `Area`. Use `Damage`.
    - Avatar: if shield became 0 and `avatarBreaks` is below 1 (2 with Second Dawn), increment,
      heal `maxHp * avatarHeal% / 100` (triggers Radiant Ward), then grant
      `maxHp * shield% / 100` via `AddShield`. Caps apply; log heal only if restored > 0.
    - Lay on Hands: if unused, alive, strict `<` threshold, heal once (log/popup only restored > 0;
      triggers Radiant Ward); never at 0 HP.
    - Preserve existing `CheckVanish()`/Counter order after callbacks; no recursion or count change.
- **End battle:** centralize `EndBattle()` so Spellweaver reset (`stacks`, Resonance, shield) and
  Paladin reset (counters/flags, `shield = 0`) both run; preserve Spellweaver behavior and never
  persist shield outside battle.
- **Logs:** `Consecration burns {target} for {n}.`, `Retribution hits {target} for {n}.`,
  `Sacred Renewal heals you for {n}.`, `Lay on Hands heals you for {n}.`,
  `Devout Strike heals you for {n}.`, `Avatar of Light heals you for {n}.`; every shield gain uses
  `A shield forms ({shield}).`; Smite/Judgment append ` (Smite)`/` (Judgment)`; Judgment uses
  existing `{target} is stunned.`. Only log/queue heal popups when restored > 0; 0-heal is silent.
  All skill damage goes through `Damage`.

### 5.4 Verification

- Paladin in Classes, three cards, selection persists, `class_3` migrates; Paladin-only offers;
  all 10 bases/18 modifiers learnable; Strength gear usable; no new item assets.
- Consecration at round start before any turn (including round 1 after Sacred Shield), equal split
  with defense scaled 100/50/33% and Hallowed Ground/Area applied, Tick; Sacred Renewal once/cast
  and Radiant Ward only if restored > 0.
- Landed swings advance counts; misses/counters do not trigger Smite/Judgment/Devout; Fervor/Final
  Verdict reduce required attacks (min 1); Smite shield grants on kill; Judgment respects
  `CanStop`; Avatar boosts all attacks incl counters, not skill/DoT damage; Aegis applies before
  shield; Retribution once per absorbed hit incl multi-hit; Wrathful 25% × Area; Avatar break
  1/2 times; Lay on Hands at battle start and after HP loss (strict `<`, no save at 0).
- Radiant Ward creates shields only from `Battle.Heal`; potions/Chance Space healers via
  `RunRules.Heal` restore HP with no shield/log; no shield persists after battle; exact logs; 0-heal
  silent.
- Shadowblade and Spellweaver remain unaffected (Arcane Shield uses shared helper); balance in
  Stage 7 playtest.
