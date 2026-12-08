# 02 – Main Weapon: Water Gun

Cần: `00`, `01`, `docs/Hero-Art-Spec/03` (muzzle attachment). Trạng thái: chờ duyệt Style Pilot.

| Stage | Asset | Space / anchor | Spawn → End |
| --- | --- | --- | --- |
| Muzzle anticipation (nếu hợp) | Tween trên súng | Súng | Trước khi bắn; chỉ trình bày |
| Muzzle splash | FX-W02 thu nhỏ | World; muzzle attachment; xoay theo hướng ngắm | Mỗi phát → vài frame |
| Projectile | FX-W01 `water_droplet` | World; theo projectile gameplay | Sinh / hủy theo gameplay |
| Trail ngắn | FX-W04 `water_trail` | Ngược hướng bay | Theo projectile |
| Contact splash | FX-W02 nhỏ + FX-W01 | Vị trí chạm thực tế | Khi trúng → ngắn |

- Projectile rõ silhouette khi nhỏ; không splash to cho mỗi viên.
- Powered (`STP-2`): cùng nhận diện, mạnh hơn bằng scale / thêm nét; không đổi số đạn, vùng sát thương, hitbox.
