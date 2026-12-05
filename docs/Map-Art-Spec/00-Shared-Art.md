# 00 – Shared art (môi trường)

Style chung theo `docs/Art-Direction.md` mục 2, 3; mục này chỉ ghi phần riêng của môi trường.

## Style
- Childlike Scribble Cartoon: như trẻ 7 tuổi vẽ bằng bút chì và sáp màu. Outline đậm, hơi lệch, nguệch ngoạc, nhiều nét chồng; tô không đều, thấy hướng nét sáp; hình khối đơn giản, hơi méo, vui nhộn.
- Nền giấy kem ấm; hạn chế shading, không tạo chiều sâu quá mức; mực tím đen tương phản với môi trường.
- Không glossy, realistic, pixel art, clean vector, 3D. Không máu, xác, horror.
- Môi trường kém nổi bật hơn Hero, quái, projectile, telegraph (GDD ART-05). Nền không quá nhiều chi tiết làm giảm khả năng đọc gameplay.

## Source resolution đề xuất (không phải kích thước hiển thị hay collider)
| Nhóm | Source |
| --- | --- |
| Paper Base | 1024×1024 |
| Ground Tile, Ground Patch | 512×512 |
| Decoration nhỏ | 128×128 |
| Decoration vừa, Rock / Bush | 256×256 |
| Cây lớn, tàn tích | 512×512 |
| Khúc gỗ đổ, tường | 512×256 |
| Ink Stain | 256×256 hoặc 512×512 |
| Spawn Puddle, Boss Gate | 512×512 |
| Frame VFX dùng chung | 256×256 hoặc 512×512 |

## Quy tắc file
- PNG RGBA; sprite độc lập nền trong suốt; không viền trắng thừa.
- Không bake chữ, tên asset, chú thích; không bake bóng nếu cần lớp bóng riêng.
- Padding nhất quán; không cắt silhouette.
- Frame animation cùng canvas và pivot. Không dùng contact sheet thay sprite production; sprite sheet chỉ khi được yêu cầu cho animation.

## Pivot
- Ground Tile, Ground Patch, Ink Stain, Spawn Puddle, Boss Gate: giữa.
- Cây, xương rồng, đá, cột và vật đứng: điểm chạm đất.
- Decoration: điểm chạm đất, hoặc giữa nếu nằm phẳng.

## Layer đề xuất (thấp → cao)
1. Paper Base
2. Ground Color / Texture
3. Ground Decoration
4. Ink Stain
5. Ink River / Spawn Puddle / Boss Gate
6. World Objects, Hero, quái (Y-sorting khi phù hợp)
7. Foreground Canopy
8. Combat VFX, Telegraph
9. HUD screen-space

Không quyết cách sorting hay collider từ hình ảnh (collider, vật cản theo GDD `NAV` và code).
