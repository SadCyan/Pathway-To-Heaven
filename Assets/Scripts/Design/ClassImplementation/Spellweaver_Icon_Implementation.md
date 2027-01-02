# Spellweaver Icon Implementation

- Added individual 128×128 pixel-art PNG skill icons under `Assets/Resources/Skills/`, keyed by the exact skill IDs used by `SkillTreeScreen` (`Resources.Load<Sprite>("Skills/" + skill.id)`).
- Added Spellweaver-specific effect icons under `Assets/Resources/Effects/spellweaver_*.png`.
- Updated `EffectDef` icon resolution to prefer Spellweaver art, then fall back to existing Shadowblade/Paladin art.
- Palette: arcane violet, electric cyan/blue, frost blue-white, and fire orange-gold.
- All generated images use transparent backgrounds and 128×128 RGBA PNG output.
