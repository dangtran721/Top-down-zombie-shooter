# 03 – Water Weapons: W01, W03, W04, W06

Cần: `00`, `01`; luật ở GDD `WPN` (bảng W01–W06); hình vũ khí ở UI Spec Module 10 (`_cut/Module10/`, README CV1). Trạng thái: chờ duyệt Style Pilot. VFX theo vị trí và kết quả gameplay; không thêm tick sát thương, mục tiêu, số lần trúng.

## W01 Splash Boomerang
Stages: launch splash → thân boomerang xoay (`w01_boomerang`) → trail cong thể hiện hướng và vòng quay → contact splash → quay về vị trí hiện tại của player → biến mất khi về. Thân là boomerang đồ chơi đã duyệt, không kim loại (README CV5). Trail không gây sát thương.

## W03 Water Zone
Ground-space, tâm theo Hero, trên terrain dưới nhân vật; kích thước theo Area thực tế. Một ground sprite vũng nước nông bất quy tắc, cyan bán trong suốt, biên nước vẽ tay, vài ripple (`w03_ripple`), nét chảy nhẹ; tại quái trúng có hiệu ứng mực tan cục bộ. Không giống khiên bảo vệ; không che quái, pickup, telegraph; không particle liên tục phủ cả vùng. Asset vũng: New (sau pilot).

## W04 Splash Chain
First strike → tia nước nối các mục tiêu (nét nước nguệch ngoạc, hơi cong; `w04_segment` lặp, `w04_junction`, `w04_endpoint`) → strike kế tiếp → splash ở mỗi mục tiêu → biến mất nhanh. Thứ tự mục tiêu lấy từ targeting gameplay. Không laser neon, không tia điện. Ưu tiên line renderer dùng texture `w04_segment` (line là chuyển động / hiển thị, texture là asset tĩnh).

## W06 Water Balloon
Launch → đường bay cong (chỉ trình bày) → bóng đổ (`w06_shadow`) → chạm đất tại vị trí gameplay → vỡ → splash lớn (FX-W02) → giọt (FX-W01), ripple ngắn (FX-W03). Bóng bay đồ chơi, không bom. Splash theo bán kính AoE thực tế; không dời thời điểm sát thương cho khớp animation khi Logic chưa duyệt.
