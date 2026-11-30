# GrugSchool visual notes

The visual system is defined in `ILLUSTRATION.md`; the definitive character reference is `source/grug-model-sheet.svg` (front, side, three-quarter views and ten expressions). Keep both in sync with the assets that ship.

## Character
Grug is a practical cave teacher: broad, sturdy silhouette; warm stone-brown skin; dark swept hair; moss tunic; expressive eyebrows. He points at evidence, thinks before speaking, and looks skeptical when a claim has not earned trust. Keep proportions and facial construction consistent across poses.

## Palette
- Charcoal `#1a120c`, deepest background and ink
- Rock `#2a1d14`, panels and cave walls
- Amber `#f2a33a`, torchlight, active paths, important discoveries
- Bone `#f0e6d2`, text and paper
- Moss `#9cc27f`, learning, sound reasoning, safe paths
- Fire `#ee7048`, warnings, broken assumptions, skepticism

## Line and surface
The shipped art is authored as SVG in `assets/art/source/` and rasterised to flat PNGs with heavy dark outlines and warm torchlight. The four job poses are trimmed to their alpha bounds so each one reads as a different action at the displayed 80 px size; `grug-pong.png` is the 512 px paddle pose. `chapter-vignettes.png` is three 800x880 panels: a pong cabinet behind a cave door, a floorplan whose straight corridors meet door centres at right angles, and a grug pointing from code to a claim at a stone bench. Every mark is a recognisable object doing something; no abstract dots, arcs or decorative sweeps. Avoid glossy gradients, bevels, 3D lighting and sterile geometry. The rock texture stays in the frame margins; body text sits on the cave-coloured main surface.

## Typography
The site ships Public Sans for interface and body copy and Source Serif 4 for headings. Use monospace only for paths, symbols, code and evidence labels. Do not set paragraphs in all caps or faux-handwriting.

## Grug voice rules
- Grug gets short labels, marginal notes, reactions and occasional punchlines.
- Technical explanations remain grammatically clear and precise.
- One joke per section is plenty. Never translate every sentence into caveman speech.
- Grug points to evidence; he does not replace evidence.
- "GRUG NOT CONVINCED" is reserved for a claim that lacks proof, not used as a decorative catchphrase.
- Let diagrams and source references do the teaching. Grug is the guide, not the whole show.

## Layout
The desktop hero is a 1600x720 SVG with an empty dark left half for the page's h1 and lede and a cave schoolroom on the right. Phones use `hero-schoolhouse-mobile.svg`, an 800x640 phone scene where the cave, one grug pointing at the cabinet and another carrying a ball fill the frame with a safe margin. Every mark is an object doing something: no wavy contour lines, no sparkle dots, no decorative framing sweeps. Narrow screens stack the copy above the drawing. Keep diagrams and code excerpts crisp and high contrast. The grug poses are decoration at the edge of a lesson; the code and proof below carry the claim.
