# Class Icon Generation Guidelines

## Purpose
Create a consistent set of class icons for the game's class selection, menus, and other UI. Each icon should communicate the class fantasy immediately and remain recognizable at small sizes.

## Visual Style
- Use **sharp, readable pixel art** matching the game's enemy sprites.
- Favor deliberate pixel clusters, stepped edges, and clear silhouettes over smooth gradients, painterly rendering, or vector-like shapes.
- Use a limited, cohesive palette per class, with strong contrast between the subject and background.
- Add restrained highlights or magical glow only where it improves readability; avoid soft effects that blur the pixel-art edges.

## Composition
- Show one centered, iconic subject: a class-defining creature, weapon, piece of equipment, emblem, or magical symbol.
- Keep the silhouette bold and uncluttered, with important details concentrated near the center.
- Use a consistent camera angle, scale, framing, and visual density across the full class set.
- Do not include letters, words, numbers, borders, UI frames, or extra decorative objects.
- Design the icon to read clearly at its intended UI size, not just when enlarged.

## Class Identity
- Give every class a distinct primary shape and color identity.
- Base the subject on the class's gameplay fantasy rather than relying only on a generic weapon or color.
- Avoid reusing the same central motif across classes unless the shared motif is intentionally part of the game's lore.
- Keep future class icons visually compatible with the existing set without making them look interchangeable.

## Technical Requirements
- Export as a square PNG with a transparent background.
- Use the project's established icon dimensions and import settings; if none are specified, generate at a high enough pixel resolution to downscale cleanly to the target UI size.
- Keep the artwork inside a consistent safe margin so no important pixels are clipped by UI masks or rounded presentation.
- Provide one clean final icon per class, with no baked-in background or presentation mockup.

## Quality Checklist
- [ ] Reads clearly at small size.
- [ ] Has a distinctive silhouette and class-specific motif.
- [ ] Uses crisp pixel edges and intentional pixel clusters.
- [ ] Matches the game's existing sprite language.
- [ ] Has a transparent background and no embedded text or frame.
- [ ] Fits the same framing and visual scale as the other class icons.
