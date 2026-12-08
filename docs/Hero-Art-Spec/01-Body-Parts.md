# 01 – Body Parts (Pilot)

Cần: `00-Character-Lock.md`. ID cha A14; ID con Proposed.
Đích Unity (đề xuất): `Assets/06Art/Characters/Hero/Body/`. Kích thước nguồn không phải kích thước hiển thị.

## Catalog
| ID | Asset | Source | Pivot (khớp) | Pilot |
| --- | --- | --- | --- | --- |
| H00 | Assembled reference (không phải sprite runtime) | 1024×1024 | dưới chân | Có |
| H01 | Head Base (không mũ, không mắt) | 512×512 | gáy, nối cổ | Có |
| H02 | Yellow Hat | 512×256 | giữa vành sau, nơi chạm đầu | Có |
| H03 | Normal Eyes | 128×128 | giữa hai mắt | Có |
| H04 | Closed Eyes | 128×128 | như H03 | Có |
| H05 | Hurt Eyes (`> <`) | 128×128 | như H03 | Có |
| H06 | Spiral Eyes | 128×128 | như H03 | Có |
| H07 | Orange Torso | 256×256 | hông (giữa đáy áo) | Có |
| H08 / H09 | Arm L / R (pilot: cả tay áo + cánh tay một mảnh) | 128×256 | vai | Có, gộp |
| H10 / H11 | Forearm L / R | 128×128 | khuỷu | Pending: chỉ tách nếu pilot rig cần gập khuỷu |
| H12 | Normal Hand | 128×128 | cổ tay | Có |
| H13 | Grip Hand (nắm quanh tay cầm súng) | 128×128 | cổ tay; điểm grip của Module 03 | Có |
| H14 / H15 | Leg L / R (pilot: cả ống quần một mảnh) | 128×256 | hông | Có, gộp |
| H16 / H17 | Lower Leg L / R | 128×128 | gối | Pending: như H10 |
| H18 / H19 | Shoe L / R | 128×128 | cổ chân | Có |

Tay chân ngắn nên pilot gộp upper + lower; chỉ tách khi rig pilot (Module 08) cho thấy cần gập. Không bake Water Gun, Jetpack, bóng, VFX vào thân.

## Luật production
- Mỗi bộ phận là sprite riêng, PNG RGBA, alpha thật; không text, không cắt mất outline.
- Mọi bộ phận lấy từ **một** assembled reference (H00) và **một** ảnh exploded cùng tỉ lệ, để tỉ lệ giữa các phần khớp nhau.
- Khớp có overlap: đầu khớp vẽ dài thêm, bo tròn, có màu nền, để khi xoay vẫn không hở (vai, hông, cổ: ~15–20% chiều dài phần đó nằm dưới phần kia).
- Đầu khớp bị che không vẽ outline cắt ngang, tránh viền đen kép khi ghép.
- Không thêm chi tiết giải phẫu (ngón tay, cơ, đầu gối).
- **Khi cắt:** mọi bộ phận dùng **cùng một hệ số scale**, rồi pad vào canvas nguồn; không fit-resize từng phần riêng. Ghi hệ số scale vào `09-Production-Manifest.md`.

## Pilot batch (3 ảnh)
Hướng: 3/4 phải như reference (hướng khác ở Module 04). Kiểm: ghép lại giống H00 và reference; overlap đủ; nét không dày mỏng lệch nhau.

Đính kèm: reference Chibi Worker (bắt buộc). Không đính kèm concept "Dizzy Water Kid" (Obsolete).

