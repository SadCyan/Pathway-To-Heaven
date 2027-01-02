# Shadowblade — Tier 2 & 3 Skill Write-Up

Design-only specification for the Shadowblade (Rogue / Agility) Tier 2 and Tier 3 slate.
All numbers are placeholders for simulation. Values use **R1 / R2** for the two ranks of a Tier 2 or Tier 3 skill.

## At a glance

| Category | Count |
|---|---:|
| Unique Tier 2 skills | 20 |
| Choice-node Tier 2 skills | 10 (5 mutually exclusive pairs) |
| Normal Tier 2 skills | 10 |
| Tier 3 skills | 10 |
| Anchored T3 / Generic T3 | 6 / 4 |

**Class fantasy:** bleed, poison, stealth, blinds, evasive counters, and execution snowballing.
Tier 2 turns the base kit into five build branches; Tier 3 turns those branches into endgame engines.

## Shared rules

- **Tier 2 gate:** the named Tier 1 anchor must be max rank and all of its modifiers owned at rank 1+ (`BaseAndModifiersMaxed`).
- **Tier 3 gate:** by default any maxed Tier 2 skill with all its upgrades unlocks a Tier 3 skill. A skill marked **Anchored** uses `requiresMaxed` for the named Tier 2 skill instead.
- **Choice nodes:** each pair is mutually exclusive. Owning one makes the other unlearnable, and it should be stripped from pending offers. `CanLearn` returns false; `LockReason` shows `Excluded by [chosen skill]`.
- **Blinded:** the target's next attack has a 50% miss chance, then blindness is consumed. Reapplying blindness sets it for the next attack.
- **Bleed:** 3-turn stacks; damage scales with Opportunity Strike's bleed value and rank cap; adding a stack at cap replaces the oldest stack. Bleed ignores defense.
- **Poison:** max-HP damage over time. Stacks only when Toxic Mastery is owned; otherwise reapplying refreshes duration.
- **Execute:** kills a non-boss enemy at or below the threshold; bosses instead take bonus damage. Bosses ignore execution.
- **Weapon effects:** Bleed, Poison, and Smoke Bomb rolls. Echoes, knives, shadows, and other summoned hits that "can apply weapon effects" may roll these, but never trigger extra attacks, second hits, spells, Backstab, or another release.
- **For the fight:** buffs and marks reset at battle end. "Turn attack" means main-hand, off-hand, and extra attacks; counters are separate and only count where named.
- **Shields:** none native to Shadowblade; any granted shield follows the shared 75% absorb / 25% health rule.

## Tier 2 — Choice-node pairs

### 1. Exsanguinate ↔ Withering Miasma

**Exsanguinate** — *Tier 2 · Choice node (excludes Withering Miasma) · Anchor: Opportunity Strike*
- **R1 / R2:** Whenever you would add a Bleed stack to a target already at max Bleed stacks, rupture the oldest stack for **80% / 120% attack** before adding the new stack.
- **Trigger:** any Bleed application at the target's Bleed cap (Opportunity Strike, Fan of Knives, Miasmic Veil, Chain Assassination, Plaguefather spread).
- **Notes:** Rupture damage is direct skill damage (can crit, ignores defense as a rupture effect) and is not an attack; it cannot trigger extra attacks, spells, or another rupture. The new stack is still added.

**Withering Miasma** — *Tier 2 · Choice node (excludes Exsanguinate) · Anchor: Poison Blade*
- **R1 / R2:** Poisoned enemies deal **2% / 3% less damage per Poison stack**, up to **12% / 20%**.
- **Trigger:** enemy outgoing damage calculation while poisoned.
- **Notes:** Applies to the enemy's attacks, including multi-hit attacks; each hit is reduced separately.

### 2. Twin Fang ↔ Acrobatic Assault

