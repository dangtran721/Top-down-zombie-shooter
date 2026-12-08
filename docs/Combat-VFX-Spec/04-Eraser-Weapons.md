# 04 – Eraser Weapons: W02, W05

Cần: `00`, `01`; GDD `WPN` W02, W05; hình ở `_cut/Module10/`. Trạng thái: chờ duyệt Style Pilot. Hai vũ khí dùng chung FX-E01, E02, E03 và death M3 (`07`), nhưng attack / impact khác nhau.

## W02 Eraser (cục tẩy chì)
Launch → cục tẩy xoay bay tới (icon W02: hồng / xanh) → chạm → vụn tẩy bung (FX-E01) → nét chà xóa (FX-E02 `w02_rub_impact`) → hiệu ứng vùng theo bán kính nổ thực tế → M3 nếu quái bị hạ (CV3). Không nổ lửa, không nổ nước. Không xóa terrain, vật cản, quái còn sống.

## W05 Erasing Hand
Bàn tay xuất hiện tại mục tiêu gameplay chọn (không cần bay từ Hero) → gôm chạm → chà ngắn qua lại quanh thân mục tiêu (`w05_hand_eraser`) → vụn tẩy → nét chà (FX-E03 `w05_hit_rub`) → tay biến mất → M3 nếu quái bị hạ. Nhiều tay cùng lúc theo luật gameplay; art không quyết số tay. Một bộ chuyển động dùng cho mọi quái (tween / animation trên sprite tay), không làm riêng từng quái.
