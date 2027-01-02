# Spellweaver — Tier 2 & 3 Skill Write-Up

Design-only specification for the Spellweaver (Intellect) Tier 2 and Tier 3 slate.
All numbers are placeholders for simulation. Values use **R1 / R2** for the two ranks of a Tier 2 or Tier 3 skill.

## At a glance

| Category | Count |
|---|---:|
| Unique Tier 2 skills | 20 |
| Choice-node Tier 2 skills | 10 (5 mutually exclusive pairs) |
| Normal Tier 2 skills | 10 |
| Tier 3 skills | 11 |
| Anchored T3 / Generic T3 | 4 / 7 |

**Class fantasy:** elemental spells, Arcane stacks, shields, control, and chaining triggers.
Tier 2 separates fire, frost, lightning/control, and Arcane-battery playstyles; Tier 3 turns them into spell engines.

## Shared rules and vocabulary

- **Tier 2 gate:** the named Tier 1 anchor must be max rank and all of its modifiers owned at rank 1+ (`BaseAndModifiersMaxed`).
- **Tier 3 gate:** by default any maxed Tier 2 skill with all its upgrades unlocks a Tier 3 skill. A skill marked **Anchored** uses `requiresMaxed` for the named Tier 2 skill instead.
- **Choice nodes:** each pair is mutually exclusive; owning one excludes the other and strips it from pending offers. `LockReason` shows `Excluded by [chosen skill]`.
- **Arcane stacks:** tracked only while Arcane Buildup is owned; stack gains are ignored otherwise. Stack cap is Buildup's cap unless Mana Font raises it. Spent stacks reset to 0 unless a skill retains some.
- **Spell:** means Fireball, Chain Lightning, or Frost Nova, and copies/repeats of them. Telekinesis, Overcharge, Icicle, and shield retaliation are skill effects, not spells, unless stated.
- **Skill trigger:** a successful `Proc` roll on an existing trigger skill. New deterministic triggers (every Nth attack, round start) are not skill triggers and do not gain Skill Proc unless they say so.
- **Burning:** existing Inferno burn, 5% max HP per turn for 2 turns; new sources of Burning use 5% max HP per turn and their stated duration.
- **Chilled:** new debuff, 2 turns: target deals 20% / 30% less damage and takes +10% / 15% from Frost effects. Refreshes; does not stack.
- **Shocked:** new debuff, 2 turns: target takes +10% / 15% spell damage. Refreshes; does not stack.
- **Elemental Marks:** Fire = Burning; Frost = Chilled; Lightning = Shocked.
- **Shields:** all shields follow the shared 75% absorb / 25% health rule, Shield Power, and 2× max HP cap.
- **For the fight:** stack, marks, and buffs reset at battle end. “Round” includes round start triggers, hero turn, enemy turns, and end-of-round effects.

## Tier 2 — Choice-node pairs

### 1. Conflagration ↔ Icicle

**Conflagration** — *Tier 2 · Choice node (excludes Icicle) · Anchor: Fireball*
- **R1 / R2:** Burning enemies take **+10% / +18%** damage from you. When a Burning enemy dies, it explodes for **12% / 20% of its max HP** to all other enemies and ignites them for 1 turn.
- **Trigger:** damage calculation vs Burning target; death while Burning.
- **Notes:** Explosion ignores defense and cannot recursively trigger itself from the same death; it can cause other Burning enemies to die and explode. “Ignite 1 turn” applies Burning for 1 turn.

**Icicle** — *Tier 2 · Choice node (excludes Conflagration) · Anchor: Frost Nova*
- **R1 / R2:** Every **3rd / 2nd** landed attack hurls an icicle at the target for **70% / 100% attack** and Chills it for 2 turns.
- **Trigger:** landed attack counter.
- **Notes:** Icicle is a spell-like Frost hit; it can crit with spell crit gear and counts as a Frost spell for elemental checks. It does not consume the main attack.

### 2. Flashpoint ↔ Hypothermia

**Flashpoint** — *Tier 2 · Choice node (excludes Hypothermia) · Anchor: Fireball*
- **R1 / R2:** When Fireball hits a Burning enemy, consume its remaining Burn and deal all remaining Burn damage instantly plus **40% / 70% attack** as Fire damage. If this kills, spread Burn to **1 / 2** other enemies for 2 turns.
- **Trigger:** Fireball landing on a Burning target.
- **Notes:** Detonation consumes Burn turns (sets them to 0) before damage. Remaining Burn damage ignores defense; the attack portion uses normal spell damage. Spread Burn is a new 2-turn Burn.

