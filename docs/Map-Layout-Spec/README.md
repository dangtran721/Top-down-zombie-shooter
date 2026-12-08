# Map Layout Spec – INK PANIC!

Phiên bản: v0.1 (user giao 2026-12-08) · Cách tổ chức asset môi trường thành map chơi được. Hình asset ở `docs/Map-Art-Spec/` (không chép lại). Theo GDD `MAP-1..6`, `NAV-1..4`, `SPW-5..7`, B40, B49, B53, P34, P57, P59; TDD `6-NAV`, `6-SPAWN`, `6-BOSSGATE`, Decision Log R1 (Ink River là dải ô trong `NavGrid`); code `MapRuntime`, `NavGrid`, `PlaceholderObstacleLayout`, prefab `Assets/01Prefaps/Map/Jungle (new)`, `Desert`.
Trạng thái: **Active** – Jungle Functional Layout Pilot v0.1 user duyệt 2026-12-08 (số đo vẫn Provisional tới khi kiểm trong Unity). Desert Functional Layout Pilot v0.1 user duyệt 2026-12-08. Bước kế: Art Composition (cần asset Map-Art-Spec) hoặc dựng thử trong Unity. Chưa dựng trong Unity, chưa playtest.

## Đã chốt (user, ML01–ML08)
Jungle J02 Forest Islands · Desert D02 Scattered Ruins · Map pilot 4 × 4 viewport camera · mật độ vật cản Jungle 10–20 %, Desert 5–10 % · map làm tay cố định (không procedural) · boss đánh ở khoảng trống tự nhiên · Hero Start cố định · biên Ink River cố định.

## Phạm vi
- Layout, đo đạc, blueprint, placement manifest. Không đổi gameplay, kiến trúc, camera; không sửa GDD, Base, Memory, code; không build.
- Không thiết kế procedural generation. Fixed map không có nghĩa spawn ở điểm cố định (Hybrid Spawning giữ nguyên).
- Số đo là **Provisional** tới khi kiểm trong Unity; không ghi Playtested hay Ready for Production.

## Quy trình agent (mỗi batch)
Audit asset map → audit kiến trúc map hiện có → yêu cầu layout → blueprint chức năng → kiểm navigation, clearance → art composition → placement manifest → báo Confirmed / Provisional / Pending → chờ duyệt. Không làm Jungle và Desert trong cùng batch; không gen asset trước khi biết placement cần gì.
Công cụ đo và vẽ blueprint: `~/Personal/INK-PANIC-Art/_tools/jungle_layout_pilot.py` (ngoài repo); kết quả trong `blueprints/`.

## Module
| Module | Nội dung | Trạng thái |
| --- | --- | --- |
| 00 | Layout Direction ML01–ML08 | Chốt |
| 01 | Map Scale & Coordinates | Provisional |
| 02 | Functional Layers L01–L07 | Chốt |
| 03 | Jungle Layout (Forest Islands) | **Functional v0.1 duyệt** (2026-12-08) |
| 04 | Desert Layout (Scattered Ruins) | **Functional v0.1 duyệt** (2026-12-08) |
| 05 | Boundary & Ink River | Có dependency MLC1 |
| 06 | Obstacle & Navigation | Provisional |
| 07 | Hero Start & Spawning | Provisional |
| 08 | Boss Combat Space | Pending skill catalog |
| 09 | Environment Readability | Chờ asset |
| 10 | Map Selection Integration | Chờ layout duyệt |
| 11 | Placement Manifest | Jungle pilot |
| 12 | Map Validation Checklist | – |
| 13 | Dungeon Future | Không làm |

## Dependency và mâu thuẫn
| Mã | Vấn đề | Xử lý |
| --- | --- | --- |
| MLC1 | Spec muốn biên Jungle "hữu cơ, bất quy tắc"; code dùng biên **chữ nhật** từ bounds sprite nền (`PlayerController` → `MapRuntime`), Hero clamp và sông là dải 2,5 u bên trong (TDD R1) | Pilot: biên va chạm giữ chữ nhật; mép mực hình ảnh uốn lượn **trong** dải 2,5 u để không có tường vô hình xa mép hình. Biên va chạm không chữ nhật cần TDD xem lại (Decision Log R1 đã ghi điều kiện xem lại) |
| MLC2 | Kích thước collider thật của Hero, Normal, Heavy, Boss rải rác trong prefab có scale lồng nhau | Clearance đo bằng bán kính giả định (Hero 0,35 u, Normal 0,5, Heavy 0,75, Boss 1,5) và ô `NavGrid` 1 u; đo lại trong Unity |
| MLC3 | "4 × 4 viewport" là biên ngoài hay vùng chơi | Pilot: biên ngoài = 4 × 4 viewport; vùng chơi = biên ngoài trừ dải sông. User xác nhận |
| MLC4 | Asset Jungle J01–J18 chưa gen (Map-Art-Spec Queued) | Pilot dùng footprint placeholder; danh sách Reuse ở `11` |
| MLC5 | Spec nhắc "Weapon-Art-Spec", "Map Selection Specification" | Không có trong repo; dùng UI Module 10, `docs/UI-Design.md` UI-02, `docs/Map-Art-Spec/07` |
| MLC6 | Occlusion (Hero sau tán cây) | Technical dependency; không tự thêm shader làm mờ (`09`) |
