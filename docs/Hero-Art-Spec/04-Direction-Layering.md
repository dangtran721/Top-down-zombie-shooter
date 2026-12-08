# 04 – Direction & Layering

Cần: `00-Character-Lock.md`, Module 01–03. Trạng thái: chờ 02, 03.

## Hướng nhìn
- Camera top-down 2D hiện hành.
- Reference chỉ có 3/4 phải (README HA4). Candidate: Front, Three-quarter / Side, Back, Mirrored (lật 3/4 phải thành 3/4 trái).
- Chưa mặc định 4 hay 8 hướng. Làm **direction pilot** trước: gen H00 ở Front và Back cùng scale với 3/4, user duyệt hình suy ra; rồi mới quyết số hướng production (ghi quyết định vào `09-Production-Manifest.md`; quyết định ảnh hưởng kỹ thuật thì đưa TDD qua session kỹ thuật).
- Lật gương: mũ có vành nhô phía trước nên lật được; kiểm lại hướng súng và tay cầm khi lật.

## Layer candidate (hướng 3/4)
1 Ground Shadow · 2 Rear Equipment (jetpack) · 3 Far Leg · 4 Far Arm · 5 Torso · 6 Near Leg · 7 Head · 8 Eyes · 9 Hat · 10 Near Arm · 11 Water Gun · 12 Grip Hand · 13 State Overlay (ink stain, hit flash).

Draw order đổi theo hướng: hướng Back thì jetpack lên trên torso, mắt ẩn; súng có thể ra sau thân khi ngắm lên. Không dùng một thứ tự cố định nếu gây che sai; ghi bảng thứ tự cho từng hướng khi pilot.

## Pivot
World pivot: điểm chạm đất dưới chân Hero (Art-Direction §4). Ground Shadow đặt tại pivot.
