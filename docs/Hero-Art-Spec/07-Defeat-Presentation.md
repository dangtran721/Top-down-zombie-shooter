# 07 – Defeat Presentation (Game Over Hero)

Cần: `00-Character-Lock.md`, Module 01, 06. Trạng thái: chờ Module 05.
Dùng ở `docs/UI-Design.md` UI-07 (HeroStage 640×480). Gameplay dừng ngay khi HP về 0, không chờ animation thua (GDD `FLW-3`, R9).

## Hình ảnh
- Giữ đúng nhân vật gốc; tái sử dụng rig Hero và Equipment, không tạo nhân vật Game Over riêng.
- Ngồi bệt trên giấy, mắt xoáy (H06), mũ hơi lệch nếu hợp, mực lấm lem trên đầu, áo, tay (HV06), sao nhỏ xoay quanh đầu (HV07), jetpack rỉ nước (HV08).
- Cảm giác bị choáng và thua, không phải chết. Không dùng pose nằm, mắt chữ X của reference (README HA6).

## Chuẩn bị riêng
Spiral eye attachment (H06), ink stain overlay (HV06), dizzy stars (HV07), water drip (HV08), defeat pose / animation (rig).
Pose ngồi bệt có thể cần thêm sprite thân dưới tư thế ngồi nếu rig không gập đủ; quyết sau rig pilot (Module 08).
