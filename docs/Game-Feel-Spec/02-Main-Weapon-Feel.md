# 02 – Main Weapon Feel: Water Gun (Pilot: recoil)

Cần: `00`; VFX ở `docs/Combat-VFX-Spec/02`; súng, muzzle ở `docs/Hero-Art-Spec/03`; nhịp bắn ở TDD `5-BURST`.

| Pha | Presentation (Proposed) |
| --- | --- |
| Fire | Muzzle splash ngay; projectile theo gameplay event; súng giật ngược hướng bắn; tay / cánh tay phản ứng nhỏ |
| Follow-through | Hồi đàn hồi ngắn về vị trí nghỉ; Hero dao động phụ nhỏ |
| Impact | Splash nhỏ tại điểm chạm; hit reaction của quái (`04`); audio cue (GFC3) |

- Không camera shake cho phát thường; không knockback toàn thân Hero; không trễ spawn projectile chờ anticipation.
- Attack Speed tăng (burst ngắn, TDD `5-BURST`): recoil co ngắn theo nhịp thật; phát mới đè lên recoil đang chạy (restart từ biên độ hiện tại, có trần), **không** queue, không cộng dồn vô hạn.
- Powered (`STP-2`): recoil, muzzle, impact mạnh hơn về hình; không đổi modifier gameplay.
- Hiện có `GunShake` (Animator bool `Shooting`); thay bằng tween / rig khi có lớp view (TDD `6-ANIM-BACKEND`).
Tuning: `11` (WG-*).
