# 12 – Playtest Checklist

Không ghi Playtested hay Ready for Production khi chưa kiểm thật. Kết quả ghi vào `11` (cột Playtest notes) và tóm tắt ở `docs/Project Status.md`.

## Pilot (Movement, Water Gun recoil, Normal hit, M1 + M2, Dash)
- [ ] Responsiveness: di chuyển, bắn, dash phản hồi ngay frame nhận input; không pha nào chờ animation.
- [ ] Bouncy & Punchy: thấy được lean, nhún, recoil, squash, stretch mà không méo silhouette scribble.
- [ ] Readability: quái trúng không bị tưởng đã chết; death rõ; Hero dễ thấy giữa đông quái.
- [ ] Stacking: bắn liên tục ở Attack Speed cao không cộng recoil, flash; chết hàng loạt không ngợp hình; không shake ở sự kiện L1–L2.
- [ ] Art: nét sáp, outline tay giữ được khi scale / xoay / deform.
- [ ] Gameplay không đổi: collider, vị trí, cooldown, damage timing giống trước khi bật feedback.
- [ ] Pause / Level Up / Game Over: world feedback dừng đúng; popup animation chạy; Resume không giật.
- [ ] Quality Low: chỉ mất trang trí, không mất thông tin P0.
