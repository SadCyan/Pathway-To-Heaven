# Third Wave — Stage 4: New Classes & Visual Identity

Approved 2026-12-29; plan only. Adds two new classes and class-specific visual identity.

---

### 4.1 Duelist class

**Core concept:** High agility, fast multi-hit combos, defensive parrying, piercing damage.

**Stats:**
- Primary: Agility (high base).
- Secondary: Dexterity or Speed.
- HP: slightly below average.

**Class features:**
- **Off-hand restricted:** Cannot equip shields or two-handed weapons; limited to light off-hand items (daggers, parrying daggers).
- **Multi-hit combos:** Skills chain multiple attacks; e.g., a basic attack may strike 2–3 times for moderate damage per hit.
- **Parrying:** Dedicated parry skill or passive; timing-based or chance-based reduction/deflection of enemy attacks.
- **Piercing damage type:** Some attacks deal piercing damage; bypasses certain armor types.

**Suggested skill set:**
- Basic: multi-hit sword strike.
- Combo: follow-up strike with bonus crit or armor ignore.
- Defensive: parry or dodge with counter-attack.
- Ultimate: multi-target flurry or burst combo.

**Balance notes:** Lower HP and off-hand restriction balanced by high attack speed, crit chance, and parry utility.

**Files:** `Classes.cs`, skill data, icon assets.

---

### 4.2 Sword Charmer (Intellect class)

**Core concept:** Ranged/summoned-blade mage; conjures weapons that orbit or attack independently.

**Stats:**
- Primary: Intellect (high base).
- Secondary: Agility or Focus.
- HP: below average.

**Class features:**
- **Conjured blades:** Summon floating swords that attack enemies automatically or are directed via skills.
- **Greataxe ability:** Can conjure a large greataxe for powerful single-target strikes (cooldown or mana-cost gated).
- **Ranged focus:** Most attacks are ranged; avoids melee punishment.

**Suggested skill set:**
- Basic: conjure blade that orbits and strikes nearby enemies.
- Offensive: command blades to focus a single target or launch a burst.
- Greataxe skill: summon greataxe for heavy damage, short duration or long cooldown.
- Defensive: blade shield or blink/dodge.

**Balance notes:** Fragile but high sustained DPS from conjured weapons; greataxe provides burst.

**Files:** `Classes.cs`, skill data, summon logic, icon assets.

---

### 4.3 Class visual identity

**Goal:** Each class has distinct pixel-art accessories on the player character.

**Design:**
- Accessories are small (16×16 to 32×32 px) overlays drawn on the base character sprite.
- Examples:
  - Duelist: light gloves, bandana, slender sword hilt visible.
  - Sword Charmer: mage hood/cowl, floating dagger or staff.
  - Existing classes: add distinct hats, cloaks, or armor pieces.
- Accessories are purely visual; no stat effects.
- Rendered on top of base sprite in battle and UI portraits.

**Implementation:** Layered sprite rendering; accessory sprite keyed by class ID.

**Files:** Character rendering code, accessory sprite assets.

---

### Order

1. 4.3 Visual identity (art + rendering; no gameplay impact).
2. 4.1 Duelist (moderate; mostly skill definitions).
3. 4.2 Sword Charmer (more complex; requires summon/blade logic).

### Notes

- No saved-data changes for visual identity.
- New classes require class selection UI update and balance testing across all lap ranges.
