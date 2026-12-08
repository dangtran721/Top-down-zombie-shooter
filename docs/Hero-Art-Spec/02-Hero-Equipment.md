# 02 – Hero Equipment: Jetpack

Cần: `00-Character-Lock.md`, kết quả Module 01 (H00, H07). Trạng thái: chờ duyệt Module 01; chưa có prompt.
Đích Unity (đề xuất): `Assets/06Art/Characters/Hero/Equipment/`.

## Concept đã chốt
- Trang bị **hình ảnh** của Hero, không thuộc Weapon Catalog; không có hệ thống trang bị (GDD R9: không inventory, ô trang bị, skin progression). Phục vụ dash (GDD `PLY-2`); không có cơ chế nhiên liệu.
- Hai bình nước đồ chơi sau lưng, màu cyan / xanh nước, có vòi phun; đơn giản, hợp tỉ lệ chibi. Không phải tên lửa quân sự, không sci-fi.
- Thiết kế bình theo icon UI đã duyệt `jetpack_fill` (Module 01 UI, `INK-PANIC-Art/_cut/Module01/`): hai bình bo tròn, dây nâu, khóa vàng, vòi xám. Icon dùng cho HUD Dash (C10) giữ nguyên, không vẽ lại.
- Không bake tia nước, giọt nước (thuộc Module 06).

## Catalog
| ID | Asset | Source | Ghi chú |
| --- | --- | --- | --- |
| EQ01 | Twin Water Tanks | 512×512 | Có thể gộp với EQ02 |
| EQ02 | Backpack Connector | 256×256 | Gộp nếu không cần chuyển động riêng |
| EQ03 | Harness / Straps | 256×256 | Vẽ trên torso, phải khớp H07 ở cả hướng trước và sau |
| EQ04 | Left Nozzle | 128×128 | Xoay riêng khi dash |
| EQ05 | Right Nozzle | 128×128 | Như EQ04 |

## Attachment
Back Mount (lưng torso), Left / Right Nozzle Mount (đầu dưới mỗi bình), Left / Right Water Emission (miệng vòi, hướng phun). Ghi tọa độ các điểm này trên canvas nguồn khi cắt.
Jetpack phải tháo / gắn được khỏi Hero; kiểm bằng ảnh ghép Hero có và không có jetpack.

## Prompt (sẽ viết sau khi duyệt 01)
Một ảnh ghép H00 + jetpack ở hướng 3/4 phải để kiểm tỉ lệ, rồi một ảnh exploded cùng scale (EQ01–EQ05). Đính kèm reference, H00, `jetpack_fill`.
