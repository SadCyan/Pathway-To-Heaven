# Summoner — Class Plan, T1 Foundation, T2 & T3 Brainstorm

> Organized class doc: [`ClassDesign/Summoner.md`](../ClassDesign/Summoner.md) (includes the
> Stage 11 Tier 1 baseline). This file remains the design/planning notes.

Design-only planning document. Numbers are placeholders for simulation. Tier 2 / Tier 3 use **R1 / R2** ranks.
References checked: `second_feedback.txt`, `second-feedback-plan.md`, `second-feedback-plan-detailed.md` (Stage 11),
`stages/stage-8-shield-rework.md`, `stages/stage-9-boss-reward-choice.md`, `third-wave-stages/tier-2-3-skill-brainstorm-runs.md`.

**Class fantasy:** You never swing a weapon. You call spirits and raise totems; the battlefield is a living camp
around you. You are the conductor, not the blade. Your strength is **presence**: every ally on the field is another
action, another shield, another voice.

**Unique playstyle:** Deterministic **summon rotation** instead of a direct hero attack; max 3 active summons;
oldest summon fades when a 4th is called. Every learned summon-producing skill joins the rotation
(`Call Spirit Wolf → Spark Wisp → Healing Totem → Stone Totem → Avatar of the Wild`). The tension is between
**keeping summons alive** and **churning them on purpose** (fades trigger heals, bursts, extra actions).
No direct basic attack, FollowUps, Counter, or direct-attack gear procs. Summons are untargetable allies with no HP.
All summon damage/heal/shield scales off the Summoner's attack stat. Shared shield rule: shields absorb at most 75%
of each landed hit; 25% always reaches health.

---

## T1 Foundation (approved Stage 11 baseline)

The T1 kit is the Stage 11 design and is kept as the canonical starting point.

### Base skills (10)
| Skill | Ranks | Effect |
|---|---:|---|
| Call Spirit Wolf | 3 | Adds Spirit Wolf to rotation (4 rounds). Strikes first living enemy for 55% / 70% / 85% attack each Summon Phase. Fallback wolf without this skill: 35% attack, 3 rounds. |
| Spark Wisp | 3 | Adds Spark Wisp (3 rounds). Deals 35% / 45% / 55% attack to all enemies each Summon Phase. |
| Healing Totem | 3 | Adds Healing Totem (4 rounds). Heals hero 25% / 35% / 45% attack each Summon Phase. |
| Stone Totem | 3 | Adds Stone Totem (4 rounds). Grants shield equal to 30% / 40% / 50% attack each Summon Phase. |
| Feral Bond | 3 | Minions deal +15% / 22% / 30% damage. |
| Totem Mastery | 3 | Totem effects +15% / 22% / 30% stronger (heal, shield, Avatar damage/shield). |
| Spirit Feast | 3 | When a summon fades, heal 20% / 30% / 40% attack. |
| Rite of the Hunt | 3 | Every 4 / 3 / 2 Summon actions, also summon a Rite Spirit Wolf (3 rounds) striking for 50% / 65% / 80% attack. |
| Ancestral Guard | 3 | While at least one summon is active, take 6% / 9% / 12% less damage (pre-shield, combined cap 40%). |
| Avatar of the Wild | 2 | Adds Avatar of the Wild totem (5 rounds). Each Summon Phase deals 90% / 120% attack to all enemies and grants shield equal to 40% / 55% attack. |

