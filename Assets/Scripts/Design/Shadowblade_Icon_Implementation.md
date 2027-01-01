# Shadowblade Icon Implementation

## Visual direction
The Shadowblade icon set follows `Class_Icon_Generation_Guidelines.md`: square transparent PNGs, crisp stepped pixel clusters, high-contrast silhouettes, restrained violet/indigo shadow energy, blood-red bleed/assassination accents, and toxic green poison accents. No icon contains text, numbers, borders, or UI framing.

## Skill icons
One icon is provided at `Assets/Resources/Skills/<skill_id>.png` for every Shadowblade Tier 1, Tier 2, and Tier 3 skill. This matches the existing `SkillTreeScreen` resource lookup and replaces the initials fallback automatically.

### Tier 1
- `afterimage`\n- `opportunity`\n- `backstab`\n- `vanish`\n- `shadow_step`\n- `poison_blade`\n- `instinct`\n- `smoke_bomb`\n- `evasion`\n- `death_mark`\n- `phantom_form`\n- `mirror_strike`\n- `venomous_edge`\n- `hemorrhage`\n- `precision`\n- `shadow_piercer`\n- `evasion_burst`\n- `ghost_step`\n- `silent_strike`\n- `toxic_mastery`\n- `corrosive_venom`\n- `target_weakness`\n- `smoke_mastery`\n- `perfect_dodge`\n- `chain_assassination`\n- `cascading_death`

### Tier 2
- `exsanguinate`\n- `withering_miasma`\n- `twin_fang`\n- `acrobatic_assault`\n- `blindspot`\n- `reapers_due`\n- `blood_oath`\n- `vanishing_act`\n- `momentum`\n- `graceful_lethality`\n- `umbral_echo`\n- `marked_for_death`\n- `toxic_bloom`\n- `sanguine_tonic`\n- `caltrops`\n- `lacerating_strikes`\n- `toxic_reflex`\n- `cruel_intent`\n- `miasmic_veil`\n- `fan_of_knives`

### Tier 3
- `crimson_tide`\n- `court_of_shadows`\n- `death_incarnate`\n- `nightfall`\n- `deaths_encore`\n- `plaguefather`\n- `shatterpoint`\n- `shadow_twin`\n- `assassins_contract`\n- `perfect_form`

## Buff and debuff icons
Icons are provided at `Assets/Resources/Effects/shadowblade_<effect_id>.png` for the Shadowblade's combat effects:

| Effect ID | Visual motif | Meaning |
|---|---|---|
| `poison` | Green poison vial | Poison stacks / damage over time |
| `bleed` | Red blood drop | Bleed stacks / damage over time |
| `blind` | Veiled eye | Blinded target |
| `momentum` | Red-violet surge | Dodge-built Momentum |
| `umbral_echoes` | Purple echo slash | Stored Umbral Echoes |
| `court_shadows` | Hooded shadow figures | Court of Shadows summons |
| `assassins_contract` | Sealed contract | Contract mark / target |
| `marked_for_death` | Crosshair skull | Marked enemy |
| `defense_shred` | Claw cuts | Reduced enemy defense |

`EffectsRegistry.EffectDef` now checks `Effects/shadowblade_<id>` first, then falls back to the existing `Effects/paladin_<id>` convention. This preserves existing Paladin effect art while allowing the shared poison, bleed, and blind effects to use the new dedicated artwork.

## Technical details
- 56 skill PNGs and 9 effect PNGs, each 128×128 RGBA.
- Unity `.meta` importer files are included for every generated PNG; textures are imported as sprites with point filtering.
- Skill icons use the IDs already present in the Shadowblade skill definitions and Tier 2/3 design.
- No skill mechanics, balance values, skill IDs, or combat behavior were changed.
