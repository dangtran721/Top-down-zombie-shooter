# 00 – Character Lock

Đọc một lần mỗi session. Mọi module dùng mục này; không redesign.

## Reference chính thức
`~/Personal/JustSurvive_Art/02_Characters/Hero/Chibi Worker Animation Sprite Sheet.png` (1536×1024, RGBA; README HA3).
User chốt dùng đúng nhân vật này (2026-12-08). Ảnh là reference ngoại hình, tỉ lệ, silhouette, nét và chất liệu màu; **không** phải cấu trúc animation production. Không dùng các frame mắt chữ X, nằm chết.

## Giữ nguyên
- Đầu chibi lớn, thân nhỏ, tay chân ngắn. Đầu + mũ chiếm khoảng 55–60% chiều cao toàn thân (đo trên frame idle của reference).
- Mũ vàng tròn có vành nhô ra phía trước, đúng hình và tỉ lệ reference.
- Mặt tối giản: hai mắt đen hình oval đứng, **không có miệng** thường trực, không mũi, không má.
- Áo thun cam ngắn tay, quần nâu, giày nâu đậm. Bàn tay tròn màu da, không vẽ ngón rõ.
- Outline nâu đậm, dày, nguệch ngoạc; tô sáp màu không đều; vân giấy nhẹ trong vùng màu; gần như không đổ bóng.
- Silhouette tổng thể và hướng nhìn mặc định 3/4 sang phải như reference.

## Không thêm
Kính bơi, tóc, miệng thường trực, áo giáp, áo mưa, quần yếm, phụ kiện không có trong reference. Jetpack (Module 02) và Water Gun (Module 03) là trang bị rời, không vẽ dính vào thân.

## Palette Hero (lấy mẫu từ reference)
| Token | Hex | Dùng |
| --- | --- | --- |
| hero-outline | `#2F1F0F` | Outline, mắt |
| hero-skin | `#F8D6B5` | Mặt, tay |
| hero-hat | `#FCD054` | Mũ; vệt đậm `#F5B440` |
| hero-shirt | `#FA9C43` | Áo |
| hero-pants | `#594232` | Quần |
| hero-shoe | `#3F291D` | Giày |

Trang bị và VFX dùng palette chung (`docs/UI-Design.md` §2.1): water `#70C8CA`, water-deep `#619FD3`, ink `#49334F`, star `#F5D45C`.

## Style lock cho prompt (dán nguyên văn)
```
CHARACTER LOCK: the attached "Chibi Worker" hero is the ONLY design authority — same character, do not redesign. Big round chibi head, small body, short limbs. Yellow round hat with a brim sticking out to the front, exactly as in the reference. Minimal face: two black vertical-oval eyes, NO mouth, no nose, no blush. Orange short-sleeve T-shirt, brown pants, dark-brown shoes, round skin-colored hands without drawn fingers. Head+hat is about 55–60% of total height.
STYLE LOCK: Childlike Scribble Cartoon, drawn by a child with wax crayons on paper. Bold, irregular, wobbly dark-brown outline (#2F1F0F) of 2–3 overlapping strokes, same thickness as the reference; visible uneven wax-crayon coloring that does not fully reach the outline; subtle paper grain inside colored areas; minimal shading; strong readable silhouette; playful.
PALETTE: outline #2F1F0F, skin #F8D6B5, hat #FCD054 (darker strokes #F5B440), shirt #FA9C43, pants #594232, shoes #3F291D.
NEVER: swim goggles, hair, a permanent mouth, armor, raincoat, overalls, any accessory not in the reference; clean vector with noise, glossy, realistic, 3D, pixel art, anime; text, labels, watermark.
```
