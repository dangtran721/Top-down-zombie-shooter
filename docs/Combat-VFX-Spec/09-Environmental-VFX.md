# 09 – Environmental VFX

Nguồn chính: `docs/Map-Art-Spec/02-Ink-River.md`, `03-Spawn-Boss-Gate.md`; Emerging ở `docs/Enemy-Art-Spec/06` (G11). Module này chỉ giữ ranh giới nghĩa giữa các hiệu ứng mực; không chép catalog.

| Hiệu ứng | Chức năng | Phân biệt bằng |
| --- | --- | --- |
| Ink River ripple, bọt | Biên map (GDD `MAP-1`) | Dải liên tục ở mép map, sóng chuyển động đều |
| Ink Bleed | Vết loang trên giấy, chỉ hình | Tĩnh, mờ, không chuyển động |
| Spawn Puddle | Nơi quái trồi lên (`SPW-5`, `SPW-6`) | Vũng cố định có gợn idle; trồi lên có splash mực G11 |
| Death Puddle (FX-I03) | Vết quái chết tạm thời | Xuất hiện tại chỗ quái chết rồi nhạt dần, không gợn |
| Boss Gate Warning | Cảnh báo boss sắp ra (`SPW-7`) | Swirl + viền nguy hiểm theo `BossGateWarning` |
| Boss Telegraph | Cảnh báo đòn (`08`) | Biên đỏ cam rõ, hình học |
| Giọt mực môi trường | Trang trí | Nhỏ, thưa |

Không dùng cùng một cách trình bày cho hai chức năng khác nhau; không thêm hazard từ hiệu ứng hình ảnh.
