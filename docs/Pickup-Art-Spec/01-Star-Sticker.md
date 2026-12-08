# 01 – PK01 Star Sticker

Cần: `00-Shared-Art.md`. Gameplay: `ITM-1`, `ITM-3`, `STP-1` (không đổi).

## Visual identity (đã chốt)
Ngôi sao vàng năm cánh hơi bất quy tắc, cánh tròn nhẹ; outline vẽ tay; tô sáp vàng với vài nét cam vàng; viền giấy cắt màu kem bao quanh, hơi lệch, không đều. Không mặt, mắt, miệng, chữ, số.
Cùng nhận diện với icon Star Power trên HUD (`star_master`): cùng hình sao, cùng màu. Khác ở viền giấy; HUD vẫn dùng layer fill / outline / empty hiện hành, không đổi layout, không bake tiến độ vào Pickup.

## Palette
Star yellow `#F5D45C` · warm shading `#D6A63C` · paper border `#FFF4DC` · outline `#302630`. Đối chiếu với `star_master` trước khi gen.

## Asset
`pickup_star.png` 128×128 → `Assets/06Art/World/Pickup/`; pivot giữa; không 9-slice.

## Prompt (đính kèm: `star_master.png`, `sticker_icon_T01` (kiểu viền giấy), Art Atlas phần item nếu có)
```
[INK PANIC! — Pickup PK01 — Star Sticker]
Output exactly ONE image. Above it write "PK01 pickup_star.png 128x128". No text inside the image.
Real transparent background (PNG RGBA, alpha = 0 outside the sticker) — not white, not paper, not a painted checkerboard. If you cannot output real transparency, say so.
Generate at 1024x1024 if your tool cannot make 128x128; keep the same composition (I downscale it).

ASSET: PK01 Star Sticker — a world pickup in a top-down game, seen from above, upright.
REFERENCES: attached star_master = the exact star shape and yellow of the HUD Star Power icon; attached sticker_icon_T01 = how the cream die-cut paper border looks. Match their line weight and crayon texture.
LOOK: one chunky five-point star, slightly irregular, the five points softly rounded (not sharp); yellow wax-crayon fill (#F5D45C) with a few warm orange-yellow strokes (#D6A63C) along one side; bold, wobbly, hand-drawn outline #302630 (2–3 overlapping strokes); surrounded by an uneven cream (#FFF4DC) cut-paper border about 7% of the star width, slightly off-center, its own thin outline. Visible crayon strokes, uneven coverage, subtle paper grain, minimal shading, warm and playful.
COMPOSITION: centered; the whole sticker (border included) fills 80–85% of the canvas; equal padding so no part of the border is cut; pivot = center.
NEVER: face, eyes, mouth, text, numbers, shadow, glow, sparkle, motion lines, gradient, glossy highlight, 3D, realistic, clean vector, pixel art, anime, extra objects.
ACCEPTANCE: square image; real alpha; one sticker only; star readable as the same star as star_master; cream border fully inside the canvas; no shadow or effects.
```