**Hypothermia** — *Tier 2 · Choice node (excludes Flashpoint) · Anchor: Frost Nova*
- **R1 / R2:** Enemies that were Frozen, Stunned, or Pushed deal **25% / 35% less damage** for 2 turns after that control ends.
- **Trigger:** control expiration/removal.
- **Notes:** Applies once per control instance. Does not stack; refreshes duration. Bosses still follow stun/freeze immunity rules, but Hypothermia applies after any control that actually lands.

### 3. Arcane Ritual ↔ Simulacrum

**Arcane Ritual** — *Tier 2 · Choice node (excludes Simulacrum) · Anchor: Arcane Buildup*
- **R1 / R2:** At round start every **3rd / 2nd** round, cast your learned Fireball and Chain Lightning at **50% / 75% power**, regardless of trigger rolls.
- **Trigger:** round-start counter.
- **Notes:** Skip a spell if it is not owned. These are spell casts, not skill trigger rolls, and count for elemental spells. They can crit with spell crit gear and trigger spell-hit effects.

**Simulacrum** — *Tier 2 · Choice node (excludes Arcane Ritual) · Anchor: Arcane Buildup*
- **R1 / R2:** The first successful Fireball, Chain Lightning, or Frost Nova trigger each round repeats at **50% / 75% power**.
- **Trigger:** first successful spell trigger roll of the round.
- **Notes:** The repeat cast cannot itself trigger another repeat. It can apply spell effects and count as a spell cast.

### 4. Mana Burn ↔ Focused Casting

**Mana Burn** — *Tier 2 · Choice node (excludes Focused Casting) · Anchor: Overcharge*
- **R1 / R2:** Overcharged attacks apply Mana Burn for **2 / 3 turns**: the target takes **+10% / +15%** spell damage and deals **10% / 15%** less damage.
- **Trigger:** overcharged hit lands.
- **Notes:** Refreshes duration; does not stack. Spell damage bonus applies to Fireball, Chain Lightning, Frost Nova, and Icicle.

**Focused Casting** — *Tier 2 · Choice node (excludes Mana Burn) · Anchor: Mana Siphon*
- **R1 / R2:** If you took no health damage from enemies last round, your attacks and spells deal **+20% / +30%** this round.
- **Trigger:** round-start check starting from round 2.
- **Notes:** Self-inflicted HP costs (Blood of the Arcane) do not break Focused Casting. Round 1 is not empowered.

### 5. Event Horizon ↔ Spellbreak

**Event Horizon** — *Tier 2 · Choice node (excludes Spellbreak) · Anchor: Telekinesis*
- **R1 / R2:** Frozen, Stunned, or Pushed enemies take **+15% / +25%** damage from you. When that control ends, deal **60% / 100% attack** to the enemy and gain **1 / 2 Arcane stacks**.
- **Trigger:** damage calculation vs controlled enemy; control end.
- **Notes:** The end-of-control hit is spell-like damage and gains stacks only if Arcane Buildup is owned. Does not trigger if the enemy dies while controlled.

**Spellbreak** — *Tier 2 · Choice node (excludes Event Horizon) · Anchor: Telekinesis*
- **R1 / R2:** Every **4th / 3rd** landed attack Silences the target for 1 turn; Silenced enemies take **+10% / +15%** spell damage.
- **Trigger:** landed attack counter; target is silenced if stoppable.
- **Notes:** Silence uses the existing “skip next action” rule and boss immunity. Bonus applies to spells and spell-like hits.

## Tier 2 — Normal skills

**Spell Echo** — *Tier 2 · Anchor: Arcane Buildup*
- **R1 / R2:** Each successful skill trigger roll grants 1 Arcane stack and **+6% / +9%** damage this round (max 3 triggers: **+18% / +27%**).
- **Trigger:** successful trigger roll (Fireball, Chain Lightning, Frost Nova, Telekinesis, Electrocute if applicable).
- **Notes:** Buff expires at end of round. Spell damage bonus applies to all damage you deal that round. Stack gain works only with Buildup.

