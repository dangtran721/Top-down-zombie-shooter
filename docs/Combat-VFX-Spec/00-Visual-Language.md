# 00 – Visual Language

Đọc một lần mỗi session.

## Style lock: Playful Scribble Splash
VFX như trẻ con vẽ bằng sáp màu, bút chì, mực trên giấy: outline đậm không đều ở nơi cần, đường viền run tay, nét sáp thấy rõ, tô không kín, motion line nguệch ngoạc, silhouette hữu cơ không hoàn hảo, ánh sáng phẳng, gần như không đổ bóng, chuyển động phóng đại vui nhộn, đọc gameplay rõ.
Không: nước bóng loáng, mô phỏng nước thật, particle vector sạch, khói thật, tia neon, bloom nặng, nổ thật, 3D, máu.
Particle nhỏ không bắt buộc outline dày; kiểm ở gameplay scale. "Playful" không phải lý do tăng số particle.

## Sáu nhóm nghĩa
| Nhóm | Nhận diện | Dùng cho | Màu chính |
| --- | --- | --- | --- |
| Water | Cyan, xanh, nét nước | Vũ khí nước, Dash, Bubble | `#70C8CA`, `#619FD3` |
| Ink | Tím đậm, vết loang bất quy tắc | Quái, boss, spawn, death | `#49334F` |
| Eraser | Beige, hồng, vụn chì | W02, W05 | hồng `#F2A0B5`, xanh `#8FB8E0`, beige theo icon W02 |
| Star | Vàng, burst vẽ tay | Star Power, nâng cấp | `#F5D45C` |
| Healing | Xanh lá, kem, dấu cộng | Hồi máu | `#A8C75B`, `#FFF4DC` |
| Warning | Đỏ cam, biên rõ | Telegraph boss | `#E56D65` |

Outline `#302630`, giấy `#FFF4DC` (khớp `docs/UI-Design.md` §2.1). Hero giữ outline nâu riêng (`docs/Hero-Art-Spec/00`).
Màu nước từng vũ khí có thể lệch nếu đã duyệt, vẫn giữ nhận diện chung. Không dùng **chỉ** màu để phân biệt nguy hiểm / có lợi: Warning có biên rõ, nét gạch / đứt; Healing có dấu cộng; Ink có hình loang.
