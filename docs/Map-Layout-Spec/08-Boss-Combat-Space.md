# 08 – Boss Combat Space (`MAP-5`, ML06)

Không đấu trường riêng, không khóa cửa, không dịch chuyển Hero, không dọn vật cản, không đổi biên khi boss ra.
Kiểm với catalog boss hiện hành (GDD `BOS-4`; skill P30, P49 chưa chốt → **Pending**):
- Thân boss lọt qua đường vòng (Jungle pilot: boss r 1,5 vẫn nối mọi vùng vừa thân, `03`).
- Đường boss tiến tới Hero; đường thoát của Hero.
- Telegraph đọc được (không bị tán cây, Ink Stain, Water Zone che; `docs/Combat-VFX-Spec/08`).
- Đường charge (nếu có skill charge), projectile, AoE đọc được.
- Nhiều boss cùng lúc nếu gameplay cho phép (`BOS-1`).
Không thiết kế map theo một boss; không thêm trigger arena, phá vật cản, teleport.