**Stormwell** — *Tier 2 · Anchor: Chain Lightning*
- **R1 / R2:** Chain Lightning grants a shield equal to **2% / 3% max HP** per enemy struck and 1 Arcane stack per enemy struck, once per trigger.
- **Trigger:** Chain Lightning cast and hit resolution.
- **Notes:** Count enemies actually struck by the primary bolt, including the second pass of Elemental Surge only once per trigger. Shield uses shared shield rules. Stacks require Buildup.

**Reactive Ward** — *Tier 2 · Anchor: Arcane Shield*
- **R1 / R2:** When your shield absorbs damage from a hit, gain 1 Arcane stack and deal **25% / 40% attack** to the attacker.
- **Trigger:** shield absorption greater than 0.
- **Notes:** Per absorbed hit; multi-hit enemies can trigger multiple times. Retaliation is spell-like damage, not an attack. Stacks require Buildup.

**Explosive Rune** — *Tier 2 · Anchor: Fireball*
- **R1 / R2:** Fireball brands its target with Explosive Rune for 2 turns. When the brand expires or the target dies, it detonates for **70% / 100% attack** to all other enemies and burns them for **1 / 2 turns**.
- **Trigger:** Fireball hit applies/refreshes brand; brand expiry or death detonates.
- **Notes:** One brand per enemy; new Fireball hits refresh duration. If the triggering Fireball kills, detonate immediately. Detonation is spell-like AoE damage.

**Prismatic Infusion** — *Tier 2 · Anchor: Elemental Surge*
- **R1 / R2:** Every **3rd / 2nd** landed attack applies a random Elemental Mark to the target for **2 / 3 turns**: Fire (Burning), Frost (Chilled), or Lightning (Shocked).
- **Trigger:** landed attack counter.
- **Notes:** Random selection is uniform among the three marks. Refreshes matching mark; different marks can coexist. Not a skill trigger roll.

**Elemental Attunement** — *Tier 2 · Anchor: Arcane Buildup*
- **R1 / R2:** The first spell you cast each round deals **+30% / +50%** damage and applies its matching Elemental Mark for 2 turns (Fireball → Burning, Chain Lightning → Shocked, Frost Nova/Icicle → Chilled).
- **Trigger:** first spell cast each round.
- **Notes:** Copies from Arcane Ritual can be the first spell; repeats from Simulacrum are not separately empowered. The element is applied only if the spell lands.

**Glacial Aegis** — *Tier 2 · Anchor: Arcane Shield*
- **R1 / R2:** When your shield absorbs damage from a hit, Chill the attacker for 2 turns; at R2 the Chill lasts 3 turns. Chilled enemies deal **20% / 30%** less damage and take **+10% / +15%** from Frost effects.
- **Trigger:** shield absorption greater than 0.
- **Notes:** Refreshes Chilled; does not stack. Shared chill values with Icicle, but this skill's own R1/R2 scaling sets the values.

**Blood of the Arcane** — *Tier 2 · Anchor: Arcane Buildup*
- **R1 / R2:** The first spell you cast each round costs **3% / 2% max HP** (cannot drop below 1 HP) and grants **2 / 3 Arcane stacks**.
- **Trigger:** first spell cast each round.
- **Notes:** The cost is self-inflicted and does not break Focused Casting or count as enemy health damage. Works even if the spell misses? No—only on a cast that resolves.

**Aetherflow** — *Tier 2 · Anchor: Mana Siphon*
- **R1 / R2:** Healing you receive grants **1 / 2 Arcane stacks** (once per round), and overheal becomes a shield equal to **40% / 60%** of the excess, capped at **5% / 8% max HP** per round.
- **Trigger:** any healing that restores HP or overheals; cap tracked per round.
- **Notes:** Stacks require Buildup. Overheal shield uses shared shield rules. “Excess” is attempted healing minus missing HP after healing modifiers.

**Time Slip** — *Tier 2 · Anchor: Overcharge*
- **R1 / R2:** On every **3rd / 2nd** round, at round start gain one extra attack this round and **1 / 2 Arcane stacks**.
- **Trigger:** round-start counter.
- **Notes:** Extra attack follows normal extra-attack rules and can trigger spells/Overcharge on swing. Stacks require Buildup.

## Tier 3 gating summary

Use `requiresMaxed` only where a T3 directly extends a specific T2 mechanic or choice-node branch. Generic T3 skills use the stage-3 fallback gate: any maxed Tier 2 skill with all its upgrades owned.

