# Paladin — Tier 2 & 3 Skill Write-Up

Design-only specification for the Paladin (Strength) Tier 2 and Tier 3 slate.
All numbers are placeholders for simulation. Values use **R1 / R2** for the two ranks of a Tier 2 or Tier 3 skill.

## At a glance

| Category | Count |
|---|---:|
| Unique Tier 2 skills | 20 |
| Choice-node Tier 2 skills | 10 (5 mutually exclusive pairs) |
| Normal Tier 2 skills | 10 |
| Tier 3 skills | 11 |
| Anchored T3 / Generic T3 | 5 / 6 |

**Class fantasy:** barriers, holy fire, judgment, self-healing, defense scaling, and turning absorbed or suffered damage into offense.
Tier 2 branches into barrier-as-resource, no-barrier zealot, attack-count Consecration, and healing engines; Tier 3 turns those into holy novas and sustain loops.

## Shared rules and vocabulary

- **Tier 2 gate:** the named Tier 1 anchor must be max rank and all of its modifiers owned at rank 1+ (`BaseAndModifiersMaxed`).
- **Tier 3 gate:** by default any maxed Tier 2 skill with all its upgrades unlocks a Tier 3 skill. A skill marked **Anchored** uses `requiresMaxed` for the named Tier 2 skill instead.
- **Choice nodes:** each pair is mutually exclusive; owning one excludes the other and strips it from pending offers. `LockReason` shows `Excluded by [chosen skill]`.
- **Barrier / shield:** all barriers follow the shared rule: each landed incoming hit is split after mitigation, barrier absorbs up to 75%, and at least 25% damages health. Barriers also obey Shield Power and the 2× max HP cap.
- **Healing:** every Paladin heal goes through the common `Battle.Heal` path; out-of-battle healing does not count. Healing received is modified normally and can be reduced by Bleed.
- **Barrier gain:** any effect that adds barrier points while a barrier exists or creates one from zero. Spending or breaking a barrier is not a gain.
- **Stun:** existing “skip next action” control. Only applies when target is stoppable; bosses follow immunity rules.
- **Dawnburn:** new Paladin burn status: **3% / 5% max HP per turn for 2 turns**; refreshes; does not stack. Counts as “burning” for Dawnfire Brand's bonus.
- **Zeal, Penance, Radiance, Charge, Trance, Crusade:** combat-only stacks tracked per battle unless stated; reset at battle end.

## Tier 2 — Choice-node pairs

### 1. Martyr's Vow ↔ Unburdened Faith

**Martyr's Vow** — *Tier 2 · Choice node (excludes Unburdened Faith) · Anchor: Sacred Barrier*
- **R1 / R2:** Barrier absorption stores **35% / 50%** of absorbed damage as Zeal (cap **10% / 16% max HP**). Consecration consumes all Zeal and adds 100% of the stored amount to its total damage (split normally). If your barrier breaks, stored Zeal is released as damage to all enemies equal to the stored amount, then Zeal resets.
- **Trigger:** barrier absorption adds Zeal; Consecration consumes; barrier break releases.
- **Notes:** Zeal is measured in damage/HP points. Released Zeal damage ignores defense. If both Consecration and barrier break are possible in the same hit window, resolve barrier break first, then Consecration.