### Modifiers (18)
Alpha Wolf (2: wolf +1/+2 attacks), Twin Howl (1: wolf +1 attack), Blazing Wisp (2: wisp +1/+2 pulses),
Echoing Spark (2: wisp queues +1/+2 pulses for its first active Summon Phase), Soothing Totem (2: +1/+2 heals), Renewing Totem (1: queued heal + shield on first active Summon Phase),
Reinforced Stone (2: +1/+2 shield actions), Sturdy Totem (1: queued shield action for first active Summon Phase), Pack Leader (1: minions extra attack vs <50% HP enemy),
Spirit Link (1: totem summon makes other totems act), Endless Hunger (2: new summon queues +1/+2 actions for its first active Summon Phase), Spirit Burst (1: fade deals 50% attack AoE),
Hunter's Rhythm (2: Rite needs 1/2 fewer Summon actions), Feral Hunt (2: Rite wolf +1/+2 attacks), Elder Ward (1: Ancestral Guard hit gives summons extra action next phase),
Spirit Aegis (1: fade makes oldest remaining summon act immediately), Primal Fury (2: Avatar +1/+2 attacks), Enduring Wilds (1: Avatar queues an extra action for its first active Summon Phase).

### T1 Synergistic Combos
1. **Wolfpack Hunt** — Call Spirit Wolf + Alpha Wolf + Twin Howl + Feral Bond + Pack Leader + Rite of the Hunt + Hunter's Rhythm + Feral Hunt. A single-target shredder; Rite wolves refill the pack while Spirit Feasts/summons keep the rotation moving.
2. **Grand Carousel** — Call Spirit Wolf + Spark Wisp + Healing Totem + Stone Totem + Avatar of the Wild + Soothing Totem + Reinforced Stone + Spirit Link + Totem Mastery. Cycles every ally in order; each totem summon triggers Spirit Link, keeping all four effects rolling.
3. **Funeral Pyre** — Spark Wisp + Rite of the Hunt + Spirit Feast + Endless Hunger + Spirit Burst + Spirit Aegis + Spirit Link. Short-lived summons are meant to fade: every expiry/replacement heals, bursts the pack, and lets the oldest survivor act immediately.
4. **Opening Fanfare** — Any summon skills + Endless Hunger + Echoing Spark + Renewing Totem + Sturdy Totem + Enduring Wilds. Every summon queues a burst and shields for its first active Summon Phase, rather than acting on the round it arrives.
5. **Avatar Ascendant** — Avatar of the Wild + Primal Fury + Enduring Wilds + Totem Mastery + Spirit Link + Healing Totem/Stone Totem. Avatar turns are AoE + shield walls; Spirit Link turns support-totem turns into extra Avatar actions.
6. **Guardian Chorus** — Ancestral Guard + Elder Ward + Spirit Aegis + Spirit Feast + Endless Hunger. Taking hits feeds extra summon actions; fades feed heals and more actions; the hero is hardest to kill while the field stays crowded.

---

## T2 / T3 Brainstorm — Four Iterations

### Iteration 1 — Role Expansion (raw branches)
- Wolf branch: pack kill snowball, alpha kill command, wolves mark prey, Rite wolf persistence.
- Wisp branch: Spark Mark debuff, chaining pulses, lingering embers on death.
- Healing branch: overheal shield, heal-to-action, bloodroot bloom, cleansing aura.
- Stone branch: thorns on shield absorb, shield-break nova, bulwark aura.
- Fade branch: shorter durations + bigger summon payoff, fade shields, fade extra actions, resurrection echo.
- Full-board branch: 3-summon defensive/offensive bonuses, eternal vigil, full-board retaliation.
- Rotation branch: double summon actions, opening summons, bonus convergence turns, kill-granted extra actions.
- Avatar branch: Avatar-focused amplification, prismatic Avatar, Avatar rebirth, titan form.
- Rite/debuff branch: Rite riders, prey marks, ancestral vengeance.

### Iteration 2 — Hooks, Conversion & Anti-Overlap
- Convert existing categories rather than adding raw stats: minions = wolf/wisp; totems = healing/stone/Avatar.
- Use fade, summon, Summon Phase, kill, and enemy-hit hooks (already in `SummonerBattle` architecture).
- Avoid duplicating T1 modifiers: extra actions stay on T1 modifiers; T2 adds new triggers, marks, and conversions.
- New statuses: **Spark Mark** (wisp debuff), **Pack** (wolf kill stacks), **Spirit Bloom** (heal-to-action), **Remnant** (fade bank).
- Cap every recursive path once/round; extra actions granted by T2/T3 do not advance the rotation or Rite counter.
- Candidate T2 count expanded to 26; several raw "more damage" ideas cut.

