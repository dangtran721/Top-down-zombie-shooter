# 01 – Map Scale & Coordinates (Provisional)

| Mục | Giá trị | Nguồn |
| --- | --- | --- |
| Reference camera | Cinemachine trong map prefab, orthographic size 3,419327 | `Jungle (new).prefab`, `Desert.prefab` |
| Reference aspect | 16:9 (1920×1080, khớp UI reference) | `docs/UI-Design.md` §3 |
| Viewport | Cao 6,84 u (2 × ortho), rộng 12,16 u | Tính |
| Map outer bounds | 4 × 4 viewport = 48,63 × 27,35 u | ML03, README MLC3 |
| Ink River band | 2,5 u bên trong biên ngoài (Hero clamp) | B53, `_offScreenDistance` |
| Playable boundary | 43,63 × 22,35 u = 975 u² | Tính |
| World origin | Tâm map (0, 0); +X phải, +Y lên | Đề xuất |
| Navigation bounds | = outer bounds, ô `NavGrid` 1 u (quái đi được trong sông) | TDD `6-NAV` |
| Camera bounds | Camera theo Hero; ở mép thấy sông (`MAP-1`); không đổi kiến trúc | – |

- Nguồn bounds hiện tại là `SpriteRenderer.bounds` của sprite nền (`PlayerController._spriteBG`); map mới phải có sprite nền (hoặc bounds tương đương) đúng kích thước outer bounds.
- Tọa độ blueprint ghi theo world unit (origin giữa map); tọa độ chuẩn hóa: `u = (x + 24,32) / 48,63`, `v = (y + 13,68) / 27,35`.
- Đổi ortho size hay aspect thì tính lại toàn bộ (công thức trên); không suy viewport vuông.
