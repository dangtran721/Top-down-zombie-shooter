# 01 – Shared VFX Library

Cần: `00`. Đích Unity (đề xuất): `Assets/06Art/VFX/Shared/`. 24 loại là candidate, không phải 24 ảnh cần gen.
Ảnh đã cắt: `~/Personal/INK-PANIC-Art/_cut/` (Module01, 02, 10, ...).

## Ánh xạ ID (giữ ID đã có)
| FX | Asset | Source | ID / file đã có | Phân loại |
| --- | --- | --- | --- | --- |
| FX-W01 | Water Droplet | 128² | `water_droplet` (Module10) | Reuse |
| FX-W02 | Water Splash | 512² | A12 `water_splash` (Module02) | Reuse (pilot) |
| FX-W03 | Water Ripple | 512² | `w03_ripple` (Module10, 256²) | Reuse; kiểm scale |
| FX-W04 | Water Trail | 256×128 | `water_trail` (Module10, 256×64) | Reuse |
| FX-W05 | Water Jet | 256×512 | HV01 (`docs/Hero-Art-Spec/06`) | Pending (Hero) |
| FX-W06 | Water Bubble | 512² | HV03 | Pending (Hero) |
| FX-I01 | Ink Droplet | 128² | – | New |
| FX-I02 | Ink Splatter | 512² | A12 `ink_splash` (Module02) | Reuse (pilot) |
| FX-I03 | Ink Puddle (Death Puddle) | 512² | phần của G05 | New (module 07) |
| FX-I04 | Ink Ripple | 512² | Map spec 02 (Ink River ripple) | Pending (Map) |
| FX-I05 | Ink Melt Mask | 512² | G05 | New, mask grayscale (module 07) |
| FX-E01 | Eraser Crumb | 64² | `eraser_crumbs` (Module10, 128²) | Reuse (pilot) |
| FX-E02 | Eraser Dust | 256² | `w02_rub_impact` (Module10) | Reuse / Modify |
| FX-E03 | Eraser Rub Stroke | 512×256 | `w05_hit_rub` (Module10) | Reuse |
| FX-E04 | Erase Mask | 512² | – | New, mask grayscale (module 07, M3) |
| FX-S01 | Star Sparkle | 128² | PK04 (`docs/Pickup-Art-Spec/04`) | Dùng chung PK04 |
| FX-S02 | Starburst | 512² | A12 `starburst` (`_cut/Module09`, nguồn ~350 px, README CV6) | Reuse (pilot) |
| FX-S03 | Energy Streak | 256×128 | – | New (module 06) |
| FX-H01 | Healing Plus | 64² | PK07 | Dùng chung PK07 |
| FX-H02 | Healing Burst | 256² | PK08 | Dùng chung PK08 |
| FX-M01 | Speed Line | 256×128 | HV04 (Dash) | Dùng chung |
| FX-M02 | Impact Stroke | 256² | – | New (module 07) |
| FX-G01 | Ground Shadow | 128×64 | G13 / PK03 / `w06_shadow` | Reuse |
| FX-G02 | Radial Gradient Mask | 256² | – | Mask kỹ thuật; tạo bằng code cần duyệt (README CV2) |

## Style Pilot (batch đầu)
Bốn nhận diện: Water Splash, Ink Splatter, Eraser Crumb, Starburst; cả bốn đã có (Reuse), ảnh ghép thử `~/Personal/INK-PANIC-Art/VFX/style_pilot_preview.png`. Prompt dưới đây chỉ dùng nếu user muốn starburst nét hơn. Sau đó ghép bốn cái cạnh nhau ở gameplay scale (hậu xử lý ảnh) để user duyệt; duyệt xong mới sang module 02–04.

Đính kèm: `water_splash.png`, `ink_splash.png`, `eraser_crumbs.png` (đã cắt), `star_master.png`.
```
[INK PANIC! — Combat VFX — Style Pilot — FX-S02 Starburst]
Output exactly ONE image. Above it write "FX-S02 vfx_starburst.png 512x512". No text inside the image.
Real transparent background (PNG RGBA, alpha = 0 outside the burst) — not white, not paper, not a painted checkerboard. If you cannot output real transparency, say so.
Final file: vfx_starburst.png 512x512, target Assets/06Art/VFX/Shared/, pivot center, no 9-slice.

STYLE: "Playful Scribble Splash" — a child's wax-crayon drawing on paper. Must sit naturally next to the attached water_splash, ink_splash and eraser_crumbs: same outline weight, same crayon hatching, same flat lighting. Star yellow must match the attached star_master.
LOOK: one hand-drawn starburst seen from above: an irregular 8–10-point spiky burst, points of uneven length, star-yellow (#F5D45C) wax fill with a few warm #D6A63C strokes, a small cream (#FFF4DC) uneven center patch, bold wobbly outline #302630 (2–3 overlapping strokes); 4–6 short scribbled yellow dash marks and 2–3 tiny yellow star dots flying outward around it. Joyful, celebratory, flat.
COMPOSITION: centered; burst + dashes fill ~85% of the canvas with even padding; nothing touches the edge; symmetrical enough to rotate in-engine.
NEVER: text, numbers, a face, fire, explosion smoke, orange-red fireball, glow, bloom, gradient, glossy, 3D, realistic, clean vector, neon, a paper sticker border (this is an effect, not a sticker).
ACCEPTANCE: 512x512; real alpha; reads as a yellow star celebration, not an explosion; same style as the three attached effects.
```
