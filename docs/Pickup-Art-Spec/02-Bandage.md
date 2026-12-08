# 02 – PK02 Bandage

Cần: `00-Shared-Art.md`. Gameplay: `ITM-1`, `ITM-2` (không bị nam châm hút), `PLY-3`, D01 (không đổi).

## Visual identity (đã chốt)
Băng cá nhân nhỏ, chữ nhật bo tròn, đặt chéo 30–35°; hai đầu beige / nâu nhạt có vài lỗ nhỏ; miếng đệm giữa màu kem; dấu cộng đỏ ở giữa; outline nâu đậm nguệch ngoạc; sáp không đều. Không máu, vết thương, chi tiết y tế thật, bao bì, chữ, nhãn hiệu.
Phải dễ nhận hơn Star (hình dài, màu ít bão hòa); không hòa vào giấy hoặc cát; không giống Eraser W02 (cục tẩy hồng / xanh) hay Erasing Hand W05.

## Palette
Base `#D6AE80` · pad `#FFF4DC` · healing cross `#E56D65` · detail `#9F7A57` · outline `#302630`.

## Asset
`pickup_bandage.png` 128×128 → `Assets/06Art/World/Pickup/`; pivot giữa; không 9-slice.

## Prompt (đính kèm: icon W02 (để tránh giống), `pickup_star.png` nếu đã duyệt (cùng nét), Art Atlas)
```
[INK PANIC! — Pickup PK02 — Bandage]
Output exactly ONE image. Above it write "PK02 pickup_bandage.png 128x128". No text inside the image.
Real transparent background (PNG RGBA, alpha = 0 outside the bandage) — not white, not paper, not a painted checkerboard. If you cannot output real transparency, say so.
Generate at 1024x1024 if your tool cannot make 128x128; keep the same composition (I downscale it).

ASSET: PK02 Bandage — a healing world pickup in a top-down game, seen from above.
REFERENCES: attached pickup_star (if provided) = same line weight and crayon texture; attached weapon icon W02 (pink/blue eraser) = something this must NOT look like.
LOOK: one small adhesive bandage, a rounded rectangle about 2.6:1 long, rotated 30–35 degrees (lower-left to upper-right); two end wings in light beige-brown wax (#D6AE80) with 3–4 tiny dot holes each (#9F7A57); a cream (#FFF4DC) center pad; a clear red plus sign (#E56D65) in the middle of the pad; bold, wobbly, hand-drawn outline #302630 (2–3 overlapping strokes). Visible uneven crayon strokes, subtle paper grain, minimal shading, warm and playful, very simple silhouette.
COMPOSITION: centered; the bandage's long diagonal fills 80–85% of the canvas; equal padding so nothing is cut; pivot = center.
NEVER: blood, wound, realistic medical detail, packaging, wrapper, text, letters, brand label, face, shadow, glow, sparkles, healing particles, gradient, glossy, 3D, realistic, clean vector, pixel art, anime; must not resemble an eraser (no pink/blue body, no paper sleeve).
ACCEPTANCE: square image; real alpha; one bandage only, tilted 30–35°; red plus clearly readable; reads as a bandage, not an eraser; no shadow or effects.
```
