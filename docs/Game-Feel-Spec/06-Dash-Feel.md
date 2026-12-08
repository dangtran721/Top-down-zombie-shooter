# 06 – Dash Feel (Pilot)

Cần: `00`; jetpack ở `docs/Hero-Art-Spec/02`; VFX HV01, HV03, HV04 ở `docs/Hero-Art-Spec/06` và `docs/Combat-VFX-Spec/05`; GDD `PLY-2`, D07. GF06.

| Pha | Presentation (Proposed) |
| --- | --- |
| Start | Phản hồi ngay khi bấm; kéo dãn hình ngắn theo hướng dash; tia nước hiện ở nozzle; anticipation chỉ khi không trễ dash |
| Travel | Hai tia nước, speed line theo hướng, afterimage nhẹ (ít bản), kéo dãn theo hướng di chuyển, trail nước ngắn |
| End | Tia nước giảm, tắt; thân về tỉ lệ thường; settle ngắn; trail fade |

- Hướng VFX = hướng dash thật, không theo hướng ngắm.
- Không đổi quãng, tốc độ, cooldown, collision. Afterimage không phải hitbox; trail không gây damage.
- Water Bubble chỉ theo trạng thái bất tử thật (HV03).
- Camera: nhẹ, có giới hạn (`08`); không zoom mạnh mặc định. Dash là L3 (`09`).
Tuning: `11` (DS-*).