```
[INK PANIC! — Hero Module 01 — Body Parts Pilot — SINGLE]
OUTPUT PROTOCOL (strict):
- Output EXACTLY ONE image per reply, in order, starting with #1. Never put several numbered assets in one reply.
- Above the image write: "#<n> <filename> <width>x<height>"; name the file exactly <filename>.
- No text, label, number or watermark inside the image.
- REAL transparent alpha (PNG RGBA, alpha = 0 outside the drawing) — not white, not paper, not a painted checkerboard. If your tool cannot output real transparency, say so instead of faking it.
- After the image, wait for "next". "redo" = regenerate the same number.

CHARACTER LOCK: the attached "Chibi Worker" hero is the ONLY design authority — same character, do not redesign. Big round chibi head, small body, short limbs. Yellow round hat with a brim sticking out to the front, exactly as in the reference. Minimal face: two black vertical-oval eyes, NO mouth, no nose, no blush. Orange short-sleeve T-shirt, brown pants, dark-brown shoes, round skin-colored hands without drawn fingers. Head+hat is about 55–60% of total height.
STYLE LOCK: Childlike Scribble Cartoon, drawn by a child with wax crayons on paper. Bold, irregular, wobbly dark-brown outline (#2F1F0F) of 2–3 overlapping strokes, same thickness as the reference; visible uneven wax-crayon coloring that does not fully reach the outline; subtle paper grain inside colored areas; minimal shading; strong readable silhouette; playful.
PALETTE: outline #2F1F0F, skin #F8D6B5, hat #FCD054 (darker strokes #F5B440), shirt #FA9C43, pants #594232, shoes #3F291D.
NEVER: swim goggles, hair, a permanent mouth, armor, raincoat, overalls, any accessory not in the reference; water gun, jetpack, backpack, shadow, dust, motion lines, VFX; clean vector with noise, glossy, realistic, 3D, pixel art, anime; text, labels, watermark.

#1 hero_H00_assembled.png 1024x1024 — target Assets/06Art/Characters/Hero/Body/ (reference only, not a runtime sprite)
The hero standing in a neutral rig pose, 3/4 view facing RIGHT exactly like the reference idle frame. Arms hang slightly away from the body (small gap between arm and torso), feet slightly apart, both shoes flat on the ground. Eyes open (normal). Full body, nothing cropped, centered horizontally, figure ~80% of canvas height, the bottom of the shoes ~6% above the bottom edge (pivot = ground point between the feet).

#2 hero_body_exploded.png 2048x2048 — target Assets/06Art/Characters/Hero/Body/ (cut into parts by me)
Edit of #1: the SAME character at EXACTLY the same scale as #1 (do not enlarge or shrink any part), taken apart into separate pieces laid out with clear transparent gaps (at least 60 px) between them, nothing overlapping, nothing touching the canvas edge, upright, same 3/4-right view. Pieces, left-to-right, top-to-bottom:
 1. Head base — the head only: NO hat, NO eyes (blank skin face); the top of the skull is fully drawn as a smooth round skin shape (it is hidden under the hat later); a short skin neck stub at the bottom for overlap.
 2. Hat — the yellow hat only, with its brim; the inner/underside edge drawn so it can sit on the head.
 3. Torso — orange T-shirt body without arms; a skin neck area at the top and the shirt hem at the bottom extend ~15% further than visible in #1 (they go under head and legs).
 4. Far arm (left) and 5. near arm (right) — each one piece: short orange sleeve + skin arm, NO hand; the shoulder end is rounded and extended ~20% (hidden under the torso), no outline across the shoulder joint.
 6. Normal hand and 7. grip hand — round skin fists; the grip hand curls as if closed around a horizontal handle, with a hollow where the handle passes; a short wrist stub for overlap.
 8. Far leg (left) and 9. near leg (right) — each one piece of brown pants, NO shoe; the hip end rounded and extended ~20% (hidden under the shirt hem).
 10. Far shoe (left) and 11. near shoe (right) — dark-brown shoes with an ankle stub for overlap.
Joint ends that will be hidden are colored but have NO outline across the cut. Every visible edge keeps the reference outline.

#3 hero_eyes_set.png 1024x1024 — target Assets/06Art/Characters/Hero/Body/ (cut into 4 files by me)
2x2 grid of equal 512x512 cells, no grid lines, each pair of eyes centered in its cell, all four at the SAME scale and spacing as the eyes in #1 (scale them up together only if needed so they fill ~50% of the cell width):
 cell 1 normal eyes (two black vertical ovals), cell 2 closed eyes (two short curved lines, happy-closed), cell 3 hurt eyes ("> <" squeezed shut), cell 4 spiral eyes (two dizzy spirals). Eyes only — no face, no skin behind them.

Acceptance: exact sizes; real alpha; same character as the reference (hat shape, eyes, colors, proportions); #2 pieces are the same scale as #1 and reassemble into #1; hidden joint ends extended and without cut outlines; #3 four eye pairs at identical scale and spacing; no gun, jetpack, goggles, hair or mouth.
```

## Sau khi gen
Mình cắt #2 thành H01, H02, H07, H08, H09, H12, H13, H14, H15, H18, H19 và #3 thành H03–H06, cùng một hệ số scale, pad vào canvas nguồn ở bảng trên; ghép thử lại thành ảnh so với H00. User duyệt rồi mới sang Module 02, 03.