| Tier 3 skill | Gate type | T2 prerequisite | Why |
|---|---|---|---|
| Arcane Singularity | Generic | Any maxed T2 + upgrades | Stack-discharge payoff shared by Spell Echo batteries and Spellbreak/stack builds; no single T2 is universal. |
| Cinderstorm | Anchored | **Conflagration** | Direct Fireball/burn capstone; respects Conflagration ↔ Icicle. |
| Absolute Zero | Generic | Any maxed T2 + upgrades | Control capstone used by both Event Horizon and Icicle control lines. |
| Frostbound Heart | Generic | Any maxed T2 + upgrades | Freeze/shatter pressure is shared across control builds without one common T2. |
| Meteor Fall | Anchored | **Flashpoint** | Direct burn-detonation capstone; respects Flashpoint ↔ Hypothermia. |
| Mana Font | Generic | Any maxed T2 + upgrades | Stack-cap sustain for multiple Arcane battery builds. |
| Living Spellbook | Generic | Any maxed T2 + upgrades | Trigger/cast support used by both Standard and Simulacrum-style builds. |
| Elemental Harmony | Anchored | **Prismatic Infusion** | Needs the tri-element mark enabler and is the payoff for that branch. |
| Phoenix Rebirth | Generic | Any maxed T2 + upgrades | Defensive safety net shared by blood-mage and tempo builds. |
| Time Stop | Generic | Any maxed T2 + upgrades | Defensive tempo capstone used by Mirror Ward and Focused Casting lines. |
| Mimicry | Anchored | **Simulacrum** | Extends the repeat/copy trigger engine; respects Simulacrum ↔ Arcane Ritual. |

## Tier 3 — Capstones

**Arcane Singularity** — *Tier 3 · Generic T3 gate*
- **R1 / R2:** Every **3rd / 2nd** round, when you reach max Arcane stacks, your next landed attack discharges all stacks: the discharge creates a pool of **20% / 30% attack per stack**, split evenly across all living enemies, then you regain half the stacks (rounded down).
- **Trigger:** reaching max stacks during an eligible round; discharge on next landed attack.
- **Notes:** Once per eligible round window. Total pool = stacks × 20%/30% attack; each enemy takes one share. Discharge is spell-like AoE damage and cannot crit unless spell crit gear applies, at GM discretion; it does not consume spell triggers.

**Cinderstorm** — *Tier 3 · Anchored: Conflagration*
- **R1 / R2:** Fireball also hits all other enemies for **40% / 60%** of its damage and ignites them for **1 / 2 turns**; all Burn damage you deal is increased by **+25% / +40%**.
- **Trigger:** Fireball lands.
- **Notes:** Secondary hits are Fireball splash, use spell damage rules, and can trigger Explosive Rune? No—only direct Fireball hit applies brands. Burn increase is additive with other burn/DoT bonuses.

**Absolute Zero** — *Tier 3 · Generic T3 gate*
- **R1 / R2:** Control effects (Freeze, Stun, Push) last +1 turn (boss immunity still applies). Controlling at least one enemy grants a **3% / 5% max HP** shield once per round. Controlled enemies that die shatter for **40% / 60% attack** to all other enemies.
- **Trigger:** control application; controlled enemy death.
- **Notes:** Shield uses shared rules. Extra duration only applies when control lands. Shatter is spell-like AoE damage and does not chain shatter.

**Frostbound Heart** — *Tier 3 · Generic T3 gate*
- **R1 / R2:** At round start, if no enemy is Frozen, Freeze the fastest enemy for 1 turn (bosses at most once every **3 / 2** rounds). Frozen enemies take **+25% / +40%** damage from you and shatter for **30% / 50% of max HP** on death to all other enemies.
- **Trigger:** round start; Frozen enemy death.
- **Notes:** Freeze respects boss immunity; if the target cannot be stopped, the attempt is skipped. Shatter is spell-like AoE damage based on the dead enemy's max HP.

**Meteor Fall** — *Tier 3 · Anchored: Flashpoint*
- **R1 / R2:** Every **4th / 3rd** round, a meteor hits all enemies for **80% / 120% attack** and burns them for 2 turns. If Fireball is owned, instead trigger Fireball on all enemies at **50% / 75% power**.
- **Trigger:** round-start counter.
- **Notes:** The Fireball branch is a multi-target Fireball cast: each target is hit once at reduced power and can trigger Fireball-hit effects such as Flashpoint and Explosive Rune. Burn uses 5% max HP per turn for 2 turns.