**Twin Fang** — *Tier 2 · Choice node (excludes Acrobatic Assault) · Anchor: Backstab*
- **R1 / R2:** Off-hand second hits and extra attacks can trigger Backstab: at **-25 percentage points** Backstab chance at R1, and at **full Backstab chance** at R2.
- **Trigger:** Backstab roll on second hits and extra attacks.
- **Notes:** The normal first attack of the turn still rolls Backstab as usual. Backstab's own crit multiplier and modifiers apply to the extended rolls.

**Acrobatic Assault** — *Tier 2 · Choice node (excludes Twin Fang) · Anchor: Afterimage*
- **R1 / R2:** Counterattacks also deal **35% / 50%** of their damage to all other enemies.
- **Trigger:** any counterattack (Afterimage, Perfect Dodge, parry riposte, gear counter).
- **Notes:** Splash is AoE damage and cannot itself trigger counters; it does not reapply weapon effects unless another skill says so.

### 3. Blindspot ↔ Reaper's Due

**Blindspot** — *Tier 2 · Choice node (excludes Reaper's Due) · Anchor: Smoke Bomb*
- **R1 / R2:** Your attacks against Blinded enemies are **guaranteed critical hits**; at R2 they deal **+25% critical damage** against Blinded enemies.
- **Trigger:** attack resolution against a Blinded target.
- **Notes:** This guarantees the normal crit roll, not Backstab. Backstab still rolls separately and uses its own multiplier. Blindspot does not consume blindness.

**Reaper's Due** — *Tier 2 · Choice node (excludes Blindspot) · Anchor: Assassin's Instinct*
- **R1 / R2:** Once per battle, the first enemy to fall below **25% / 35% HP** is marked. Your next landed hit executes a non-boss enemy; against a boss it deals **+60% / +100%** bonus damage instead.
- **Trigger:** enemy HP crossing the threshold; next landed hit consumes the mark.
- **Notes:** If the marked enemy dies before the hit lands, the mark is lost. Execution ignores remaining HP but still requires a landed hit; boss bonus is added to that hit's damage.

### 4. Blood Oath ↔ Vanishing Act

**Blood Oath** — *Tier 2 · Choice node (excludes Vanishing Act) · Anchor: Vanish*
- **R1 / R2:** At battle start, lose **12% / 8% max HP** (cannot drop below 1 HP) to gain **+25% / +35% Extra Attack chance** and **+8% / +12% lifesteal** for the fight.
- **Trigger:** battle start.
- **Notes:** The self-cost is not enemy damage and does not trigger “taking damage” effects. Extra Attack and lifesteal stack with gear up to their normal caps.

**Vanishing Act** — *Tier 2 · Choice node (excludes Blood Oath) · Anchor: Vanish*
- **R1 / R2:** When Vanish triggers, all enemies are Blinded for their next attack and you gain **+15% / +25% crit chance** while any Vanish dodge remains.
- **Trigger:** Vanish activation.
- **Notes:** The crit bonus expires when the last Vanish dodge is spent. It is additive with normal crit chance and subject to the normal crit cap.

### 5. Momentum ↔ Graceful Lethality

**Momentum** — *Tier 2 · Choice node (excludes Graceful Lethality) · Anchor: Afterimage*
- **R1 / R2:** Each dodge grants 1 Momentum stack (max **3 / 5**): **+5% / +6% attack** and **+2% / +3% crit chance** per stack. Stacks last **3 / 4** turns and refresh on dodge.
- **Trigger:** dodge (Afterimage, Vanish, Perfect Dodge, Evasion, gear dodge).
- **Notes:** Per-stack values are the same at both ranks; rank 2 raises the cap and duration. This is the prerequisite line for Perfect Form.

**Graceful Lethality** — *Tier 2 · Choice node (excludes Momentum) · Anchor: Evasion Mastery*
- **R1 / R2:** Dodge chance above **75% / 65%** converts 1:1 into bonus crit chance, up to **+15% / +25%** at 90% dodge.
- **Trigger:** crit chance calculation.
- **Notes:** Uses your current total dodge chance, including situational bonuses. The conversion does not reduce dodge chance. Bonus does not raise the 100% crit cap.

## Tier 2 — Normal skills

**Umbral Echo** — *Tier 2 · Anchor: Afterimage*
- **R1 / R2:** Each dodge stores an echo (max **3 / 4**). Your next main attack releases all stored echoes as hits for **45% / 65% attack** each.
- **Trigger:** dodge stores; main attack releases.
- **Notes:** Each echo can apply weapon effects (Bleed, Poison, Smoke) but cannot crit, Backstab, trigger extra attacks/second hits, or cast spells. Stored echoes persist until released.

**Marked for Death** — *Tier 2 · Anchor: Death Mark*
- **R1 / R2:** Mark the healthiest enemy at battle start; it takes **+12% / +20%** damage from you. On its death, the mark passes to the healthiest remaining enemy.
- **Trigger:** battle start; enemy death.
- **Notes:** Mark applies to all damage you deal, including Bleed, Poison, and skill effects. Only one enemy is marked at a time.

**Toxic Bloom** — *Tier 2 · Anchor: Poison Blade*
- **R1 / R2:** When a poisoned enemy dies, its Poison stacks spread to all other enemies, capped at **2 / 4 stacks** each.
- **Trigger:** death of a poisoned enemy.
- **Notes:** Spread refreshes Poison duration using current Poison Blade duration. Stacking requires Toxic Mastery (automatically owned if Poison Blade is the maxed anchor). Spread damage does not recursively trigger Toxic Bloom.

**Sanguine Tonic** — *Tier 2 · Anchor: Poison Blade*
- **R1 / R2:** **15% / 25%** of Bleed and Poison damage you deal heals you.
- **Trigger:** each Bleed or Poison tick you deal.
- **Notes:** Healing is based on damage actually dealt, capped by the target's remaining HP. It obeys normal healing modifiers.

**Caltrops** — *Tier 2 · Anchor: Smoke Bomb*
- **R1 / R2:** When an enemy misses you or you dodge its attack, it takes **40% / 70% attack** and is Blinded for its next attack.
- **Trigger:** enemy miss or dodge, once per enemy turn.
- **Notes:** This can reapply blindness after a blinded enemy misses, enabling a blind-lock. Damage is skill damage, not an attack.

**Lacerating Strikes** — *Tier 2 · Anchor: Opportunity Strike*
- **R1 / R2:** Each Bleed stack on an enemy reduces its defense by **2% / 3%**, up to **10% / 15%**.
- **Trigger:** defense calculation against a bleeding enemy.
- **Notes:** Does not affect Bleed ticks (they already ignore defense). Caps at 5 stacks either rank.

**Toxic Reflex** — *Tier 2 · Anchor: Poison Blade*
- **R1 / R2:** Dodging an attack applies **1 / 2 Poison stacks** to the attacker for **2 / 3 turns**.
- **Trigger:** dodge.
- **Notes:** Stacking follows Toxic Mastery rules. A multi-hit enemy can poison itself once per dodged hit.

**Cruel Intent** — *Tier 2 · Anchor: Assassin's Instinct*
- **R1 / R2:** Your Bleed and Poison damage deal **+25% / +40%** against enemies below 50% HP.
- **Trigger:** Bleed/Poison tick damage calculation.
- **Notes:** Additive with other DoT bonuses (gear, Hemorrhage, etc.).

**Miasmic Veil** — *Tier 2 · Anchor: Smoke Bomb*
- **R1 / R2:** When Smoke Bomb blinds enemies, also apply **1 / 2 Bleed stacks** and **1 / 2 Poison stacks** to each enemy affected.
- **Trigger:** successful Smoke Bomb roll.
- **Notes:** Bleed stacks use Opportunity Strike's current value if owned, otherwise the default Bleed value. Poison stacking requires Toxic Mastery.

**Fan of Knives** — *Tier 2 · Anchor: Opportunity Strike*
- **R1 / R2:** Every **3rd / 2nd** landed turn attack throws knives at all other enemies for **50% / 70% attack**, applying 1 Bleed stack and 1 Poison stack to each.
- **Trigger:** landed turn-attack counter; excludes counters.
- **Notes:** Each knife hit uses normal attack damage against the target's defense and counts as AoE damage. Knife hits cannot trigger extra attacks or spells. This is the prerequisite line for Shadow Twin.

## Tier 3 gating summary

Use `requiresMaxed` only where a T3 directly extends a specific T2 mechanic or branch. Generic T3 skills use the stage-3 fallback gate: any maxed Tier 2 skill with all its upgrades owned.

| Tier 3 skill | Gate type | T2 prerequisite | Why |
|---|---|---|---|
| Crimson Tide | Generic | Any maxed T2 + upgrades | Serves bleed splash across Exsanguinate, Knife Fan, and Blood Oath builds; a specific anchor would break combos. |
| Court of Shadows | Anchored | **Umbral Echo** | Directly spends the dodge-stored echo bank. |
| Death Incarnate | Generic | Any maxed T2 + upgrades | Execution snowball payoff appears in multiple builds without a shared T2. |
| Nightfall | Anchored | **Caltrops** | Extends the miss/blind-lock package. |
| Death's Encore | Anchored | **Twin Fang** | Extends the second-hit/extra-attack Backstab engine. |
| Plaguefather | Generic | Any maxed T2 + upgrades | Cross-build Bleed + Poison payoff; anchoring would narrow several DoT paths. |
| Shatterpoint | Generic | Any maxed T2 + upgrades | Counter/Backstab defense shred; appears across multiple branches. |
| Shadow Twin | Anchored | **Fan of Knives** | Direct upgrade to the knife/bleed-spread package. |
| Assassin's Contract | Anchored | **Vanishing Act** | Resets Vanish/Perfect Dodge; also respects the Vanishing Act ↔ Blood Oath choice. |
| Perfect Form | Anchored | **Momentum** | Directly upgrades Momentum; also respects the Momentum ↔ Graceful Lethality choice. |

## Tier 3 — Capstones

**Crimson Tide** — *Tier 3 · Generic T3 gate*
- **R1 / R2:** Bleed tick damage also splashes **35% / 50%** to all other enemies. When a bleeding enemy dies, its remaining Bleed stacks transfer to the nearest living enemy; when Exsanguinate ruptures a stack, copy 1 Bleed stack to the nearest other enemy.
- **Trigger:** each Bleed tick; bleeding enemy death; Exsanguinate rupture.
- **Notes:** Splash cannot splash again. Transfers respect the target's Bleed cap (oldest stacks are replaced normally).

**Court of Shadows** — *Tier 3 · Anchored: Umbral Echo*
- **R1 / R2:** Every 2 dodges summons a shadow (max **2 / 3** shadows). At end of round, each shadow strikes the lowest-HP living enemy for **35% / 50% attack**.
- **Trigger:** dodge summons; end of round strikes.
- **Notes:** Shadow strikes can apply weapon effects but cannot crit, Backstab, trigger extra attacks, or cast spells. Shadows last for the battle.

**Death Incarnate** — *Tier 3 · Generic T3 gate*
- **R1 / R2:** Executions grant one extra attack this turn and **+8% / +12% crit chance** for the fight (max **3 / 5** stacks). Against bosses, the bonus triggers every **4th / 3rd** landed attack instead.
- **Trigger:** execution (Reaper's Due or killing a non-boss under 25% HP with an attack); boss attack counter.
- **Notes:** Extra attacks follow normal extra-attack rules and cannot recursively grant more from the same kill. Boss trigger includes the extra attack and crit stack but does not execute.

**Nightfall** — *Tier 3 · Anchored: Caltrops*
- **R1 / R2:** If you dodged at least once last round, all enemies are Blinded at round start. Blinded enemies that miss you take **100% / 150% attack**.
- **Trigger:** round start check; enemy miss.
- **Notes:** The miss strike is skill damage, not an attack. Works alongside Caltrops, so a blinded miss can both hurt and re-blind.

**Death's Encore** — *Tier 3 · Anchored: Twin Fang*
- **R1 / R2:** Critical kills grant one extra attack this turn and reset Backstab for your next attack. Critical hits on bosses below 15% HP deal **+200% / +300%** bonus damage instead of executing.
- **Trigger:** critical kill; critical hit on low-HP boss.
- **Notes:** Reset means the next attack can roll Backstab even if it is not the first attack of the turn. Boss bonus applies to the critical hit's damage.

**Plaguefather** — *Tier 3 · Generic T3 gate*
- **R1 / R2:** Once per round, enemies suffering both Bleed and Poison take an extra tick of each at **50% / 75%** power. When a poisoned enemy dies, spread **2 / 3 Poison stacks** and **1 / 2 Bleed stacks** to all other enemies.
- **Trigger:** end-of-round extra tick; poisoned enemy death.
- **Notes:** Extra ticks use current Bleed/Poison values and can crit if DoT crit gear allows. Spread respects stack caps and refreshes durations.

**Shatterpoint** — *Tier 3 · Generic T3 gate*
- **R1 / R2:** Counterattacks and Backstabs reduce the target's defense by **4% / 6%** for the fight, up to **30% / 45%**. Counterattacks can now crit.
- **Trigger:** landed counter or Backstab.
- **Notes:** Defense shred is tracked per enemy and stacks additively. Counter crits use normal crit chance and crit power.

**Shadow Twin** — *Tier 3 · Anchored: Fan of Knives*
- **R1 / R2:** Every **3rd / 2nd** landed turn attack, your shadow strikes the same target for **110% / 160% attack**. If the target is Bleeding, the strike spreads up to **1 / 2 Bleed stacks** to each other enemy.
- **Trigger:** landed turn-attack counter.
- **Notes:** Shadow strikes cannot trigger extra attacks or spells. Spread respects enemy Bleed caps.

**Assassin's Contract** — *Tier 3 · Anchored: Vanishing Act*
- **R1 / R2:** At battle start, mark the highest-max-HP enemy as your Contract. Killing it resets Vanish's once-per-battle use (and Perfect Dodge if owned) and grants an extra attack; at R2 it also grants +20% crit chance for 3 turns. Against a boss, the Contract completes when the boss first falls below **30% / 40% HP** instead.
- **Trigger:** battle start; Contract death or boss threshold.
- **Notes:** Reset allows Vanish to trigger again if the HP condition is still met. Contract completion happens once per battle.

**Perfect Form** — *Tier 3 · Anchored: Momentum*
- **R1 / R2:** Momentum stacks no longer expire and the cap becomes **6 / 8**. At max stacks, attacks against enemies below 50% HP deal **+20% / +30%** damage, and critical hits refresh your Bleed and Poison on the target by **1 / 2 turns**.
- **Trigger:** Momentum stack tracking; attack/DoT refresh.
- **Notes:** Requires Momentum; choosing Graceful Lethality instead locks this capstone. The damage bonus applies to attacks and skill hits but not DoT ticks unless specified by another effect.

## Build paths and combos

| # | Combo | T2 picks | T3 picks | Engine |
|---:|---|---|---|---|
| 1 | Blindspot Plague | Blindspot, Miasmic Veil, Caltrops | Plaguefather, Shatterpoint | Smoke blinds + applies bleed/poison; guaranteed crits; misses punish and re-blind; DoTs cross-tick and spread. |
| 2 | Venom Attrition Tank | Withering Miasma, Sanguine Tonic, Toxic Bloom | Plaguefather | Poison weakens enemies, heals you, and spreads on death. |
| 3 | Bleed Rupture Executioner | Exsanguinate, Reaper's Due, Sanguine Tonic (or Marked for Death) | Crimson Tide, Death Incarnate | Max-stack bleeds rupture on every hit; executions chain extra attacks and crit stacks; bleeds splash and transfer. |
| 4 | Shadow Court Dancer | Umbral Echo, Acrobatic Assault, Caltrops (or Graceful Lethality) | Court of Shadows, Nightfall | Dodge-stored echoes, cleaving counters, accumulating shadows, blind lockdown. |
| 5 | Twin Fang Crit Snowball | Twin Fang, Marked for Death | Death's Encore, Shatterpoint | Second hits and extra attacks Backstab; crit kills loop extra attacks and reset Backstab. |
| 6 | Knife Fan Cleaver | Fan of Knives, Lacerating Strikes, Blindspot | Crimson Tide, Shadow Twin | AoE knives spread bleed/poison; bleed stacks shred defense; blind guarantees crits; Shadow Twin adds heavy spread strikes. |
| 7 | Vanish Duelist | Vanishing Act, Momentum, Caltrops | Assassin's Contract, Nightfall | Vanish blinds and boosts crit; misses punish and re-blind; Momentum ramps; Contract kill resets Vanish/Perfect Dodge. |
| 8 | Blood Oath Reaver | Blood Oath, Sanguine Tonic, Twin Fang | Death Incarnate, Crimson Tide | Pay HP for extra attacks/lifesteal; DoT sustain; second hits Backstab; executions snowball and bleeds splash. |
| 9 | Toxic Reflex Dancer | Toxic Reflex, Umbral Echo, Withering Miasma | Court of Shadows, Plaguefather | Dodges poison attackers; echoes/counters stack poison; Miasma blunts damage; shadows and DoT cross-tick. |
| 10 | Cruel Intent Gloomblade | Cruel Intent, Momentum, Miasmic Veil | Perfect Form, Plaguefather | Spread bleed/poison/blind; DoTs hit harder below 50%; Perfect Form locks in Momentum permanently. |

## Choice-node summary

1. **Withering Miasma ↔ Exsanguinate** — defensive venom attrition vs bleed burst.
2. **Twin Fang ↔ Acrobatic Assault** — second-hit/extra-attack Backstab pressure vs counter cleave.
3. **Blindspot ↔ Reaper's Due** — blind crit engine vs execution threshold.
4. **Blood Oath ↔ Vanishing Act** — self-harm frenzy vs evasive vanish window.
5. **Momentum ↔ Graceful Lethality** — dodge-ramp stacks vs excess-dodge crit conversion.

No listed combo requires both halves of a pair. Anchored T3 skills follow their chosen branch: Court of Shadows/Nightfall require Umbral Echo/Caltrops, Death's Encore requires Twin Fang, Shadow Twin requires Fan of Knives, Assassin's Contract requires Vanishing Act, and Perfect Form requires Momentum.

## Implementation checklist

- Add `tier = 2/3` and `requiresMaxed` only for the six anchored T3 skills above (Court of Shadows → Umbral Echo; Nightfall → Caltrops; Death's Encore → Twin Fang; Shadow Twin → Fan of Knives; Assassin's Contract → Vanishing Act; Perfect Form → Momentum); leave generic T3 skills without `requiresMaxed` to use the stage-3 fallback gate.
- Anchored T3 skills tied to choice-node T2s must also be blocked when the player chooses the partner: Death's Encore (Acrobatic Assault), Assassin's Contract (Blood Oath), Perfect Form (Graceful Lethality).
- Add choice-node partner data to `SkillDef` and enforce in `CanLearn`, `LockReason`, `IsOfferEligible`, `RollOffers`, `RollBossOffers`, and `RefillOffers`.
- Add persistent battle state: echo count, shadow count/list, Momentum stacks/turns, Contract target, Reaper mark, Plaguefather round flag, and per-enemy defense shred.
- Hook timings: battle start, round start, dodge, counter, landed attack, Bleed/Poison application, DoT tick, death, end of round, lethal hit (none for this class).
- Add effect registry entries for Bleed, Poison, Blinded, Marked for Death, Vengeful? (Paladin only), Echoes, Momentum, Contract, and defense shred.
- Keep proc rolls on existing `SkillRoll`; Umbral Echo/Court/Shadow Twin/knives are deterministic triggers and should not inherit Skill Proc unless the trigger is a base skill roll.

