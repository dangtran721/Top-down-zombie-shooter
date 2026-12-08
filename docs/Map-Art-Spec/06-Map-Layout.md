# 06 – Map visual layout

> Layout chức năng (kích thước, mật độ, footprint, Hero Start, spawn, combat space, placement) đã chuyển sang `docs/Map-Layout-Spec/` (ML01–ML08 chốt 2026-12-08). Module này chỉ còn quy tắc hình ảnh cho bố cục.

Phụ thuộc: 02–05 đã duyệt; GDD `MAP-1` (biên sông, Spawn Puddle, Boss Gate đặt tay, điểm xuất phát cố định), `MAP-2`, P34 (kích thước thử khoảng 4 × 4 khung camera, layout chưa chốt), B53; code hiện có: `MapRuntime`, `NavGrid`, vật cản placeholder (Project Status Batch 07a), prefab `Assets/01Prefaps/Map/Jungle (new)`, `Desert`; map production là Batch 07c (chờ asset).

Thiết kế theo GDD hiện hành; không tự đổi hình dạng, kích thước hay yêu cầu gameplay đã chốt. Module này chỉ làm mockup hình ảnh và quy tắc placement; tọa độ production chờ Logic (MA5).

## Jungle
- Cụm cây, đá phân bố bất quy tắc, có khoảng trống giữa các cụm.
- Trang trí tập trung nhẹ quanh vật cản; không phủ kín mặt đất bằng texture xanh đậm.
- Giữ cảm giác một bức tranh rừng trên giấy.

## Desert
- Không gian trống rộng hơn Jungle; xương rồng, đá, tàn tích làm điểm nhấn.
- Cát tô không đều, vẫn thấy giấy; vệt cát, sỏi nhỏ không gây nhiễu combat.

## Cả hai map
- Ink River bao quanh; Ink Stain loang từ mép vào nền.
- Hero Spawn, Spawn Puddle, Boss Gate lấy vị trí từ Map Layout đã duyệt; không tự đặt tọa độ production khi Logic chưa xác định.
- Không dùng asset trang trí tạo vật cản ngoài ý muốn; không tạo vùng tối hay chi tiết che telegraph.
- Không bake HUD vào ảnh map. HUD giữ nguyên v0.4: EXP trên cùng; HP và Build góc trái trên; Wave W4 giữa trên; tên và HP boss dưới Wave; Star Power S2 và Basic Skill D1 góc phải trên. Sông mực có thể hiện ở mọi mép camera nên không đặt panel đặc ở mép.
