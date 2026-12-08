# 07 – Power & Progression Feel (sau pilot)

Cần: `00`; `docs/Pickup-Art-Spec/03`, `05`; `docs/Combat-VFX-Spec/06`; `docs/UI-Contract.md` (lên cấp, `k_StarCountUpdate`, `k_HpUpdate`, Star Power events); `LevelUpController`.

## Pickup
- Star: idle bounce nhỏ, nhặt gọn, sparkle vàng ngắn, HUD pulse nhẹ (gộp khi nhặt nhiều cùng lúc); tiến độ theo dữ liệu thật.
- Bandage: nhặt gọn, healing xanh lá / kem, dấu cộng nhỏ; HP bar theo giá trị thật; không hiện lượng hồi giả định.
- Không shake cho pickup thường; nhặt nhiều cùng lúc không tạo feedback cộng dồn sai.

## Star Power
- Activation (L4): starburst vàng rõ, mạnh hơn bắn thường; súng powered; Hero phản ứng ngắn; activation audio cue (GFC3). Shake: candidate trong budget (`08`). Zoom: Pending.
- Active: sparkle vàng nhẹ, vũ khí mạnh hơn theo modifier đã chốt; không che Hero; không vòng nước xanh.
- Expiration: giảm dần, vũ khí về bình thường, chuyển trạng thái rõ.
- Không trễ activation / expiration chờ animation; không đổi duration, ngưỡng, stacking.

## Level Up
- Lên cấp (L4): nhấn mạnh ăn mừng ngắn; thẻ hiện theo UI-04 (stagger). Gameplay dừng theo flow hiện hành (`Time.timeScale = 0`, GFC1) → animation popup dùng unscaled time.
- Chọn thẻ: phản hồi ngay, nhấn thẻ được chọn, xác nhận nhỏ; không trễ apply upgrade (khóa click 0,4 s là của `LevelUpController`, không phải của art).
- Nhiều cấp chờ: không mất cấp, không cộng ăn mừng vô hạn, không mở popup chồng ngoài flow (`LVL-6`).
- Kết quả: feedback theo loại Weapon / Sticker; không hiện chỉ số không có trong dữ liệu.