**Unburdened Faith** — *Tier 2 · Choice node (excludes Martyr's Vow) · Anchor: Aegis of Faith*
- **R1 / R2:** You cannot gain a barrier. Any attempted barrier gain instead heals you for **50% / 75%** of that amount (overheal is lost) and does not count as a barrier gain for Aegis Pulse or Radiance. While you have no barrier, take **6% / 10% less damage**; if Retribution is owned, it triggers on every enemy hit even when no barrier absorbs damage.
- **Trigger:** barrier gain attempts converted; damage reduction while barrierless; enemy hit triggers Retribution.
- **Notes:** Sacred Barrier, Smite barrier, Radiant Ward barrier, and similar effects convert to healing. Aegis of Faith and other “while barrier active” bonuses do not apply because you cannot have a barrier.

### 2. Sword of Faith ↔ Sanctified Strikes

**Sword of Faith** — *Tier 2 · Choice node (excludes Sanctified Strikes) · Anchor: Crusader's Smite*
- **R1 / R2:** Your attacks add bonus damage equal to **30% / 50% of your defense**.
- **Trigger:** attack damage calculation (main, off-hand, extra attacks).
- **Notes:** Bonus is added to raw attack damage before enemy defense. Does not apply to counters, Retribution, or Consecration.

**Sanctified Strikes** — *Tier 2 · Choice node (excludes Sword of Faith) · Anchor: Consecration*
- **R1 / R2:** Every **3rd / 2nd** landed turn attack while your barrier is active casts a focused Consecration on the target at **45% / 65%** of normal Consecration damage.
- **Trigger:** landed turn-attack counter while barrier active.
- **Notes:** Single-target focused cast; benefits from Consecration modifiers and Standard of Dawn. Counts as a Consecration trigger for bonus effects, but cannot trigger itself.

### 3. Verdict of the Just ↔ Righteous Fury

**Verdict of the Just** — *Tier 2 · Choice node (excludes Righteous Fury) · Anchor: Judgment*
- **R1 / R2:** When Judgment's stun is blocked by boss immunity, instead deal **+50% / +80% attack** bonus damage and grant a barrier equal to **4% / 6% max HP**. Stunned enemies take **+15% / +25%** damage from you.
- **Trigger:** Judgment stun blocked; damage calculation vs stunned enemies.
- **Notes:** Barrier uses shared rules. Bonus damage is added to the Judgment hit itself. Stunned bonus applies to all damage you deal, including Retribution/Consecration, while the target is stunned.

**Righteous Fury** — *Tier 2 · Choice node (excludes Verdict of the Just) · Anchor: Judgment*
- **R1 / R2:** Each critical hit counts as **1 / 2** extra landed attacks toward your next Judgment and grants a barrier equal to **2% / 3% max HP**.
- **Trigger:** critical hit (attacks and skill hits that can crit; does not include DoT ticks).
- **Notes:** “Phantom attack” only advances the Judgment counter; it does not trigger weapon effects or other attack-count skills. Barrier uses shared rules. Works even if Judgment is not currently owned.

### 4. Sanctified Flame ↔ Dawnfire Brand

**Sanctified Flame** — *Tier 2 · Choice node (excludes Dawnfire Brand) · Anchor: Radiant Ward*
- **R1 / R2:** Battle healing deals **60% / 90%** of actual HP restored as damage split across all enemies. Once per round, overheal becomes a barrier equal to **25% / 40%** of the excess.
- **Trigger:** healing that restores HP; overheal once per round.
- **Notes:** Damage is holy skill damage (not an attack). Overheal barrier uses shared rules and counts as a barrier gain. If a heal both restores HP and overheals, both parts trigger.

**Dawnfire Brand** — *Tier 2 · Choice node (excludes Sanctified Flame) · Anchor: Consecration*
- **R1 / R2:** The first landed attack each round while your barrier is active applies Dawnburn to the target for 2 turns (**3% / 5% max HP per turn**). Enemies burning from Dawnburn take **+10% / +15%** damage from Smite and Consecration.
- **Trigger:** first landed attack each round with active barrier; Dawnburn tick.
- **Notes:** Dawnburn refreshes but does not stack. Bonus applies only while target has Dawnburn.

### 5. Charged Faith ↔ Battle Trance

**Charged Faith** — *Tier 2 · Choice node (excludes Battle Trance) · Anchor: Consecration*
- **R1 / R2:** Gaining a barrier or being healed grants 1 Charge (max **3 / 2**; once per barrier gain/heal event). At max Charges, your next Consecration triggers twice; the second cast deals **75% / 100%** power, then Charges reset.
- **Trigger:** barrier gain or healing; next Consecration cast.
- **Notes:** Works with all Consecration triggers while barrier is active. Charges do not expire. Free/extra Consecrations cannot recursively trigger another double cast.

**Battle Trance** — *Tier 2 · Choice node (excludes Charged Faith) · Anchor: Devout Strike*
- **R1 / R2:** Each landed turn attack grants 1 Trance stack (max **4 / 6**): **+4% / +6% attack** per stack for the fight; at max stacks also gain **+10% / +15% crit chance**.
- **Trigger:** landed turn attack; excludes counters.
- **Notes:** Stacks persist until battle end. Attack bonus is additive with other attack buffs; crit bonus is situational and subject to the normal crit cap.

## Tier 2 — Normal skills

**Chains of Light** — *Tier 2 · Anchor: Judgment*
- **R1 / R2:** When Judgment triggers, its stun also chains to one other enemy for 1 turn if stoppable. Stunned enemies take **+10% / +15%** damage from Consecration.
- **Trigger:** Judgment trigger; stun chain resolution.
- **Notes:** Chain selects the nearest/next living enemy after the primary; if primary stun is blocked by immunity, chain can still attempt another stoppable enemy. Only one chain target.

**Penitent's Fury** — *Tier 2 · Anchor: Retribution*
- **R1 / R2:** Taking health damage grants 1 Penance stack (max **5 / 7**): **+4% / +6% attack** and **+2% / +3% damage reduction** per stack for the fight.
- **Trigger:** any enemy damage that reaches health (including the 25% barrier leak).
- **Notes:** Works through barrier absorption because the health share still lands. Stacks add with themselves; reduction is separate from gear reduction cap.

**Standard of Dawn** — *Tier 2 · Anchor: Consecration*
- **R1 / R2:** At battle start, plant a banner for **4 / 5** rounds: Consecration, Retribution, and Smite deal **+20% / +30%** damage. When the banner expires, heal **5% / 8% max HP**.
- **Trigger:** battle start; banner expiry.
- **Notes:** One banner per battle. Expiry heal goes through normal heal path and can trigger Radiant Ward/Sanctified Flame. If battle ends first, no expiry heal.

**Wrathful Reckoning** — *Tier 2 · Anchor: Radiant Ward*
- **R1 / R2:** When your barrier breaks, your next **2 / 3** attacks deal **+30% / +50%** damage and cannot miss.
- **Trigger:** barrier transitions from above 0 to 0.
- **Notes:** Buff is consumed per attack; cannot stack, refreshes duration if another break occurs. Applies to attacks, not Consecration/Retribution.

**Vengeful Mark** — *Tier 2 · Anchor: Retribution*
- **R1 / R2:** An enemy that hits you becomes Vengeful for 2 turns. Your next attack against a Vengeful enemy cannot miss and deals **+30% / +50%** damage, consuming the mark.
- **Trigger:** enemy landed hit (health or absorbed); next attack on marked enemy.
- **Notes:** Each enemy can carry its own mark. If multiple enemies hit, each can be marked. Mark refreshes if the enemy hits again before consumption.

**Aegis Pulse** — *Tier 2 · Anchor: Sacred Barrier*
- **R1 / R2:** Gaining a barrier deals **25% / 40% attack + 25% / 40% defense** to all enemies, once per round.
- **Trigger:** first barrier gain each round.
- **Notes:** Damage is skill damage to all enemies; uses normal defense mitigation per target. Does not trigger from Unburdened Faith's converted healing. Shared shield rules apply to the barrier gain itself.

**Stalwart Heart** — *Tier 2 · Anchor: Lay on Hands*
- **R1 / R2:** Once per battle when you fall below 40% HP, take **20% / 30% less damage** for 2 rounds and heal **5% / 8% max HP** at the start of each of those 2 rounds.
- **Trigger:** HP check after taking damage or at round start while below 40%.
- **Notes:** The initial trigger does not heal immediately; two round-start heals follow. Healing can trigger Radiant Ward/Sanctified Flame. Reduction lasts exactly 2 rounds.

**Holy Charge** — *Tier 2 · Anchor: Crusader's Smite*
- **R1 / R2:** Your first attack each battle deals **+50% / +80%** damage, cannot miss, and grants a barrier equal to **5% / 8% max HP**. If it kills, gain an extra attack.
- **Trigger:** first attack of battle.
- **Notes:** Barrier uses shared rules. “Cannot miss” ignores base miss only. Extra attack follows normal extra-attack rules.

**Shield Bash** — *Tier 2 · Anchor: Aegis of Faith*
- **R1 / R2:** Every **3rd / 2nd** barrier absorption stuns the attacker for 1 turn and deals **40% / 60% attack + 80% / 120% defense** damage to it.
- **Trigger:** absorption event greater than 0; counter increments per absorbed hit.
- **Notes:** Damage applies even if stun is blocked by boss immunity. Multi-hit enemies can increment the counter multiple times. Stun uses normal stoppable rules.

**Relic of the Dawn** — *Tier 2 · Anchor: Sacred Barrier*
- **R1 / R2:** At battle start, gain one random Dawn Blessing for the fight:
  - Blade: **+15% / +25% attack**
  - Wall: **+15% / +25% defense**
  - Mending: **+20% / +30% healing received**
  - Ward: **+15% / +25% barrier strength**
- **Trigger:** battle start.
- **Notes:** Uniform random among four blessings. Buff lasts the battle. Ward stacks with Shield Power; Mending stacks with healing received gear.

## Tier 3 gating summary

Use `requiresMaxed` only where a T3 directly extends a specific T2 mechanic or choice-node branch. Generic T3 skills use the stage-3 fallback gate: any maxed Tier 2 skill with all its upgrades owned.

| Tier 3 skill | Gate type | T2 prerequisite | Why |
|---|---|---|---|
| Unbroken Oath | Anchored | **Martyr's Vow** | Directly consumes Zeal and extends the barrier-as-resource branch; respects Martyr's Vow ↔ Unburdened Faith. |
| Radiant Paragon | Generic | Any maxed T2 + upgrades | Universal payoff for healing/barrier/stun, shared by several builds that do not share one T2. |
| Eternal Sanctum | Generic | Any maxed T2 + upgrades | Barrierless Consecration payoff appears in builds without a common T2 anchor. |
| Crusader's Ascension | Generic | Any maxed T2 + upgrades | Smite/Judgment capstone shared by Unburdened and Vengeful builds. Optional tightening: Battle Trance, but that would lock out Charged Faith builds. |
| Host of Light | Anchored | **Relic of the Dawn** | Extends the Relic Templar random-blessing spirit package. |
| Everlasting Sanctuary | Generic | Any maxed T2 + upgrades | Barrier sustain is useful across barrier builds without a single shared T2. |
| Guilty Verdict | Anchored | **Chains of Light** | Extends Judgment/stun lockdown and Guilt spread. |
| Final Judgment | Anchored | **Chains of Light** | Doubles the Judgment trigger engine and boss defense shred from that branch. |
| Sunforged Avatar | Generic | Any maxed T2 + upgrades | Defense-scaling barrier capstone shared by Zeal Fortress and Consecration Barrage. |
| Choir of Dawn | Anchored | **Sanctified Flame** | Heal-to-Consecration capstone; both heal combos include Sanctified Flame. Respects Sanctified Flame ↔ Dawnfire Brand. |
| Avatar of Retribution | Generic | Any maxed T2 + upgrades | Retribution splash capstone shared by no-barrier and barrier-pulse builds without one common T2. |

## Tier 3 — Capstones

**Unbroken Oath** — *Tier 3 · Anchored: Martyr's Vow*
- **R1 / R2:** Once per battle, lethal damage instead leaves you at 1 HP. Your barrier bursts, dealing stored Zeal + **80% / 120% defense** damage to all enemies, and you heal **10% / 15% max HP**.
- **Trigger:** lethal damage interception.
- **Notes:** Barriers/Zeal are consumed. Burst damage is holy skill damage. Heal follows normal healing and can trigger Radiant Ward. Does not prevent death if already used.

**Radiant Paragon** — *Tier 3 · Generic T3 gate*
- **R1 / R2:** Healing, barrier absorption, and stunning each grant 1 Radiance (max **6 / 5**; barrier absorption max once per enemy turn). At max Radiance, your next landed attack is a guaranteed Judgment critical hit and heals **6% / 8% max HP**, then Radiance resets.
- **Trigger:** heal event, barrier absorption event, stun application; next landed attack at cap.
- **Notes:** Guaranteed Judgment applies Judgment bonuses and stuns if stoppable even if the attack counter was not ready. If Judgment is not owned, treat as a guaranteed critical hit with +60%/90% bonus damage instead. Heal can trigger other heal effects.

**Eternal Sanctum** — *Tier 3 · Generic T3 gate*
- **R1 / R2:** Consecration also triggers at round start without an active barrier at **50% / 75% power** (if barrier is active, only the normal full Consecration triggers). Each heal grants 1 Sanctum stack (max 3): your next Consecration deals **+10% / +15%** damage per stack, then stacks reset.
- **Trigger:** round start without barrier; heal event; next Consecration.
- **Notes:** Free barrierless Consecration benefits from Consecration modifiers and Standard of Dawn, but does not grant barrier. Stacks are consumed by the next Consecration after the heal.

**Crusader's Ascension** — *Tier 3 · Generic T3 gate*
- **R1 / R2:** Smite and Judgment each grant 1 Crusade stack (max **6 / 4**): **+4% / +6% attack** and **+2% / +3% defense** per stack for the fight. At max stacks, every **3rd** landed attack triggers both Smite and Judgment together.
- **Trigger:** Smite/Judgment trigger; max-stack attack counter.
- **Notes:** Combined trigger does not consume proc rolls and applies both bonus effects (damage, Smite barrier, Judgment stun) on that attack. Crusade stacks persist for the battle.

**Host of Light** — *Tier 3 · Anchored: Relic of the Dawn*
- **R1 / R2:** Every 3rd round, a Spirit Paladin fights for 2 rounds. It attacks for **50% / 75% attack + defense** and casts Consecration at 50% power.
- **Trigger:** round-start counter.
- **Notes:** Only one Spirit Paladin active at a time. Spirit attacks and Consecration are skill damage and cannot trigger extra attacks, Smite/Judgment counters, or proc rolls. Spirit Consecration uses your current Consecration modifiers/Standard bonuses at 50% power.

**Everlasting Sanctuary** — *Tier 3 · Generic T3 gate*
- **R1 / R2:** At round start, if your barrier is below **4% / 6% max HP**, restore it to that amount.
- **Trigger:** round start.
- **Notes:** Restores barrier up to the threshold, no more. Uses shared barrier rules. If barrier is 0, this counts as gaining a barrier for Aegis Pulse/Radiance/Charged Faith.

**Guilty Verdict** — *Tier 3 · Anchored: Chains of Light*
- **R1 / R2:** Enemies stunned or hit by Judgment become Guilty for **2 / 3 turns**: they take **+20% / +30%** damage from you and cannot regenerate. On death, Guilt spreads to the nearest living enemy with refreshed duration.
- **Trigger:** stun or Judgment hit applies Guilt; enemy death spreads.
- **Notes:** Guilty overrides regeneration to 0 while active. Damage bonus is additive with other target-taken bonuses. Spread does not chain further on the same death.

**Final Judgment** — *Tier 3 · Anchored: Chains of Light*
- **R1 / R2:** Judgment counts each landed attack twice toward its trigger, doubling its trigger rate. Judgment bonus damage ignores **50% / 75%** of target defense and gains **+25% / +40%** bonus damage.
- **Trigger:** landed attack counter for Judgment; Judgment damage calculation.
- **Notes:** Works with Final Verdict reductions, minimum 1 attack. Defense ignore applies only to the Judgment bonus hit, not other attacks.

**Sunforged Avatar** — *Tier 3 · Generic T3 gate*
- **R1 / R2:** While your barrier is active, attacks and Consecration gain bonus damage equal to **35% / 50% defense**. Once per round when your barrier breaks, deal **80% / 120% defense** damage to all enemies and gain a barrier equal to **8% / 12% max HP**.
- **Trigger:** attack/Consecration damage while barrier active; barrier break once per round.
- **Notes:** Break nova is skill damage. New barrier uses shared rules; if break happens repeatedly in one round, only the first triggers this effect.

**Choir of Dawn** — *Tier 3 · Anchored: Sanctified Flame*
- **R1 / R2:** Every heal triggers a free Consecration at **40% / 60% power** even without a barrier (once per round), and healing you receive is increased by **+15% / +25%**.
- **Trigger:** heal event, once per round.
- **Notes:** Anchored to the choice-node skill Sanctified Flame; choosing Dawnfire Brand locks this capstone. Free cast benefits from Consecration modifiers/Standard of Dawn, but does not grant barrier and does not consume or generate Charged Faith. Healing bonus applies to all healing received, including self-heals.

**Avatar of Retribution** — *Tier 3 · Generic T3 gate*
- **R1 / R2:** Retribution triggers once on every enemy hit, whether or not your barrier absorbed damage, and gains bonus damage equal to **100% / 150% defense**; each Retribution splashes **40% / 60%** of its damage to all other enemies.
- **Trigger:** every enemy landed hit.
- **Notes:** Replaces the normal “barrier absorbed damage” requirement; do not trigger twice on absorbed hits. If Retribution is not owned, treat it as rank 1 for this effect. Splash is skill damage and does not trigger further Retribution.

## Build paths and combos

| # | Combo | T2 picks | T3 picks | Engine |
|---:|---|---|---|---|
| 1 | Zeal Fortress | Martyr's Vow, Sword of Faith, Shield Bash | Unbroken Oath, Sunforged Avatar | Absorbed damage becomes Zeal, defense scales attacks/Consecration, barrier breaks nova, lethal hit becomes a holy burst. |
| 2 | Inquisitor Lockdown | Chains of Light, Verdict of the Just, Charged Faith | Final Judgment, Guilty Verdict | Judgment chains stuns; blocked boss stuns convert to damage/barrier; Guilty enemies take extra damage; Final Judgment doubles rate and shreds defense. |
| 3 | Radiant Cleric | Sanctified Flame, Charged Faith, Wrathful Reckoning | Radiant Paragon, Choir of Dawn | Every heal deals damage and fuels barriers/charges; heals/stuns/absorbs feed Radiance; free Consecrations sustain. |
| 4 | Unburdened Penitent | Unburdened Faith, Penitent's Fury, Battle Trance | Avatar of Retribution, Crusader's Ascension | No-barrier Paladin ramps on health damage; Retribution triggers on every hit with defense scaling and splash. |
| 5 | Consecration Barrage | Sanctified Strikes, Standard of Dawn, Charged Faith | Sunforged Avatar, Choir of Dawn | Attacks cast focused Consecrations; banner buffs holy damage; charges double Consecration; defense splash adds AoE. |
| 6 | Relic Templar | Relic of the Dawn, Holy Charge, Sword of Faith | Host of Light, Sunforged Avatar | Random blessing + strong opener + defense-scaling attacks; Spirit Paladin adds pressure while barrier boosts defense splash. |
| 7 | Aegis Pulse Nova | Aegis Pulse, Dawnfire Brand, Shield Bash | Everlasting Sanctuary, Avatar of Retribution | Barrier gains pulse AoE, Shield Bash stuns, first hits brand/burn, barrier auto-repairs, Retribution hits every attack. |
| 8 | Vengeful Crit Zealot | Vengeful Mark, Righteous Fury, Battle Trance | Crusader's Ascension, Radiant Paragon | Taking hits marks targets; crits accelerate Judgment and grant barriers; Battle Trance ramps; Radiance drives guaranteed Judgment crits. |
| 9 | Stalwart Martyr | Stalwart Heart, Martyr's Vow, Penitent's Fury | Unbroken Oath, Eternal Sanctum | Low-HP mitigation + stored Zeal + Penance; Unbroken Oath turns death into a Zeal/defense nova; Eternal Sanctum enables barrierless Consecration. |
| 10 | Barrier Pulse Cleric | Aegis Pulse, Sanctified Flame, Charged Faith | Choir of Dawn, Radiant Paragon | Heals deal damage and create barriers; every barrier gain pulses AoE; charges fire double Consecration; Radiance drives guaranteed Judgment crits. |

## Choice-node summary

1. **Martyr's Vow ↔ Unburdened Faith** — barrier-as-resource vs no-barrier zealot.
2. **Sword of Faith ↔ Sanctified Strikes** — defense-scaled attacks vs attack-count Consecration.
3. **Verdict of the Just ↔ Righteous Fury** — boss stun conversion vs crit-accelerated Judgment.
4. **Sanctified Flame ↔ Dawnfire Brand** — heal-to-holy-fire vs burn-on-hit.
5. **Charged Faith ↔ Battle Trance** — banked burst charges vs slow attack ramp.

No listed combo requires both halves of a pair. Anchored T3 skills follow their chosen branch: Unbroken Oath requires Martyr's Vow, Host of Light requires Relic of the Dawn, Guilty Verdict/Final Judgment require Chains of Light, and Choir of Dawn requires Sanctified Flame.

## Implementation checklist

- Add `tier = 2/3`; add `requiresMaxed` only for anchored T3 skills: Unbroken Oath (Martyr's Vow), Host of Light (Relic of the Dawn), Guilty Verdict (Chains of Light), Final Judgment (Chains of Light), Choir of Dawn (Sanctified Flame). All other T3 use the generic fallback gate.
- Anchored T3 skills tied to choice-node T2s must also be blocked when the player chooses the partner: Unbroken Oath (Unburdened Faith), Choir of Dawn (Dawnfire Brand).
- Add choice-node partner data and enforce it in `CanLearn`, `LockReason`, `IsOfferEligible`, all offer rollers, and `RefillOffers`.
- Add battle state: Zeal, Penance stacks, Radiance, Charge, Trance stacks, Crusade stacks, Standard rounds, Stalwart rounds/turns, Dawn Blessing, Relic template, banner expiry, barrier-break once-per-round flag, Sanctuary round-start heal/shield flags, Dawnburn turns, Guilty turns, Spirit Paladin rounds, and once-per-battle Unbroken Oath/Stalwart used flags.
- Hook timings: battle start, round start, barrier gain, barrier break, barrier absorption, heal, overheal, enemy hit, health damage, attack damage, Judgment/Smite triggers, critical hit, stun, enemy death, end of round, lethal damage.
- Extend `Heal`/`PaladinOnHealed` to carry overheal and trigger Sanctified Flame/Choir of Dawn/Aegis Pulse/Radiance without recursive loops.
- Add effect registry entries for Zeal, Penance, Radiance, Charge, Trance, Crusade, Dawnburn, Guilty, Vengeful, and barrier-break buffs.
- Ensure Unburdened Faith intercepts all `AddShield` calls before Aegis Pulse/Radiance/Charged Faith see them.

