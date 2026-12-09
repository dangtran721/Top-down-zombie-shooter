# 09 – Production Manifest (môi trường)

ID con và tiến độ của asset môi trường. ID cha, quy ước file chung ở `docs/Asset-Manifest.md` (mục 0, 2); không chép lại ở đây.

## Mapping ID
| ID môi trường | ID cha (Asset Manifest) | Ghi chú |
| --- | --- | --- |
| ENV-S01 Paper Base | A01 (`paper_tile`) | MA1: có thể Reuse `paper_tile` |
| ENV-S02 Ink River | G01 | |
| ENV-S03 Ink Stain | G14 (đề xuất mới) | |
| ENV-S04 Spawn Puddle | G02 | |
| ENV-S05 Boss Gate | G10 (đề xuất mới) | |
| J01–J03, D01–D03 Ground | G15 (đề xuất mới) | |
| J04–J18, D04–D18 vật thể, trang trí | G07 | |
| Thumbnail Jungle, Desert, Dungeon | A05 | Module 07 |

## Asset có sẵn (kiểm tra khi làm module)
- Gói ngoài repo: Art Atlas phần Environment (Jungle: cây dừa, bụi, đá, gốc cây, cỏ; Desert: xương rồng, đá cát, vòm đá, xương, cây khô; Dungeon: cột, tường gạch, thùng, thùng gỗ, pha lê, nến) – concept, không phải sprite production; `JustSurvive_Art/05_Environment/*_preview_prototype.svg` – icon 50×50, quá sơ sài để Modify.
- UI Module 02 (chờ duyệt): `paper_tile`, `paper_bg`, `menu_jungle_stage`.
- Trong Unity: `Assets/05Tilemap/Map1`, prefab `Assets/01Prefaps/Map/Jungle (new)`, `Desert` (placeholder).

## Theo dõi
| ID | File | Trạng thái | Duyệt style | Ghi chú |
| --- | --- | --- | --- | --- |
| ENV-S01 | `_cut/Module02/paper_tile.png` | Reuse | | Pilot 01; lặp 2×2 không nối |
| A05 | `_cut/Map/MapSelection/map_{jungle,desert,dungeon}.png` | Imported 2026-12-09 | Chờ duyệt | Gen theo `07` #2–#4; Desert có xương (đúng vật thể Desert trong Art Atlas); làm lại từ asset thật khi 04, 05 xong nếu lệch |
| A04 `book_open` | | Chưa gen | | `07` #1; UI-02 tạm dùng `panel_paper` |
| J01 | `_cut/Map/j01_grass_ground.png` 512² | Gen + hậu xử lý (hòa 60 % lên `paper_tile`) | Chờ user | Lặp 2×2 không nối; Hero, quái, đạn đọc rõ |
| D01 | `_cut/Map/d01_sand_ground.png` 512² | Gen + hậu xử lý (giảm bão hòa, hòa 45 % lên `paper_tile`) | Chờ user | Bản gốc làm sao vàng chìm vào cát; sau xử lý sao nổi rõ |
