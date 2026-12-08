# 02 – Ink River và Ink Stain

Phụ thuộc: 00, pilot 01 đã duyệt; GDD `MAP-1` (sông bao quanh, bề rộng B53, Hero không vào, quái đi được), `SPW-5` (quái trồi lên từ sông); `docs/Art-Direction.md` mục 3, 7 (Ink River: layered sprite + shader).

## ENV-S02 Ink River (Manifest G01)
- Dòng mực tím đen bao quanh map. Mép bất quy tắc, không có đường thẳng hay hình chữ nhật hoàn hảo; cảm giác chất lỏng; gợn sóng nhẹ, giọt mực nhỏ; phân biệt rõ phần mực đặc với phần mực loang.
- Không bake toàn bộ biên map thành một ảnh. Layer: ink body, irregular edge, ripple, bubble, droplets.
- Bề rộng sông là số gameplay (B53); art không quyết. Bleed trên giấy chỉ là hình ảnh, không đổi collision.

## ENV-S03 Ink Stain (đề xuất Manifest G14)
- Vết mực thấm, loang vào giấy; nhạt hơn Ink River; mép mờ, bất quy tắc.
- Không gợi ý hố hay vật cản. Biến thể nhỏ, vừa, lớn; dùng lại trên mọi map.
- Source 256² hoặc 512², pivot giữa.

- Phân biệt Ink River với Ink Bleed, Spawn Puddle, Death Puddle, Boss Telegraph: `docs/Combat-VFX-Spec/09`.
