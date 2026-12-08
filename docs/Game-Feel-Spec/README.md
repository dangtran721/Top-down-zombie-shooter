# Game Feel Spec – INK PANIC!

Phiên bản: v0.1 (user giao 2026-12-08) · Direction: **Bouncy & Punchy Scribble**. Tài liệu điều phối presentation; không thay các spec chuyên biệt, chỉ trỏ tới:
`docs/Hero-Art-Spec/` (rig, animation state, VFX Hero), `docs/Combat-VFX-Spec/` (VFX, M1 + M2, M3), `docs/Enemy-Art-Spec/`, `docs/Pickup-Art-Spec/`, `docs/Art-Direction.md`, `docs/UI-Design.md`, `docs/UI-Contract.md`, GDD, TDD (`7-UI`, `5-BURST`, `6-ANIM-BACKEND`, `6-ANIM-LOD`, `6-CULL`, `7-QUALITY`), `docs/Spine-Standard.md` (Draft).
Trạng thái: **Active** – Game Feel Pilot (đặc tả, chưa triển khai, chưa playtest).

## Đã chốt (user): GF01–GF07
GF01 Bouncy & Punchy · GF02 input tức thời, quán tính chỉ ở hình · GF03 camera shake chọn lọc · GF04 local visual hitstop chọn lọc · GF05 dùng Ink Melt / Erase Away đã có (M1 + M2, M3) · GF06 Dash nước biểu cảm · GF07 feedback stacking có giới hạn và ưu tiên.

## Phạm vi
- Gameplay quyết hành động, vị trí, damage, collision, targeting, cooldown, state, chết, progression. Presentation (animation, deform, VFX, camera, audio, UI) chỉ đọc kết quả.
- Không sửa GDD, Base, Memory, code; không build; không tự tạo FeedbackManager, không đổi EventBus hay time domain. Cấu trúc implementation thuộc session Technical Design.
- Mọi số thời gian, biên độ là **Provisional** tới khi playtest. Phân biệt Confirmed / Proposed / Provisional / Pending / Playtested (`11-Tuning-Sheet.md`).

## Quy trình agent
Đọc README và `00` một lần mỗi session; chỉ đọc module được giao. Mỗi batch: audit presentation hiện có → feedback cần có → phân loại → asset dùng lại → tuning candidate → acceptance → dừng chờ duyệt.

## Module
| Module | Nội dung | Pilot |
| --- | --- | --- |
| 00 | Direction, GF01–GF07, nguyên tắc | – |
| 01 | Movement Feel | **Có** |
| 02 | Main Weapon Feel (recoil) | **Có** |
| 03 | Sub Weapon Feel W01–W06 | Sau pilot |
| 04 | Enemy Hit Feel, Local Hitstop | **Có** (Normal hit) |
| 05 | Destruction Feel | **Có** (M1 + M2) |
| 06 | Dash Feel | **Có** |
| 07 | Power & Progression Feel | Sau pilot |
| 08 | Camera & Screen Feedback | Sau pilot (chỉ giới hạn) |
| 09 | Feedback Orchestration (L1–L5, P0–P4, stacking) | Tham chiếu |
| 10 | Performance & Quality | Tham chiếu |
| 11 | Tuning Sheet | Pilot có số Provisional |
| 12 | Playtest Checklist | Acceptance pilot |

## Dependency và mâu thuẫn
| Mã | Vấn đề | Xử lý |
| --- | --- | --- |
| GFC1 | Pause, Level Up, Game Over dừng bằng `Time.timeScale = 0` (TDD `7-UI`) | Feedback world dùng scaled time nên tự dừng; feedback UI trong popup cần unscaled time. Local hitstop **không** dùng `timeScale` → cần lớp view per-object (TDD `6-ANIM-BACKEND`, Batch 11): Pending technical |
| GFC2 | Hook `k_EnemyHit`, `k_EnemyDied`, `k_WeaponFired`, `k_PlayerDashed`, `k_PlayerDamaged` đều "Kế hoạch" (UI-Contract §7) | Pilot cần các hook này; bàn giao Gameplay |
| GFC3 | Chưa có Audio Specification | Audio là dependency Pending; ghi "audio cue" chứ không đặt âm thanh |
| GFC4 | Chưa có ngưỡng Low HP (GDD, Contract) | Không tự đặt; Low HP cue Pending |
| GFC5 | Camera là Cinemachine nhìn trước theo chuột (`CameraTarget`); ngắm tính bằng `Camera.main.ScreenToWorldPoint` | Shake làm dịch camera sẽ làm lệch tâm ngắm → shake phải không ảnh hưởng phép tính ngắm: Pending technical trước khi bật shake |
| GFC6 | Hero hiện là `Animator` frame-by-frame; rig Spine chưa có (Hero spec 08) | Pilot movement / dash đặc tả theo rig; thử sớm trên `Animator` hiện có chỉ khi Technical session đồng ý |
| GFC7 | Không có "Weapon-Art-Spec" trong repo (Combat VFX CV1) | Trỏ UI Module 10 và Art-Direction §5 |
| GFC8 | M3 cần nguồn kết liễu (Combat VFX CV3) | Chưa có thì dùng M1 + M2 |
