# 07 – Map Selection art

Phụ thuộc: 04, 05 đã duyệt; `docs/UI-Design.md` UI-02 và C05 (ô art 496×310 trong card 544×480); UI Spec v0.4 module 03; Manifest A05 (MA2).

| ID | Asset | Source | Nội dung |
| --- | --- | --- | --- |
| A05 `map_jungle` | Thumbnail Jungle | 1024×640 | Cây, đá, nền xanh, biên mực |
| A05 `map_desert` | Thumbnail Desert | 1024×640 | Cát, xương rồng, tàn tích, biên mực |
| A05 `map_dungeon` | Thumbnail Dungeon | 1024×640 | Concept Future, chưa production; card vẫn hiện (khóa, "Coming soon") theo UI-02 |

- Không bake tên map, icon khóa hay trạng thái chọn (khóa là `lock`, `lock_overlay` của UI Module 01; vòng khoanh là `selected_circle`).
- Dựng thumbnail từ asset môi trường đã duyệt để nhất quán; bố cục phải còn đọc được khi thu về 496×310.
- UI Module 03 chỉ giữ layout, rect; không gen A05 ở đó.
