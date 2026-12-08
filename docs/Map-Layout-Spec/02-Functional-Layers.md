# 02 – Functional Layers

Phân loại chức năng, **không** phải Sorting Layer, Physics Layer hay hierarchy prefab đã chốt. Nhóm gameplay theo GDD `MAP-3`; asset thuộc nhóm nào do layout quyết (P57), không suy từ hình.

| Lớp | Nội dung | Cản? | Asset (Map-Art-Spec) |
| --- | --- | --- | --- |
| L01 Ground | Giấy nền, cỏ / cát, biến thiên màu, texture | Không | ENV-S01, J01–J03, D01–D03 |
| L02 Ink River | Thân mực, mép bất quy tắc, biên cố định | Hero không vào; quái đi được (`MAP-1`) | ENV-S02 (`02`) |
| L03 Ink Stain | Mực loang trang trí, đi qua được, không hiệu ứng | Không | ENV-S03 |
| L04 Decoration | Cỏ, hoa, lá, sỏi, cỏ khô, xương, vệt cát | Không | J07, J10, J14–J18; D tương ứng |
| L05 Obstacle | Cây, đá lớn, xương rồng, tàn tích đã duyệt | Có (`NAV-1`, `NAV-2`); footprint rõ | J04–J06, J08, J09, J11–J13; D tương ứng |
| L06 Spawn & Boss Gate | Spawn Puddle, đoạn sông spawn, Boss Gate, cảnh báo | Không (`MAP-3`) | ENV-S04, ENV-S05 |
| L07 Gameplay objects | Hero, quái, boss, pickup, projectile, VFX gameplay | Theo gameplay | Hero / Enemy / Pickup / Combat VFX spec |

Không mặc định sprite môi trường nào cũng có collider.
