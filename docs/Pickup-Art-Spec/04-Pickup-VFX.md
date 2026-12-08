# 04 – Pickup VFX

Cần: `00-Shared-Art.md`, PK01, PK02 đã duyệt. Trạng thái: chờ bước 4, 6. Đích: `Assets/06Art/VFX/Pickup/`.
Ưu tiên tái sử dụng; không mặc định gen đủ 6 asset. Hình VFX là sprite tĩnh; particle / tween chỉ là chuyển động. Particle dùng chung, không hệ thống riêng cho mỗi sao; không shader riêng nếu sprite + tween đủ.

| ID | Asset | Source | Audit / ghi chú |
| --- | --- | --- | --- |
| PK03 | Shared Pickup Shadow | 128×64 | Reuse candidate `w06_shadow`; dùng chung cho Star và Bandage |
| PK04 | Star Sparkle | 64×64 | New (nhỏ, vàng, nét sáp) |
| PK05 | Star Collect Burst | 256×256 | Reuse candidate `starburst` (A12) thu nhỏ |
| PK06 | Star Magnet Trail | 128×64 | Có thể dùng Trail / particle với sprite PK04; gen chỉ khi cần |
| PK07 | Healing Plus Particle | 64×64 | New (dấu cộng đỏ hoặc xanh lá nhạt, nét sáp) |
| PK08 | Healing Collect Burst | 256×256 | New hoặc ghép PK07 theo vòng (particle) |

## World layering (candidate; không đổi sorting hiện hành)
1 Paper / Ground · 2 Ground Decoration · 3 Pickup Shadow · 4 Pickup Sprite · 5 Hero / Enemy / World Object · 6 Pickup Collection VFX · 7 Combat VFX, Telegraph · 8 HUD.
Pickup dễ thấy nhưng không che thông tin combat.