### Iteration 3 — Choice-Node Tensions & Anchors
Paired opposing philosophies: pack vs totem circle; fade churn vs full board; spread debuff vs Avatar focus;
stone bulwark vs healing bloom; retaliation vs kill-snowball. Each node anchored to its natural T1 base.
T3 split into anchored branch capstones and generic field-wide capstones. Cut overlap with Spirit Link/Elder Ward.

### Iteration 4 — Combo Stress Test and Final Trim
Validated every combo below avoids both halves of any pair and satisfies every anchored T3 requirement.
Caps added for once-per-round triggers, immediate-action stacks, and max-stack wolf attacks. Final: 20 T2
(10 choice in 5 pairs + 10 normal) and 10 T3 (6 anchored + 4 generic).

---

## Top 10 Combos

| # | Combo | T2 picks | T3 picks | Engine |
|---:|---|---|---|---|
| 1 | Apex Hunt | Hunting Pack, Blood Rite, First Howl | Apex Predator | Wolf kill chains feed extra wolf attacks and permanent Pack stacks; Rite wolves heal and refill the pack. |
| 2 | Grand Chorus | Harmonic Circle, Totem Conduit, Worldheart | Grand Chorus | Totem echoes trigger off one another; every totem turn generates extra actions and shields/heals. |
| 3 | Ashen Wake | Funeral Rites, Spirit Legacy, Deathwatch | Eternal Wake | Short summons fade constantly: heals, fade-bursts, shield, and stacked immediate actions on the next summon. |
| 4 | Unbroken Circle | Eternal Vigil, Worldheart, Soothing Aura | Unbroken Circle | Keep 3 summons alive for damage reduction, summon damage, retaliation, and emergency healing. |
| 5 | World Titan | Primal Vessel, Smoldering Spark, Deathwatch | World Titan | Avatar carries the damage/shield while others feed it extra actions; World Titan doubles down and revives once. |
| 6 | Verdant Overgrowth | Bloodroot Bloom, Soothing Aura, Spirit Legacy | Verdant Overgrowth | Healing Totem overheal shields and repeatedly grants extra actions while extending all summon durations. |
| 7 | Sparkweave Storm | Sparkweave, Feral Chorus, Smoldering Spark | Primal Convergence | Spark Marks amplify every summon's damage; wisp pulses spread marks and minion repeat turns cash them out. |
| 8 | Ancestral Bulwark | Living Bulwark, Ancestral Vengeance, Shatter Ward, Eternal Vigil | Unbroken Circle, Call of the Ancients | Shields and hits both punish attackers; full board + retaliation + lethal-save make the hero a porcupine. |
| 9 | Guiding Harvest | Guiding Spirits, Feral Chorus, First Howl | Reaping Tide, Primal Convergence | Every kill gives summons extra actions and durations; summon damage accelerates the next kill. |
| 10 | Primal Convergence | First Howl, Feral Chorus, Deathwatch, Harmonic Circle | Primal Convergence, Spirit Sovereign | Opening extra wolf + repeat minion phases + convergence burst turns; Spirit Sovereign adds a free action each round. |

*Combo 10 uses Harmonic Circle (not Hunting Pack); all other pairs are also single-sided.*

---

## Tier 2 — Choice-Node Pairs (10 skills, 5 pairs)

**T2 gate:** anchor max rank + all its modifiers owned at rank 1+. Choice nodes exclude their partner.

