# 03 – Pickup Animation

Cần: `00-Shared-Art.md`, PK01, PK02 đã duyệt. Trạng thái: chờ bước 5–6.
Mọi chuyển động là tween trên sprite (không Spine, không frame-by-frame). Biên độ, góc, thời lượng là candidate visual tuning. Chỉ trình bày: không đổi vị trí gameplay, collider, thời điểm nhặt; không thêm delay, bất tử hay thời gian chờ (GDD `ITM-2`, `ITM-3`; README PA5).

## Idle
- Star: nhấp nhô nhẹ theo Y, lắc qua lại góc nhỏ, thỉnh thoảng một sparkle (PK04), bóng (PK03) co giãn theo độ cao.
- Bandage: nhấp nhô nhẹ, nghiêng qua lại, thỉnh thoảng một dấu cộng nhỏ (PK07) với tần suất thấp; không phát sáng liên tục.
- Tween lệch pha ngẫu nhiên giữa các Pickup để nhiều sao không nhún đồng loạt.

## Spawn (theo event rơi item hiện hành)
Scale-in ngắn, có thể nảy nhẹ trên giấy; bóng hiện cùng lúc; không hiệu ứng lớn che quái. Không quyết định lại vị trí spawn.

## Magnet (chỉ Star, `ITM-3`)
Bay về Hero theo trạng thái hút thực tế; có thể nghiêng theo hướng bay; trail vàng ngắn (PK06), không dài khi nhiều sao bị hút cùng lúc; thu nhỏ khi hoàn tất. Bandage **không** bị hút (`ITM-2`). Không đổi tầm, tốc độ, điều kiện hút.

## Collect
- Star: thu nhỏ, biến mất, vài sparkle vàng (PK05).
- Bandage: thu nhỏ, biến mất, vài dấu cộng nhỏ quanh Hero, healing burst xanh lá nhạt / kem (PK08); không hiệu ứng hồi máu kéo dài.
Cần hook lúc nhặt (README PA4).
