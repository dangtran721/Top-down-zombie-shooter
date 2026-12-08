# 03 – Weapon Attachment: Water Gun

Cần: `00-Character-Lock.md`, H13 Grip Hand (Module 01). Trạng thái: chờ duyệt Module 01.
Đích Unity (đề xuất): `Assets/06Art/Weapon/Main/`.

## Đã chốt
- Water Gun thuộc Weapon Catalog, Item ID `main`, Asset W00 (A15). Không tạo Rifle hay vũ khí chính mới (GDD R2.10).
- Dùng lại thiết kế đã duyệt, không gen lại chỉ vì Hero chuyển sang Spine.
- Hướng ngắm độc lập hướng di chuyển; súng là sprite riêng, không gắn cứng vào tay hay torso.
- Powered chỉ phóng to hình (GDD `STP-2`), không đổi collider.

## Audit asset có sẵn (`~/Personal/INK-PANIC-Art/_cut/Module10/`)
| Cần | File có sẵn | Phân loại |
| --- | --- | --- |
| Gun body 512×256, nòng hướng phải | `w00_gun_world.png` | Reuse; kiểm tỉ lệ so với H00 |
| Hand grip sprite | `w00_hand.png` (tay có ống tay xanh) | Không khớp Hero lock → dùng H13 (Module 01) |
| Muzzle splash riêng | `water_splash` (Module 02 UI), `w04_endpoint` | Reuse candidate; quyết ở Module 06 |
| Projectile | `water_droplet.png`, `water_trail.png` | Reuse |
| Powered visual | Chưa có | New (HV09, Module 06) |

## Attachment
- Pivot xoay: điểm cầm (giữa tay cầm). Grip Attachment trùng pivot; H13 đặt tại đây, phải khớp hình tay cầm.
- Muzzle Attachment: đầu nòng; nguồn của muzzle splash và projectile.
- Ghi tọa độ grip, muzzle trên canvas 512×256 khi kiểm `w00_gun_world`.

## Việc tiếp theo
Ghép thử H00 + H13 + `w00_gun_world` (hậu xử lý ảnh, không cần hỏi) để kiểm tỉ lệ. Chỉ gen lại nếu tỉ lệ hoặc nét không khớp Hero.