### Pair 1 — **Hunting Pack** ↔ **Harmonic Circle**
**Hunting Pack** — *Choice node (excludes Harmonic Circle) · Anchor: Rite of the Hunt*
- **R1 / R2:** Spirit Wolves and Rite Wolves last **+1** round. When a wolf kills an enemy, it immediately performs **1 / 2** extra attacks on the nearest enemy (once per round).
- **Notes:** Extra attacks count as part of that Summon Phase and use current wolf attack percentage.

**Harmonic Circle** — *Choice node (excludes Hunting Pack) · Anchor: Totem Mastery*
- **R1 / R2:** Totem actions echo at **30% / 50%** power (same effect on a valid target; echoes cannot trigger further echoes or other totem actions).

### Pair 2 — **Funeral Rites** ↔ **Eternal Vigil**
**Funeral Rites** — *Choice node (excludes Eternal Vigil) · Anchor: Spirit Feast*
- **R1 / R2:** Your summons' durations are reduced by **1 / 2** rounds (minimum 1). Whenever a summon fades, your next summon is conjured with **+20% / +35%** power and performs 1 extra immediate action.
- **Notes:** "Power" multiplies its percentages before rounding; extra action follows Endless Hunger ordering.

**Eternal Vigil** — *Choice node (excludes Funeral Rites) · Anchor: Ancestral Guard*
- **R1 / R2:** While you have at least 2 active summons, take **5% / 8%** less damage (adds with Ancestral Guard). While you have 3 active summons, your summons perform their actions at **+12% / +18%** power.

### Pair 3 — **Sparkweave** ↔ **Primal Vessel**
**Sparkweave** — *Choice node (excludes Primal Vessel) · Anchor: Spark Wisp*
- **R1 / R2:** Spark Wisp pulses mark every enemy hit with **Spark Mark** for 2 turns; marked enemies take **+6% / +10%** damage from all your summons. A marked enemy's death spreads the mark to one other enemy for 2 turns.

**Primal Vessel** — *Choice node (excludes Sparkweave) · Anchor: Avatar of the Wild*
- **R1 / R2:** While Avatar of the Wild is active, other summons act at **-25%** power, but Avatar deals **+30% / +50%** more damage and grants **+15% / +25%** stronger shields (additive with Totem Mastery). Whenever a non-Avatar summon fades or is replaced, Avatar immediately performs 1 extra attack-and-shield action.

### Pair 4 — **Living Bulwark** ↔ **Bloodroot Bloom**
**Living Bulwark** — *Choice node (excludes Bloodroot Bloom) · Anchor: Stone Totem*
- **R1 / R2:** When a Stone Totem shield absorbs part of an enemy hit, the attacker takes damage equal to **25% / 40%** of the absorbed amount (once per enemy turn per attacker).

**Bloodroot Bloom** — *Choice node (excludes Living Bulwark) · Anchor: Healing Totem*
- **R1 / R2:** Once per round when Healing Totem heals you, your oldest active summon immediately performs 1 extra action and you gain a shield equal to **20% / 30%** of the actual HP restored. Overheal becomes a shield equal to **50% / 75%** of the excess (once per round).

### Pair 5 — **Ancestral Vengeance** ↔ **Guiding Spirits**
**Ancestral Vengeance** — *Choice node (excludes Guiding Spirits) · Anchor: Ancestral Guard*
- **R1 / R2:** When you take a landed hit, your oldest active summon immediately retaliates against the attacker for **40% / 60%** of its normal action power (max **1 / 2** retaliations per round).

**Guiding Spirits** — *Choice node (excludes Ancestral Vengeance) · Anchor: Spirit Feast*
- **R1 / R2:** When an enemy dies, all active summons perform 1 extra action at **40% / 60%** power (once per round) and your next summon lasts **+1** round.

---

## Tier 2 — Normal Skills (10)

**First Howl** — *Anchor: Call Spirit Wolf*
- **R1 / R2:** At battle start, summon a Spirit Wolf for **2 / 3** rounds (does not advance rotation, Rite counter, or Rite of the Hunt). It queues **1 / 2** additional attacks for its first active Summon Phase.

