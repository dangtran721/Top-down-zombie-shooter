# 05 – UI Integration

Cần: `docs/UI-Design.md` C07 (HP bar), C09 (Star panel); `docs/UI-Contract.md`. Trạng thái: chờ bước 7. Không đổi layout HUD.

## Star Power (C09)
- Icon sao trên HUD dùng `star_master` và layer fill / outline / empty hiện hành; PK01 chỉ giữ cùng nhận diện, không thay icon HUD.
- Tiến độ đọc `k_StarCountUpdate` (`StarSnapshot`); không bake tiến độ vào Pickup.
- Có thể pulse nhẹ icon sao khi số sao tăng. Không làm hiệu ứng bay từ world lên HUD khi chưa review.

## HP (C07)
- Thanh HP phản ánh `k_HpUpdate` (HP hiện tại / tối đa).
- Không hiển thị healing number: Contract chưa có lượng hồi (README PA3). Không hiện lượng hồi giả định.

## Phụ thuộc chưa có
Event nhặt item cho hiệu ứng Collect (README PA4): đề xuất cho UI-Contract §7 Presentation hook, bàn giao Gameplay.