**Mana Font** — *Tier 3 · Generic T3 gate*
- **R1 / R2:** Arcane stack cap +**5 / 8**; gain **2** Arcane stacks at round start; when stacks are spent, keep **2 / 3** stacks.
- **Trigger:** stack cap, round start, stack spend.
- **Notes:** Has no effect without Arcane Buildup. “Spent” includes Elemental Surge spending and Arcane Singularity discharge; retention happens after the spend effect resolves.

**Living Spellbook** — *Tier 3 · Generic T3 gate*
- **R1 / R2:** Summon an arcane familiar at battle start. It casts a learned Fireball or Chain Lightning every **3rd / 2nd** round at **50% / 75% power**.
- **Trigger:** round-end counter.
- **Notes:** If both Fireball and Chain Lightning are owned, alternate them. If neither is owned, the familiar does nothing. Familiar casts are spell casts, not skill trigger rolls, and cannot trigger Simulacrum repeats.

**Elemental Harmony** — *Tier 3 · Anchored: Prismatic Infusion*
- **R1 / R2:** While at least one living enemy is Burning, one is Chilled or Frozen, and one is Shocked, your spells repeat at **40% / 60% power** and each spell cast grants 1 Harmony stack (max **3 / 4**) for the fight: **+5% / +8% spell damage** per stack.
- **Trigger:** spell cast while all three elements are present.
- **Notes:** Repeat cannot recursively trigger another repeat. Harmony stacks persist after elements fall off; the repeat condition must be met at cast time. Repeat casts can apply spell effects but do not grant additional Harmony stacks or repeats.

**Phoenix Rebirth** — *Tier 3 · Generic T3 gate*
- **R1 / R2:** Once per battle, when lethal damage would kill you, survive at **20% / 30% max HP**, clear Bleed/Poison/Burn on yourself, gain **5 / 8 Arcane stacks**, and trigger Fireball on all enemies at **50% / 75% power** if Fireball is owned (otherwise deal **80% / 120% attack** Fire damage to all enemies).
- **Trigger:** lethal damage interception.
- **Notes:** Consumes once-per-battle charge. Triggered Fireball is a spell cast but not a skill trigger roll. Stacks require Buildup.

**Time Stop** — *Tier 3 · Generic T3 gate*
- **R1 / R2:** The first time you start a round below **35% / 45% max HP**, all living enemies skip their next action and your next **2 / 3** landed attacks deal **+25% / +40%** damage. Once per battle.
- **Trigger:** round-start HP check.
- **Notes:** Enemies lose their next turn even if bosses, but this does not alter boss control immunity afterward. The damage bonus applies to attacks/spells? Only landed attacks per wording; spell damage unchanged unless another effect says otherwise.

**Mimicry** — *Tier 3 · Anchored: Simulacrum*
- **R1 / R2:** At battle start, copy one trait from the strongest enemy (priority: Boss > multi-hit > regeneration > pierce > default) for the battle:
  - **Boss:** +**8% / 12%** damage against bosses and gain **1 / 2 Arcane stacks** at battle start.
  - **Multi-hit (hits > 1):** your first spell each round repeats at **35% / 50% power**.
  - **Regeneration (regen > 0):** heal **1% / 2% max HP** at round start.
  - **Pierce (pierce > 0):** your spells ignore **15% / 25%** of enemy defense.
  - **Default:** +**10% / 15%** crit chance.
- **Trigger:** battle start trait selection; associated triggers above.
- **Notes:** Stacks require Buildup. A copied repeat cannot trigger another repeat. Simulacrum and Mimicry can both repeat the same first spell; resolve them as separate repeats, neither of which can recurse or grant Harmony/Spell Echo triggers again.

## Build paths and combos