**Smoldering Spark** — *Anchor: Spark Wisp*
- **R1 / R2:** Enemies hit by Spark Wisp deal **6% / 10%** less damage for 2 turns (refreshes; stacks once from Spark Wisp).

**Shatter Ward** — *Anchor: Stone Totem*
- **R1 / R2:** When your Stone Totem shield breaks, all enemies take **45% / 70%** attack (once per shield break).

**Soothing Aura** — *Anchor: Healing Totem*
- **R1 / R2:** After Healing Totem heals you, you take **6% / 10%** less damage until your next Summon Phase.

**Feral Chorus** — *Anchor: Feral Bond*
- **R1 / R2:** Every **3rd / 2nd** Summon Phase, minions (Spirit Wolves and Rite Wolves) repeat their normal attacks at **55% / 75%** power.

**Totem Conduit** — *Anchor: Totem Mastery*
- **R1 / R2:** Every **3rd / 2nd** totem action, the next totem in your rotation immediately performs 1 extra action at **50% / 70%** power (does not advance rotation or Rite).

**Blood Rite** — *Anchor: Rite of the Hunt*
- **R1 / R2:** Rite Spirit Wolves heal you for **15% / 25%** of damage they deal.

**Spirit Legacy** — *Anchor: Spirit Feast*
- **R1 / R2:** When a summon fades, your next summon is conjured with **+1 / +2** extra rounds of duration and **+8% / +14%** power (stacks once; consumed on summon).

**Worldheart** — *Anchor: Avatar of the Wild*
- **R1 / R2:** While Avatar of the Wild is active, you take **6% / 10%** less damage and other active summons act at **+10% / +15%** power.

**Deathwatch** — *Anchor: Feral Bond*
- **R1 / R2:** When an enemy dies, your oldest active summon gains +1 round duration (up to its base duration +2) and performs 1 extra action at **50% / 75%** power (once per round).

---

## Tier 3 — Capstones (10)

**Apex Predator** — *Tier 3 · Anchored: **requires Hunting Pack** (T2)*
- **R1 / R2:** Spirit Wolves and Rite Wolves gain +**5% / 8%** damage for the fight whenever they kill an enemy (max **4 / 6** stacks each). At max stacks, each wolf performs **1** extra attack each Summon Phase.
- **Requirement note:** Has no effect without Hunting Pack's wolf identity; Hunting Pack is required to select this skill. If Harmonic Circle is owned instead, this skill is locked.

**Grand Chorus** — *Tier 3 · Anchored: **requires Harmonic Circle** (T2)*
- **R1 / R2:** Totem echoes repeat at **55% / 75%** power instead of 30%/50%. Once per round, a totem echo that kills an enemy makes every other active totem perform 1 extra action at **50% / 75%** power.
- **Requirement note:** Direct upgrade to Harmonic Circle; Harmonic Circle is required. Locked if Hunting Pack was chosen.

**Eternal Wake** — *Tier 3 · Anchored: **requires Funeral Rites** (T2)*
- **R1 / R2:** Whenever a summon fades, gain a shield equal to **8% / 12%** max HP and add 1 extra immediate action to your next summon (max **3 / 4** stored). Stored actions resolve after Endless Hunger actions.
- **Requirement note:** Directly spends Funeral Rites' fade chain; Funeral Rites is required. Locked if Eternal Vigil was chosen.

**Unbroken Circle** — *Tier 3 · Anchored: **requires Eternal Vigil** (T2)*
- **R1 / R2:** While you have 3 active summons, you take **8% / 12%** less damage and when you are hit the oldest summon retaliates for **50% / 75%** attack. If a summon fades while you had 3 active, the oldest remaining summon acts and you heal **2% / 3%** max HP.
- **Requirement note:** Directly requires Eternal Vigil's full-board package. Locked if Funeral Rites was chosen.

