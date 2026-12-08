# 00 – Shared Art (Pickup)

Đọc một lần mỗi session.

## Style
Childlike Scribble Cartoon: Pickup như hình vẽ hoặc miếng giấy nhỏ trẻ con tự cắt trong vở. Outline `#302630` đậm, không đều, nguệch ngoạc (2–3 nét chồng); tô sáp thấy rõ nét, không kín; màu ấm; gần như không đổ bóng; silhouette rõ, vui, dễ nhận ra. Không glossy, realistic, clean vector, pixel art, anime, 3D. Không sáng hơn telegraph combat (GDD ART-05).

## Kỹ thuật chung
- PNG RGBA, alpha thật; một asset một file; không bake shadow, glow, sparkle, particle, animation vào sprite gốc.
- Source 128×128, silhouette chiếm 80–85% canvas, căn giữa, pivot giữa (0.5, 0.5).
- Đích Unity (đề xuất): sprite `Assets/06Art/World/Pickup/`, VFX `Assets/06Art/VFX/Pickup/`. Atlas chung, material chung.
- Không Spine cho Pickup; chuyển động là tween (module 03).

## Scale & readability (bước 3)
Kích thước hiển thị đề xuất (candidate): Star 20–25% chiều cao Hero, Bandage 30–35%. Chiều cao Hero chốt sau Hero pilot (`docs/Hero-Art-Spec/01`).
Kiểm trên: ground Jungle, ground Desert (cát vàng), gần Ink Stain, giữa nhiều quái, nhiều sao sát nhau. Ground chưa có asset (`docs/Map-Art-Spec/04`, `05`) → review bằng ảnh ghép trên `paper_bg` trước, kiểm lại khi có ground.

## Asset có sẵn (audit)
| Cần | Có sẵn | Phân loại |
| --- | --- | --- |
| Hình sao | `star_master` (UI Module 01, `INK-PANIC-Art/_cut/Module01/`) | Reference hình; PK01 là sprite riêng có viền giấy |
| Starburst | `starburst` (UI A12) | Reuse candidate cho PK05 |
| Splash nước | `water_splash` (UI Module 02) | Không dùng cho Bandage (khác nghĩa) |
| Bóng | `w06_shadow` (Module 10, bóng bóng nước) | Reuse candidate cho PK03; kiểm tỉ lệ |
| Sprite trong game | `LittleStar`, `Heal` đang dùng sprite cũ | Obsolete khi PK01, PK02 vào scene (không tự xóa) |
