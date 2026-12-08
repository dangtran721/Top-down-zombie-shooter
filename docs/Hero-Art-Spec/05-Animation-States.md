# 05 – Animation States

Cần: `00-Character-Lock.md`, Module 04. Trạng thái: chờ 04.
Cách đặc tả và chọn phương pháp theo Base Animation Design v0.1 (`ANIM-MOTION-REQ`, `ANIM-SELECT`, `ANIM-SPEC-TEMPLATE`; Draft). Backend theo TDD `6-ANIM-BACKEND`: gameplay chỉ báo trạng thái qua lớp view, không gọi thẳng API Spine hay `Animator`.

## Catalog
| State | Hướng hình ảnh | Ghi chú |
| --- | --- | --- |
| Idle | Thở nhẹ, chuyển động nhỏ | Loop |
| Run | Chạy nhanh, tay chân ngắn vung vui nhộn | Loop; thân dưới |
| Aim | Súng hướng theo chuột | Thân trên / súng xoay; độc lập hướng chạy |
| Shoot | Recoil nhỏ, muzzle splash (VFX riêng, Module 06) | Chồng lên Aim |
| Dash | Nghiêng theo hướng lao, jetpack phụt nước (HV01) | Tia nước ngược hướng dash, không theo hướng ngắm |
| Hit | Co người, mắt đau (H05), phản ứng ngắn | |
| Powered | Súng lớn hơn (`STP-2`), hiệu ứng sức mạnh (HV09) | Chỉ hình |
| Defeat | Ngồi bệt, mắt xoáy, mực lấm lem | Module 07 |
| Menu Idle | Tư thế tự tin, vui nhộn, có súng và jetpack | Main Menu HeroStage |

## Luật
- Run và Aim / Shoot chạy đồng thời: tách thân dưới và thao tác vũ khí (track / layer riêng) khi rig cho phép. Không gen sprite sheet cho từng tổ hợp Run + Aim + Shoot.
- Animation chỉ phản ánh gameplay state; không quyết định thời lượng ảnh hưởng gameplay (Game Over không chờ animation, `FLW-3`).
- Frame count, timing là candidate cần review; ghi theo `ANIM-SPEC-TEMPLATE` khi pilot.
- Cảm giác di chuyển, recoil, dash (lean, nhún, stretch, afterimage; số Provisional): `docs/Game-Feel-Spec/01`, `02`, `06`.