| # | Combo | T2 picks | T3 picks | Engine |
|---:|---|---|---|---|
| 1 | Burn Detonation Chain | Conflagration, Flashpoint, Explosive Rune | Cinderstorm, Meteor Fall | Burn everyone, detonate remaining burn, chain death explosions, and turn Fireball into an AoE engine. |
| 2 | Arcane Battery Singularity | Spell Echo, Arcane Ritual (or Stormwell), Mana Burn | Arcane Singularity, Mana Font | Procs/cycles feed stacks and damage; max-stack discharges hit all enemies and retain half. |
| 3 | Frost Control Warden | Event Horizon, Hypothermia, Glacial Aegis | Absolute Zero, Frostbound Heart | Control amplifies damage and generates stacks; weakened enemies hit softer and shatter. |
| 4 | Elemental Harmony Storm | Prismatic Infusion, Arcane Ritual, Flashpoint | Elemental Harmony, Meteor Fall | Random elemental marks plus guaranteed casts establish Fire/Frost/Lightning for repeat casts and stacking spell damage. |
| 5 | Phoenix Blood Mage | Blood of the Arcane, Aetherflow | Phoenix Rebirth, Time Stop | Spend HP for fast stacks, heal/shield through Mana Siphon, survive lethal with Phoenix/Time Stop. |
| 6 | Icicle Shatterlock | Icicle, Elemental Attunement, Glacial Aegis | Frostbound Heart, Absolute Zero | Icicles add cold hits and chill; first spell is empowered; shields chill attackers; freezes and shatters stack. |
| 7 | Living Storm Engine | Stormwell, Time Slip, Mana Burn | Living Spellbook, Mana Font | Chain Lightning shields/stacks per hit; extra attacks and Mana Burn amplify; familiar casts free spells. |
| 8 | Mirror Ward Mage | Simulacrum, Reactive Ward, Focused Casting | Mimicry, Time Stop | First trigger repeats; shield hits retaliate and stack; unhit rounds boost damage; copied trait and Time Stop cover gaps. |
| 9 | Spellbreak Repression | Spellbreak, Hypothermia, Mana Burn | Arcane Singularity, Mana Font | Silences/control weaken enemies; Mana Burn amplifies spells; stack discharges sustain burst. |
| 10 | Focused Tempo Chant | Focused Casting, Elemental Attunement, Time Slip | Time Stop, Phoenix Rebirth | Extra attacks and empowered first spells stack with unhit-round damage; defensive capstones cover the glass-cannon risk. |

## Choice-node summary

1. **Conflagration ↔ Icicle** — fire burn/explosion vs frost shard/chill.
2. **Flashpoint ↔ Hypothermia** — burn detonation vs control mitigation.
3. **Arcane Ritual ↔ Simulacrum** — deterministic spell cycle vs trigger repetition.
4. **Mana Burn ↔ Focused Casting** — aggressive overcharge debuff vs patient empowered casting.
5. **Event Horizon ↔ Spellbreak** — control amplification vs silence lockdown.

No listed combo requires both halves of a pair. Anchored T3 skills follow their chosen branch: Cinderstorm requires Conflagration, Meteor Fall requires Flashpoint, Elemental Harmony requires Prismatic Infusion, and Mimicry requires Simulacrum.

## Implementation checklist

- Add `tier = 2/3`; add `requiresMaxed` only for anchored T3 skills: Cinderstorm (Conflagration), Meteor Fall (Flashpoint), Elemental Harmony (Prismatic Infusion), Mimicry (Simulacrum). All other T3 use the generic fallback gate.
- Anchored T3 skills tied to choice-node T2s must also be blocked when the player chooses the partner: Cinderstorm (Icicle), Meteor Fall (Hypothermia), Mimicry (Arcane Ritual).
- Add choice-node partner data and enforce it in `CanLearn`, `LockReason`, `IsOfferEligible`, all offer rollers, and `RefillOffers`.
- Add battle state: Chilled/Shocked markers, Elemental Mark tracking, Arcane Singularity round flag, Focused Casting no-damage flag, Time Slip/Arcane Ritual/Meteor Fall/Living Spellbook round counters, Explosive Rune brand, Mana Burn turns, Arcane Singularity discharge pending flag, Harmony stacks, Phoenix used flag, Time Stop used flag, and Mimicry copied trait.
- Hook timings: battle start, round start (before actions), spell cast, skill trigger roll success, shield absorption, dodge? (none), landed attack, overcharged hit, control application/end, healing/overheal, enemy death, end of round, lethal damage.
- Extend `Proc` only where a skill explicitly says skill trigger; deterministic counters should use their own hook to avoid double-dipping Skill Proc.
- Add effect registry entries for Chilled, Shocked, Mana Burn, Burning, Elemental Marks, Harmony, and Mimicry traits.
- Preserve existing stack thresholds and shield cap logic; Mana Font and Arcane Singularity must route through `GainStacks`/`SpendStacks` with retention support.

