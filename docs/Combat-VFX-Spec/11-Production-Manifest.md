# 11 – Production Manifest (Combat VFX)

ID cha ở `docs/Asset-Manifest.md` (A12, A13, G05, G09, G11–G13); ánh xạ FX ở `01`. Ảnh gen ngoài repo: `~/Personal/INK-PANIC-Art/VFX/`; đã cắt: `~/Personal/INK-PANIC-Art/_cut/VFX/`.

## Quyết định
| Ngày | Quyết định | Nguồn |
| --- | --- | --- |
| 2026-12-08 | Playful Scribble Splash; Death M1 + M2 mặc định, M3 cho W02 / W05 | User chốt |

## Theo dõi
| ID | File | Trạng thái | Duyệt | Ghi chú |
| --- | --- | --- | --- | --- |
| FX-W02 | `_cut/Module02/water_splash.png` | Reuse | Pilot | |
| FX-I02 | `_cut/Module02/ink_splash.png` | Reuse | Pilot | |
| FX-E01 | `_cut/Module10/eraser_crumbs.png` | Reuse | Pilot | |
| FX-S02 | `_cut/Module09/starburst.png` | Reuse (nguồn ~350 px) | Pilot | Prompt gen bản nét hơn ở `01` nếu cần |
| FX-I01, FX-I03, FX-M02, W03 zone | batch VFX-A (`07`) | Prompt xong, chưa gen | | |
| FX-I05, FX-E04 | batch VFX-B (`07`) | Prompt xong, chưa gen | | Mask grayscale; nếu AI gen hỏng, đề xuất bake bằng code (cần duyệt) |
| Còn lại | | Chờ duyệt pilot | | Xem `01` |

## Verification
- [ ] Bốn nhận diện Water / Ink / Eraser / Star đứng cạnh nhau ở gameplay scale vẫn cùng một style.
- [ ] Hit không bị nhầm với Death; Death Puddle khác Spawn Puddle, Ink River.
- [ ] Telegraph đọc được khi VFX dày; Quality Low không mất telegraph.
- [ ] Không máu, không neon, không bloom nặng.