**World Titan** — *Tier 3 · Anchored: **requires Primal Vessel** (T2)*
- **R1 / R2:** Primal Vessel's Avatar damage bonus rises to **+60% / +85%**, and Avatar of the Wild lasts **+1 / +2** rounds. The first time Avatar fades each battle, it is immediately resummoned for 3 rounds with its normal actions.
- **Requirement note:** Directly extends Primal Vessel; Primal Vessel is required. Locked if Sparkweave was chosen.

**Verdant Overgrowth** — *Tier 3 · Anchored: **requires Bloodroot Bloom** (T2)*
- **R1 / R2:** Healing Totem's heal extends the duration of all active summons by **1** round (max once per round) and Bloodroot Bloom's extra-action trigger can occur **twice** per round. Overheal shields increase to **75% / 100%** of the excess.
- **Requirement note:** Directly modifies Bloodroot Bloom's heal trigger; Bloodroot Bloom is required. Locked if Living Bulwark was chosen.

**Spirit Sovereign** — *Tier 3 · Generic T3 gate*
- **R1 / R2:** Your summons last +1 round (once per summon). At the start of each round, the active summon with the most remaining rounds performs 1 extra action at **60% / 85%** power.

**Call of the Ancients** — *Tier 3 · Generic T3 gate*
- **R1 / R2:** Once per battle, when lethal damage would kill you while at least one summon is active, your oldest summon fades instead, you heal **20% / 30%** max HP, gain a shield for **10% / 15%** max HP, and summon a Rite Spirit Wolf for 3 rounds.

**Primal Convergence** — *Tier 3 · Generic T3 gate*
- **R1 / R2:** Every **6th / 5th** Summon action becomes a Convergence: all active summons immediately perform their normal actions an extra **1 / 2** times at **65% / 90%** power. The next summon in rotation is then conjured with +1 round duration.

**Reaping Tide** — *Tier 3 · Generic T3 gate*
- **R1 / R2:** Enemies below **35% / 45%** HP take **+20% / +35%** damage from your summons. When a summon kills an enemy, you heal **3% / 5%** max HP and the oldest active summon gains +1 round duration (once per round).

---

## Tier 3 Gating Summary

| T3 skill | Gate | T2 requirement | Why |
|---|---|---|---|
| Apex Predator | Anchored | **Hunting Pack** | Directly upgrades wolf kill loop. |
| Grand Chorus | Anchored | **Harmonic Circle** | Replaces echo power and extends echo triggers. |
| Eternal Wake | Anchored | **Funeral Rites** | Consumes Funeral Rites' fade-generated actions/shields. |
| Unbroken Circle | Anchored | **Eternal Vigil** | Extends full-board defense/retaliation package. |
| World Titan | Anchored | **Primal Vessel** | Directly amplifies Avatar-only package. |
| Verdant Overgrowth | Anchored | **Bloodroot Bloom** | Directly modifies Bloom heal trigger/overheal shields. |
| Spirit Sovereign | Generic | Any maxed T2 + upgrades | Fits all summon-heavy branches. |
| Call of the Ancients | Generic | Any maxed T2 + upgrades | Universal safety net for summon builds. |
| Primal Convergence | Generic | Any maxed T2 + upgrades | Burst payoff usable by any rotation. |
| Reaping Tide | Generic | Any maxed T2 + upgrades | Universal execute/snowball support. |

---

## Filename & Counts
- Planned doc path: `Assets/Scripts/Design/third-wave-stages/summoner-tier-2-3.md`
- T2: **20** unique (10 choice-node in 5 pairs + 10 normal). T3: **10** (6 anchored, 4 generic).
- Choice pairs: Hunting Pack ↔ Harmonic Circle; Funeral Rites ↔ Eternal Vigil; Sparkweave ↔ Primal Vessel;
  Living Bulwark ↔ Bloodroot Bloom; Ancestral Vengeance ↔ Guiding Spirits.
- No listed combo contains both halves of a pair. Anchored T3 requirements are satisfied by their listed combos.
