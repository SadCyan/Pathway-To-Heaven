# Tier 2 & 3 Skill Brainstorm — Four Runs + Mix & Match

Exploratory design doc; values are placeholders for simulation. Assumes current Stage 3 rules (`tier`, `requiresMaxed`, maxed base + all modifiers owned for the next tier). "Anchor" = intended Tier 1 prerequisite; prefer no modifiers on T2/T3 until tested.

---

## Run 1 — Branch Engines & Lane Capstones

### Shadowblade
- **Exsanguinate** (T2, Opportunity Strike): Adding Bleed at max stacks ruptures the oldest stack for 80/120% attack before replacing it. *Bleed becomes a burst engine with extra attacks.*
- **Withering Miasma** (T2, Poison Blade): Poisoned enemies deal 2/3% less damage per poison stack, max 12/20%. *Defensive poison attrition build.*
- **Umbral Echo** (T2, Afterimage): Each dodge stores an echo (max 3/4); next main attack releases them as 45/65% attack hits that can apply weapon effects but not extra attacks. *Dodge bank burst.*
- **Reaper's Due** (T2 optional, Assassin's Instinct): Once per battle mark first enemy below 25/35% HP; next hit executes normal enemies or deals +60/100% to bosses.
- **Crimson Tide** (T3, Exsanguinate): Bleed damage splashes 35/50% to other enemies; dead/ruptured bleeds transfer remaining stacks to nearest enemy.
- **Court of Shadows** (T3, Umbral Echo): Every 2 dodges summons a shadow (max 2/3) that strikes at end of round for 35/50% attack and applies weapon effects.
- **Death Incarnate** (T3 optional, Reaper's Due): Executions grant an extra attack and +8/12% crit for the fight (max 3/5); boss bonus triggers every 4/3 attacks.

### Spellweaver
- **Conflagration** (T2, Fireball): Burning enemies take +10/18% damage; burning enemy deaths explode for 12/20% max HP to others and ignite them 1 turn.
- **Event Horizon** (T2, Telekinesis): Frozen/stunned/pushed enemies take +15/25% from you; when control ends, deal 60/100% attack and gain 1/2 Arcane stacks.
- **Spell Echo** (T2, Arcane Buildup): Successful skill trigger rolls grant 1 Arcane stack and +6/9% attack damage this round (max +18/27%).
- **Arcane Singularity** (T3, Spell Echo): Every 3/2 rounds reaching max stacks lets next attack discharge all stacks for 20/30% attack per stack split across enemies, then regain half stacks.
- **Cinderstorm** (T3, Conflagration): Fireball also hits others for 40/60% and ignites them 1 turn; burn damage +25/40%.
- **Absolute Zero** (T3 optional, Event Horizon): Control lasts +1 turn (boss immunity still applies); controlling grants 3/5% max HP shield once per round; controlled deaths shatter for 40/60% attack.

### Paladin
- **Martyr's Vow** (T2, Sacred Barrier): Barrier absorption stores 35/50% as Zeal (cap 10/16% max HP). Consecration adds/consumes Zeal; barrier break releases it to all enemies.
- **Verdict of the Just** (T2, Judgment): Stun blocked by boss immunity instead deals +50/80% attack and grants 4/6% max HP barrier; stunned enemies take +15/25%.
- **Sanctified Flame** (T2, Radiant Ward): Healing deals 60/90% of restored HP split across enemies; overheal becomes 25/40% barrier once per round.
- **Unbroken Oath** (T3, Martyr's Vow): Once per battle lethal damage leaves 1 HP; barrier bursts for stored Zeal + 80/120% defense and heals 10/15%.
- **Radiant Paragon** (T3, Verdict of the Just): Heal, barrier absorb, and stun each grant Radiance (max 6/5); at max, next attack is a guaranteed Judgment crit and heals 6/8%.
- **Eternal Sanctum** (T3 optional, Sanctified Flame): Consecration always triggers at 50/75% without a barrier; each heal boosts its next hit +10/15% (max 3).

## Run 2 — Systems Remix (Marks, Tempo, Deterministic Cycles, Conversion)

### Shadowblade
- **Marked for Death** (T2, Death Mark or Instinct): Mark healthiest enemy; it takes +12/20% damage from you. On death mark passes to healthiest remaining enemy.
- **Twin Fang** (T2, Backstab): Second hits and extra attacks can trigger Backstab (Rank 1 at -25% chance, Rank 2 full chance). *Off-hand/second-strike build.*
- **Toxic Bloom** (T2, Poison Blade): When a poisoned enemy dies, its poison stacks spread to all other enemies (cap 2/4 stacks each).
- **Sanguine Tonic** (T2, Opportunity or Poison): Bleed and poison damage you deal heals you for 15/25% of damage dealt. *DoT sustain attrition.*
- **Acrobatic Assault** (T2, Afterimage): Counterattacks also hit all other enemies for 35/50% of their damage. *Counter build becomes AoE.*
- **Caltrops** (T2 optional, Smoke Bomb): Enemies that miss you take 40/70% attack and are Blinded for their next attack.
- **Nightfall** (T3, Acrobatic Assault or Smoke): If you dodged last round, all enemies are Blinded at round start; blinded enemies that miss you take 100% attack.
- **Death's Encore** (T3, Twin Fang): Critical kills grant an extra attack this turn and reset Backstab for the next attack; crits on bosses below 15% HP deal +200% instead of executing.
- **Plaguefather** (T3, Toxic Bloom): Once per round, enemies suffering both Bleed and Poison take an extra tick of each at 50%; poisoned deaths spread poison and 1 Bleed stack to all enemies.
- **Shatterpoint** (T3, Acrobatic Assault or Twin Fang): Counterattacks and Backstabs reduce target defense 4/6% for the fight (max 30/45%); counters can crit.

### Spellweaver
- **Flashpoint** (T2, Fireball): Fireball hitting a burning enemy consumes its burn, instantly dealing all remaining burn damage + 40/70% attack; if it kills, burn spreads to one enemy.
- **Hypothermia** (T2, Frost Nova or Telekinesis): Enemies that were Frozen, Stunned, or Pushed deal 25/35% less damage for 2 turns after control ends. *Defensive control.*
- **Arcane Ritual** (T2, Arcane Buildup): Every 3/2 rounds, cast your learned Fireball and Chain Lightning at 50/75% power regardless of trigger rolls. *Deterministic spell cycle.*
- **Mana Burn** (T2, Overcharge): Overcharged attacks apply Mana Burn for 2 turns: target takes +10/15% spell damage and deals 10/15% less damage.
- **Stormwell** (T2, Chain Lightning): Chain Lightning grants 2/3% max HP shield and 1 Arcane stack per enemy struck (once per trigger). *Sustain/stack lightning.*
- **Simulacrum** (T2, Mana Siphon or Buildup): The first skill trigger each round repeats at 50/75% power. *Proc engine payoff.*
- **Frostbound Heart** (T3, Hypothermia): At round start, if no enemy is frozen, Freeze fastest enemy 1 turn (bosses once every 3 rounds); frozen enemies take +25/40% and shatter for 30/50% max HP on death.
- **Meteor Fall** (T3, Flashpoint): Every 4/3 rounds a meteor hits all enemies for 80/120% attack and burns 2 turns; if Fireball is owned it triggers on all enemies at 50/75% instead.
- **Mana Font** (T3, Arcane Ritual): Arcane stack cap +5/8; gain 2 Arcane stacks at round start; when stacks are spent, keep 2/3 stacks.
- **Living Spellbook** (T3 optional, Simulacrum): Summon an arcane familiar at battle start that casts a learned Fireball/Chain Lightning every 2/3 rounds at 50/75% power.

### Paladin
- **Sword of Faith** (T2, Crusader's Smite or Devout Strike): Your attacks deal bonus damage equal to 30/50% of your defense. *Defense stacking works on every attack, not just Consecration.*
- **Chains of Light** (T2, Judgment): Judgment stuns also chain to one other enemy for 1 turn; stunned enemies take +10/15% damage from Consecration.
- **Penitent's Fury** (T2, Aegis of Faith or Retribution): Taking health damage grants Penance (max 5/7): each stack +4/6% attack and +2/3% damage reduction for the fight. *Works even through barrier's 25% leak.*
- **Standard of Dawn** (T2, Sacred Barrier or Consecration): Plant a banner for 4/5 rounds: Consecration, Retribution, and Smite deal +20/30%; expiry heals 5/8% max HP.
- **Wrathful Reckoning** (T2, Radiant Ward or Avatar of Light): When barrier breaks, next 2/3 attacks deal +30/50% damage and cannot miss. *Barrier-break burst window.*
- **Crusader's Ascension** (T3, Sword of Faith): Smite and Judgment each grant a Crusade stack (max 6/4): +4/6% attack and +2/3% defense for the fight; at max, both trigger together every 3rd attack.
- **Host of Light** (T3, Standard of Dawn): Every 3rd round a Spirit Paladin fights for 2 rounds, attacking for 50/75% attack + defense and casting Consecration at 50% power.
- **Everlasting Sanctuary** (T3, Wrathful Reckoning): At round start, if barrier is below 4/6% max HP, restore barrier to that amount. *Sustainable barrier engine.*
- **Guilty Verdict** (T3 optional, Chains of Light): Enemies stunned or hit by Judgment become Guilty: +20/30% damage taken, no regeneration; Guilt spreads on death.

---

## Mix & Match — Top 5 Combos Per Class (from Runs 1–3)

### Shadowblade
1. **Blindspot Plague** — T2: Blindspot, Miasmic Veil, Caltrops. T3: Plaguefather, Shatterpoint. *Smoke blinds everyone, applies bleed/poison, all attacks vs blinded are guaranteed crits, misses punish enemies, DoTs tick extra and spread, crits/counters shred defense.* Core: Smoke Bomb, Poison Blade, Opportunity Strike, Toxic Mastery, Afterimage.
2. **Venom Attrition Tank** — T2: Withering Miasma, Sanguine Tonic, Toxic Bloom. T3: Plaguefather. *Poison stacks reduce enemy damage, heal you, and spread on death; outlast everything while poison ramps.* Core: Poison Blade, Toxic Mastery, Vanish/Afterimage.
3. **Bleed Rupture Executioner** — T2: Exsanguinate, Reaper's Due, Sanguine Tonic (or Marked for Death). T3: Crimson Tide, Death Incarnate. *Max-stack bleeds rupture on every hit, executions grant extra attacks/crit stacks, bleeds splash/transfer to next target.* Core: Opportunity Strike, Assassin's Instinct, Death Mark, Hemorrhage; Extra Attack/Second Strike gear.
4. **Shadow Court Dancer** — T2: Umbral Echo, Acrobatic Assault, Caltrops (or Graceful Lethality). T3: Court of Shadows, Nightfall. *Each dodge stores burst, counterattacks cleave, shadows accumulate and strike each round, blind-lock punishes misses.* Core: Afterimage, Evasion Mastery, Vanish, Smoke Bomb.
5. **Twin Fang Crit Snowball** — T2: Twin Fang, Marked for Death. T3: Death's Encore, Shatterpoint. *Second hits/extra attacks also Backstab, crit kills chain extra attacks and reset Backstab, marked targets keep the engine rolling; defense shred ramps.* Core: Backstab, Death Mark, Assassin's Instinct; off-hand Second Strike gear.

### Spellweaver
1. **Burn Detonation Chain** — T2: Conflagration, Flashpoint, Explosive Rune. T3: Cinderstorm, Meteor Fall. *Burn everyone, Flashpoint consumes remaining burn for burst, burning deaths chain explosions, Fireball becomes AoE and burns harder, periodic meteors keep the board lit.* Core: Fireball, Inferno, Flame Mastery.
2. **Arcane Battery Singularity** — T2: Spell Echo, Arcane Ritual (or Stormwell), Mana Burn. T3: Arcane Singularity, Mana Font. *Every proc/CD feeds stacks and attack damage; reaching max stacks discharges a giant AoE but retains half, Mana Font raises cap/retention so discharges keep coming.* Core: Arcane Buildup, Arcane Mastery, Mana Surge, Elemental Surge; Skill Proc gear.
3. **Frost Control Warden** — T2: Event Horizon, Hypothermia, Glacial Aegis (or Aetherflow). T3: Absolute Zero, Frostbound Heart. *Control effects amplify your damage and feed stacks, weakened enemies hit softer, shields chill attackers, freeze lands reliably and shatters on death.* Core: Telekinesis, Frost Nova, Arcane Shield, Force Field, Electrocute, Mana Siphon.
4. **Elemental Harmony Storm** — T2: Prismatic Infusion, Arcane Ritual, Flashpoint. T3: Elemental Harmony, Meteor Fall. *Attack procs apply random elements, ritual guarantees fire/lightning casts, Flashpoint detonates burn; once fire+lightning+frost are all present, every spell repeats and gains a stacking damage bonus.* Core: Fireball, Chain Lightning, Frost Nova (or a frost item/trigger? Frost Nova kill trigger), Elemental Surge.
5. **Phoenix Blood Mage** — T2: Blood of the Arcane, Aetherflow, (Glacial Aegis optional). T3: Phoenix Rebirth, Time Stop. *Spend health for rapid stacks, Mana Siphon heals and overheal becomes shields, then cheat lethal with Phoenix Rebirth/Time Stop and reset the burst.* Core: Arcane Buildup, Mana Siphon, Arcane Shield, Chain Lightning/Fireball.

### Paladin
1. **Zeal Fortress** — T2: Martyr's Vow, Sword of Faith, Shield Bash. T3: Unbroken Oath, Sunforged Avatar (or Everlasting Sanctuary). *Absorbed damage becomes Zeal spent by Consecration, defense scales every basic attack, barrier breaks release Zeal and fortify attacks; Unbroken Oath turns a lethal hit into a holy burst.* Core: Sacred Barrier, Consecration, Aegis of Faith, Retribution, Avatar of Light, Sanctuary.
2. **Inquisitor Lockdown** — T2: Chains of Light, Verdict of the Just, Charged Faith. T3: Final Judgment, Guilty Verdict. *Judgment chains stuns, blocked boss stuns convert to damage/barrier, stunned/Guilty enemies take increased damage, Final Judgment doubles trigger rate and shreds bosses.* Core: Judgment, Final Verdict, Weight of Law, Crusader's Smite; Extra Attack gear.
3. **Radiant Cleric** — T2: Sanctified Flame, Charged Faith, Wrathful Reckoning. T3: Radiant Paragon, Choir of Dawn. *Every heal deals damage and grants barrier/charges, free double Consecrations fire off, heals/stuns/absorbs feed Radiance into guaranteed Judgment crits, bonus healing powers everything.* Core: Devout Strike, Lay on Hands, Radiant Ward, Sacred Renewal, Consecration.
4. **Unburdened Penitent** — T2: Unburdened Faith, Penitent's Fury, Battle Trance. T3: Avatar of Retribution, Crusader's Ascension. *No-barrier Paladin takes small hits on purpose: Penance and Battle Trance ramp attack/defense, heals are stronger, Retribution triggers on every hit with defense scaling and splashes, Smite/Judgment stack Crusade.* Core: Retribution, Devout Strike, Lay on Hands, Judgment, Crusader's Smite; lifesteal/defense gear.
5. **Consecration Barrage** — T2: Sanctified Strikes, Standard of Dawn, Charged Faith. T3: Sunforged Avatar, Choir of Dawn. *Attacks cast focused Consecrations, banner buffs all holy damage, charges release double Consecration, defense splash adds AoE on every swing, heals also trigger Consecration without needing barrier.* Core: Consecration, Crusader's Smite, Judgment, Devout Strike, Lay on Hands; defense gear.

---

## Round 2 — Ranks 6–10, 20-T2 Slates, and Choice-Nodes

### New T2 skills added to reach 20 per class

Shadowblade (+3):
- **Lacerating Strikes** (Opportunity Strike): Bleed stacks reduce target defense 2/3% per stack (max 10/15%).
- **Toxic Reflex** (Poison Blade): Dodging an attack applies 1/2 poison stacks to the attacker for 2/3 turns.
- **Cruel Intent** (Assassin's Instinct): Bleed and poison deal +25/40% damage to enemies below 50% HP.

Spellweaver (+4):
- **Icicle** (Frost Nova): Every 3rd/2nd attack hurls an icicle for 70/100% attack and Chills target 2 turns: chilled enemies deal 20/30% less and take +10/15% from frost effects.
- **Reactive Ward** (Arcane Shield): When your shield absorbs a hit, gain 1 Arcane stack and deal 25/40% attack to the attacker.
- **Focused Casting** (Mana Siphon): If you took no health damage last round, your attacks and spells deal +20/30% this round.
- **Spellbreak** (Telekinesis): Every 4th/3rd attack silences target 1 turn; silenced enemies take +10/15% spell damage.

Paladin (+6):
- **Vengeful Mark** (Retribution): Enemy hits mark it Vengeful 2 turns; next attack on it deals +30/50% and cannot miss.
- **Aegis Pulse** (Sacred Barrier): Gaining a barrier deals 25/40% attack + 25/40% defense to all enemies (once per round).
- **Dawnfire Brand** (Consecration): First landed attack each round while barrier is active burns target for 3/5% max HP for 2 turns; burning enemies take +10/15% from Smite/Consecration.
- **Righteous Fury** (Judgment): Crits reduce next Judgment counter by 1/2 and grant 2/3% max HP barrier.
- **Stalwart Heart** (Lay on Hands): Once per battle below 40% HP, take 20/30% less damage for 2 rounds and heal 5/8% max HP at start of each.
- **Holy Charge** (Crusader's Smite): First attack each battle deals +50/80%, cannot miss, grants 5/8% max HP barrier; if it kills, gain an extra attack.

T3 counts already meet the target: Shadowblade 10, Spellweaver 11, Paladin 11.

### Next 5 combos per class (ranks 6–10)

**Shadowblade**
6. **Knife Fan Cleaver** — T2: **Fan of Knives, Lacerating Strikes, Blindspot**; T3: **Crimson Tide, Shadow Twin**. Every few attacks throws AoE knives applying bleed/poison; Lacerating turns bleed stacks into defense shred; blind guarantees crits; Shadow Twin adds heavy strikes and bleed spreads.
7. **Vanish Duelist** — T2: **Vanishing Act, Momentum, Caltrops**; T3: **Assassin's Contract, Nightfall**. Vanish blinds all and boosts crit; missed attacks get punished and re-blind; dodge/crit ramp stacks; contract kill resets Vanish/Perfect Dodge.
8. **Blood Oath Reaver** — T2: **Blood Oath, Sanguine Tonic, Twin Fang**; T3: **Death Incarnate, Crimson Tide**. Pay HP for extra attacks and lifesteal; DoT heals offset cost; second hits Backstab; executions snowball crit/extra attacks while bleeds splash.
9. **Toxic Reflex Dancer** — T2: **Toxic Reflex, Umbral Echo, Withering Miasma**; T3: **Court of Shadows, Plaguefather**. Dodges poison attackers, counters/echoes apply more stacks, Miasma blunts damage, shadows spread poison and cross-tick with bleeds.
10. **Cruel Intent Gloomblade** — T2: **Cruel Intent, Momentum, Miasmic Veil**; T3: **Perfect Form, Plaguefather**. Blind/poison/bleed spread + execute-range DoT amp; Momentum becomes permanent at Perfect Form; DoTs and crits finish weakened packs.

**Spellweaver**
6. **Icicle Shatterlock** — T2: **Icicle, Elemental Attunement, Glacial Aegis**; T3: **Frostbound Heart, Absolute Zero**. Icicles add cold hits and chill; first spell each round is empowered; shields chill attackers; guaranteed freezes shatter enemies.
7. **Living Storm Engine** — T2: **Stormwell, Time Slip, Mana Burn**; T3: **Living Spellbook, Mana Font**. Chain Lightning shields/stacks per enemy hit; time slips add attacks/stacks; overcharge applies Mana Burn; familiar casts free spells and Mana Font retains stacks.
8. **Mirror Ward Mage** — T2: **Simulacrum, Reactive Ward, Focused Casting**; T3: **Mimicry, Time Stop**. First trigger repeats each round; shield hits retaliate and build stacks; unhit rounds boost damage; Mimicry copies an enemy trait and Time Stop saves a bad turn.
9. **Spellbreak Repression** — T2: **Spellbreak, Hypothermia, Mana Burn**; T3: **Arcane Singularity, Mana Font**. Silences and control-debuff keep enemies harmless; overcharge marks amplify spell damage; stacks discharge into Singularity bursts while Mana Font sustains them.
10. **Focused Tempo Chant** — T2: **Focused Casting, Elemental Attunement, Time Slip**; T3: **Time Stop, Phoenix Rebirth**. Extra attacks and empowered first spells stack with unhit-round damage; Time Stop/Phoenix Rebirth cover the glass-cannon risk.

**Paladin**
6. **Relic Templar** — T2: **Relic of the Dawn, Holy Charge, Sword of Faith**; T3: **Host of Light, Sunforged Avatar**. Random blessing + huge opener + defense-scaling attacks; Crusade stacks and spirit paladin add pressure while barrier boosts defense splash.
7. **Aegis Pulse Nova** — T2: **Aegis Pulse, Dawnfire Brand, Shield Bash**; T3: **Everlasting Sanctuary, Avatar of Retribution**. Barrier gains pulse AoE damage, shield bash stuns, first hits brand/burn, barrier auto-repairs each round, Retribution triggers on every hit.
8. **Vengeful Crit Zealot** — T2: **Vengeful Mark, Righteous Fury, Battle Trance**; T3: **Crusader's Ascension, Radiant Paragon**. Taking hits marks targets; crits accelerate Judgment and grant barriers; Battle Trance ramps attack; Ascension/Radiant Paragon convert holy triggers into free burst Judgments.
9. **Stalwart Martyr** — T2: **Stalwart Heart, Martyr's Vow, Penitent's Fury**; T3: **Unbroken Oath, Eternal Sanctum**. Low-HP damage reduction + stored Zeal + Penance stacks; Unbroken Oath turns death into a Zeal/defense nova; Eternal Sanctum keeps Consecration going without barrier.
10. **Barrier Pulse Cleric** — T2: **Aegis Pulse, Sanctified Flame, Charged Faith**; T3: **Choir of Dawn, Radiant Paragon**. Every heal deals damage and creates barrier; Aegis Pulse converts every barrier gain into AoE; Charged Faith fires double Consecrations; Choir heals trigger more Consecration and Radiance drives guaranteed Judgment crits.

### Choice-node pairs (mutually exclusive T2)

Shadowblade:
1. **Withering Miasma ↔ Exsanguinate** — defensive venom attrition vs bleed burst.
2. **Twin Fang ↔ Acrobatic Assault** — dual-wield Backstab pressure vs counter/evasion cleave.
3. **Blindspot ↔ Reaper's Due** — blind crit engine vs execution threshold.
4. **Blood Oath ↔ Vanishing Act** — self-harm frenzy vs evasive vanish window.
5. **Momentum ↔ Graceful Lethality** — dodge-ramp stacks vs overcap dodge conversion.

Spellweaver:
1. **Conflagration ↔ Icicle** — fire burn/explosion vs frost shard/chill.
2. **Flashpoint ↔ Hypothermia** — burn detonation vs control mitigation.
3. **Arcane Ritual ↔ Simulacrum** — deterministic spell cycle vs trigger repetition.
4. **Mana Burn ↔ Focused Casting** — aggressive overcharge debuff vs patient empowered casting.
5. **Event Horizon ↔ Spellbreak** — control amplification vs silence lockdown.

Paladin:
1. **Martyr's Vow ↔ Unburdened Faith** — barrier-as-resource vs no-barrier zealot.
2. **Sword of Faith ↔ Sanctified Strikes** — defense-scaled attacks vs attack-count Consecration.
3. **Verdict of the Just ↔ Righteous Fury** — boss stun conversion vs crit-accelerated Judgment.
4. **Sanctified Flame ↔ Dawnfire Brand** — heal-to-holy-fire vs burn-on-hit.
5. **Charged Faith ↔ Battle Trance** — banked burst charges vs slow attack ramp.

No combo above (ranks 1–10) requires both halves of any pair. Implementation: `CanLearn` should return false for a skill if its paired node is owned, `LockReason` should show "Excluded by [chosen skill]", and `RefillOffers`/pending offers should strip any newly ineligible partner.

### Final slate counts

| Class | Unique T2 | Choice-node T2 | Normal T2 | T3 |
|---|---:|---:|---:|---:|
| Shadowblade | 20 | 10 (5 pairs) | 10 | 10 |
| Spellweaver | 20 | 10 (5 pairs) | 10 | 11 |
| Paladin | 20 | 10 (5 pairs) | 10 | 11 |
| **Total** | **60** | **30** | **30** | **32** |

