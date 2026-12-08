# 06 – Hero VFX

Cần: `00-Character-Lock.md`. Trạng thái: chờ Module 02.
Đích Unity (đề xuất): `Assets/06Art/VFX/Hero/`. ID cha: G09 (Water Jet, giọt rỉ), A14 (dizzy stars, ink stains).

## Catalog
| ID | Asset | Source | Ghi chú |
| --- | --- | --- | --- |
| HV01 | Water Jet | 256×512 | Phụt ngược hướng dash; cyan / xanh nước; nước lỏng, không phải lửa tên lửa |
| HV02 | Jet Splash | 256×256 | Bắn tung ở miệng vòi |
| HV03 | Water Bubble | 512×512 | Bao quanh Hero, giữa trong suốt, không che mặt; khác rõ Water Zone W03; hiện khi bắt đầu bất tử, tắt đúng lúc hết; hình ảnh không quyết định thời gian bất tử (GDD `PLY-2`, R9) |
| HV04 | Dash Speed Lines | 512×256 | |
| HV05 | Hit Ink Flecks | 256×256 | Mực tím, không máu |
| HV06 | Ink Stain Overlay | 512×512 | Vết mực trên đầu, áo, tay (Module 07) |
| HV07 | Dizzy Stars | 128×128 | Module 07 |
| HV08 | Water Drip | 128×128 | Jetpack rỉ nước khi thua |
| HV09 | Powered Glow / Burst | 512×512 | Không glow mềm kiểu 3D; dùng nét sáp |

## Luật
- Đồng bộ Combat VFX (Playful Scribble Splash, ID FX tương ứng): `docs/Combat-VFX-Spec/05`, `01`.
- Mọi VFX độc lập skeleton; không bake vào body hay equipment.
- Hình VFX là sprite tĩnh (gen AI). Particle, shader, tween chỉ là chuyển động trên sprite đó (`ARCH-UI` 7.2, `ANIM-*`). Frame count, timing, chọn particle / shader / tween là candidate cần review.
- Audit trước khi gen: `water_droplet`, `water_trail`, `water_splash`, `ink_splash`, `starburst` (UI Module 01, 02, 10) có thể Reuse.
