# Hero Art & Spine Production Spec – INK PANIC!

Phiên bản: v0.1 (user giao 2026-12-08) · Chi tiết của A14 trong `docs/Asset-Manifest.md`, không thay thế. Theo GDD v2.8 (R9 Hero Design, `PLY-2`, `FLW-3`), `docs/Art-Direction.md` §4 (Hero lock), TDD `6-ANIM-BACKEND`, `6-ANIM-LOD`, `docs/UI-Design.md` (UI-01, UI-07, C10).
Trạng thái: **Active** – đang ở Module 01 Body Parts Pilot (mới có prompt, chưa gen).

## Phạm vi
- Thiết kế asset production, trang bị Hero, đặc tả animation và prompt gen ảnh cho Water Kid. Không redesign Hero đã khóa (`00-Character-Lock.md`).
- Không đổi gameplay, balancing, kiến trúc kỹ thuật. Không sửa GDD, TDD, Base hay Memory trong Art session.
- Không tuyên bố đã có Spine rig khi mới có PNG. License, version, atlas, performance theo TDD `6-ANIM-BACKEND`.
- Art là asset tĩnh (`ARCH-UI` 7.2, Base TD v1.5): không tạo art bằng code; tạo artwork bằng code (kể cả bake offline) phải xin duyệt. Chuyển động, particle, shader theo Base Animation Design (`ANIM-*`, Draft).

## Quy trình agent
1. Đọc README và `00-Character-Lock.md` một lần mỗi session.
2. Chỉ đọc module được giao và dependency trực tiếp (cột "Cần" ở bảng dưới).
3. Audit asset có sẵn, phân loại Reuse / Modify / New / Pending; không gen lại asset đã duyệt.
4. Prompt tiếng Anh, chia batch nhỏ, mỗi prompt tự chứa đủ mục ở "Prompt phải có" dưới đây. Đính kèm ảnh Hero chính thức cho mọi batch cần giữ ngoại hình.
5. Dừng sau mỗi batch chờ user duyệt. Ghi tiến độ vào `09-Production-Manifest.md`. Không chạy Unity build khi chỉ soạn đặc tả hoặc prompt.

Prompt phải có: Asset ID, filename, source resolution, đường dẫn đích Unity, approved reference, ngoại hình chính xác, tỉ lệ tương đối, hướng nhìn, bố cục canvas, pivot / attachment point, joint overlap, layer, nền trong suốt thật, negative, acceptance.

## Module và thứ tự
| Module | Nội dung | Cần | Trạng thái |
| --- | --- | --- | --- |
| 00 | Character Lock | – | Chốt |
| 01 | Body Parts Pilot (H01–H19) | 00 | **Đang làm**: có prompt pilot |
| 02 | Hero Equipment: Jetpack (EQ01–EQ05) | 00, 01 | Chờ duyệt 01 |
| 03 | Weapon Attachment: Water Gun, grip, muzzle | 00, 01 | Chờ duyệt 01 |
| 04 | Direction & Layering | 00, 01 | Chờ 02, 03 |
| 05 | Animation States | 00, 04 | Chờ 04 |
| 06 | Hero VFX (HV01–HV09) | 00 | Chờ 02 |
| 07 | Defeat Presentation | 00, 01, 06 | Chờ 05 |
| 08 | Spine Rig Pilot | 01–05 | Chờ asset; chặn bởi Spine license / version (TDD) |
| 09 | Production Manifest | – | Theo dõi |

Thứ tự: 00 → 01 → (duyệt) → 02, 03 → 04 → 05, 06 → 07 → 08.

## Asset ID
ID cha giữ nguyên trong `docs/Asset-Manifest.md`; ID con là **Proposed**, chốt khi pilot được duyệt.

| ID cha | ID con | Module |
| --- | --- | --- |
| A14 Hero modular | H01–H19 body, H00 assembled reference | 01 |
| A14 (twin tanks, straps, nozzles) | EQ01–EQ05 Jetpack | 02 |
| A15 W00 / Item `main` | Không đổi; dùng `w00_gun_world`, grip, muzzle (Module 10 UI đã cắt) | 03 |
| G09 Water Jet, giọt rỉ; A14 dizzy stars, ink stains | HV01–HV09 | 06, 07 |

## Mâu thuẫn và cách xử lý
| Mã | Mâu thuẫn | Xử lý |
| --- | --- | --- |
| HA1 | Art-Direction §4 cũ (kính bơi, concept "Dizzy Water Kid") và A14 cũ (hair, mouth, goggles) khác Character Lock mới | User chốt reference mới (2026-12-08). Đã sửa Art-Direction §4, A14. Concept "Dizzy Water Kid" và prompt `hero_menu_idle` / `hero_menu_shoot` đã gửi trước đó là Obsolete |
| HA2 | `docs/Spine-Standard.md` (Draft, chưa track) đề xuất Player làm frame-by-frame (A); TDD `6-ANIM-BACKEND` đã chốt Hero dùng Spine runtime | Theo TDD. Spine-Standard là Draft, không ghi đè TDD |
| HA3 | Spec gọi file `Chibi Worker Animation Sprite Sheet(1).png`; trên máy chỉ có bản không "(1)" | Dùng `~/Personal/JustSurvive_Art/02_Characters/Hero/Chibi Worker Animation Sprite Sheet.png`. User xác nhận nếu là ảnh khác |
| HA4 | Reference chỉ có hướng 3/4 phải; không có front, back | Hướng khác là thiết kế suy ra, làm ở Module 04 direction pilot, cần user duyệt |
| HA5 | Outline reference là nâu đậm `#2F1F0F`; palette UI dùng `#302630` (tím đậm) | Hero giữ nâu đậm theo reference; UI, quái giữ palette cũ |
| HA6 | Reference có mắt chữ X, pose nằm chết | Không dùng (Module 07); Defeat là ngồi bệt, mắt xoáy |
