# 06 – Star Power

Cần: `00`, `01`; GDD `STP-1..4`; HUD C09 (`docs/UI-Design.md`). Trạng thái: chờ duyệt Style Pilot.

| Stage | Asset | Ghi chú |
| --- | --- | --- |
| Activation | FX-S02 Starburst quanh Hero | Theo `k_StarPowerStarted` |
| Water Gun powered | Súng phóng to (`STP-2`) + vài nét vàng | Chỉ hình, không đổi collider |
| Active | FX-S03 Energy Streak nhỏ, FX-S01 sparkle thưa | Nhẹ; không glow liên tục che Hero |
| Refresh | Starburst nhỏ | `k_StarPowerRefreshed` |
| Expiration | Sparkle rơi, tắt dần | `k_StarPowerEnded` |

- Màu vàng; không dùng vòng nước xanh (dễ nhầm W03, Bubble).
- VFX Powered riêng từng Sub Weapon chỉ làm sau khi Logic chốt modifier tương ứng; art không quyết powered modifier.
