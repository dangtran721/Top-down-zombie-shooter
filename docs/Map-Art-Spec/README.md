# Map Environment Art Spec – INK PANIC!

Phiên bản: v0.1 (user giao 2026-12-06) · Theo GDD v2.5 (`MAP`, `NAV`, `SPW-5..7`), `docs/Art-Direction.md` v1.0, `docs/Asset-Manifest.md` v1.0, UI Production Spec v0.4 (HUD, Map Selection), `docs/Enemy-Art-Spec/` v0.1 (tỉ lệ nhân vật, quái).
Trạng thái: **Queued** (tài liệu đã chuẩn bị, chưa viết prompt, chưa gen). Làm sau khi xong các module UI hoặc khi user yêu cầu.

## Vai trò và phạm vi
- Thiết kế hình ảnh môi trường và soạn prompt gen asset production: Map Visual Design, Environment Asset Catalog, Visual Layout, Sprite Spec, Animation, VFX môi trường.
- Bối cảnh: quyển vở của một cậu bé đang bị mực xâm chiếm; mỗi map là một bức tranh cậu bé tự vẽ trong vở.
- Không quyết gameplay logic, collider thật, AI, spawning, balancing. Không đổi internal ID.

## Nguồn sự thật
| Nội dung | Tài liệu |
| --- | --- |
| Luật gameplay (biên map, sông, vũng, cổng, vật cản) | `docs/GDD.md` `MAP`, `NAV`, `SPW` |
| Phong cách | `docs/Art-Direction.md` |
| Asset ID, trạng thái | `docs/Asset-Manifest.md` (ID cha) + `09-Production-Manifest.md` (ID con, tiến độ) |
| HUD, Map Selection | `docs/UI-Design.md`, UI Spec v0.4 module 03, 04 |
| Tỉ lệ nhân vật, quái | `docs/Enemy-Art-Spec/00-Shared-Art.md` |
| Style reference chính | Art Atlas và production sprite đã duyệt |

## Quy trình agent (tiết kiệm token)
1. Đọc README này và `00-Shared-Art.md` một lần mỗi session.
2. Chỉ đọc module được giao và dependency trực tiếp; không đọc lại toàn bộ Base, GDD, TDD hay module đã xong.
3. Kiểm tra asset có sẵn, phân loại Reuse / Modify / New / Pending.
4. Mỗi batch chỉ soạn prompt cho một nhóm nhỏ; không gen toàn bộ catalog một lượt; không lặp prompt đã duyệt.
5. Mỗi prompt (tiếng Anh, tự chứa): Asset ID, filename, resolution; mục đích; hình dạng, silhouette, palette; nét và chất liệu sáp; góc nhìn (top-down hoặc top-down 3/4); bố cục trong canvas; nền trong suốt, padding; pivot, layer tách; frame layout nếu có; negative; tiêu chí nghiệm thu. Đính kèm reference đã duyệt; không dựa vào mô tả chung khi đã có sprite production làm chuẩn.
6. Ghi tiến độ, quyết định vào `09-Production-Manifest.md`; dừng sau mỗi batch chờ duyệt. Không chạy build / test khi chỉ soạn prompt.

## Module
| File | Nội dung | Trạng thái |
| --- | --- | --- |
| `00-Shared-Art.md` | Style, resolution, pivot, layering | Sẵn |
| `01-Paper-Ground-Pilot.md` | Pilot nền giấy và ground | **Làm đầu tiên** |
| `02-Ink-River.md` | Ink River, Ink Stain | Chờ |
| `03-Spawn-Boss-Gate.md` | Spawn Puddle, Boss Gate | Chờ |
| `04-Jungle-Environment.md` | J01–J18 | Chờ |
| `05-Desert-Environment.md` | D01–D18 | Chờ |
| `06-Map-Layout.md` | Bố cục hình ảnh; layout chức năng ở `docs/Map-Layout-Spec/` | Chờ |
| `07-Map-Selection-Art.md` | Thumbnail, tích hợp UI | Chờ |
| `08-Dungeon-Future.md` | Future | Không làm |
| `09-Production-Manifest.md` | Theo dõi asset | Sẵn |

Thứ tự: 00 → 01 → 02 → 03 → 04 → 05 → 06 → 07. Module 03 dùng chung với `docs/Enemy-Art-Spec/06` (VFX trồi lên ở đó).

## Mâu thuẫn với tài liệu hiện hành
| ID | Vấn đề | Đề xuất (chưa duyệt) | Chặn |
| --- | --- | --- | --- |
| MA1 | ENV-S01 Paper Base nguồn 1024²; UI A01 `paper_tile` 512² đã gen ở UI Module 02 (chờ duyệt) | Pilot 01 xem `paper_tile`: đạt thì Reuse (và nâng 1024² nếu cần), không thì gen ENV-S01 và UI dùng chung | 01 |
| MA2 | Thumbnail Map Selection (module 07) trùng UI A05 / UI Module 03 (đang tạm bỏ qua) | A05 làm ở module 07 này, sau khi asset Jungle, Desert được duyệt; UI Module 03 chỉ giữ layout | 07 |
| MA3 | Spawn Puddle, Boss Gate có ở cả module 03 và `docs/Enemy-Art-Spec/06` | Hình vũng, cổng (base, ripple, swirl, warning) thuộc module 03; VFX trồi lên thuộc Enemy spec 06 | 03 |
| MA4 | Màu outline: spec quái dùng nâu đậm, UI dùng #302630 | Theo quyết định EA1 của `docs/Enemy-Art-Spec/README.md` | 01 |
| MA5 | Kích thước, layout map, số lượng và vị trí Spawn Puddle, Boss Gate chưa chốt (GDD P34, B53); hiện có vật cản placeholder theo code (Batch 07a) | Module 06 chỉ làm mockup hình ảnh; tọa độ production chờ Logic | 06 |
