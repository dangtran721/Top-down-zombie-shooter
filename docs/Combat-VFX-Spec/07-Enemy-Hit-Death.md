# 07 – Enemy Hit & Death

Cần: `00`, `01`; `docs/Enemy-Art-Spec/06` (G05, G11, G13, bóng, HP world); GDD `ENM`, `ITM-1`. Trạng thái: chờ duyệt Style Pilot. Áp cho Normal, Heavy, Phasing, Boss.

## Hit (quái còn sống)
- Nước: splash nhỏ (FX-W02 thu nhỏ) + vài đốm mực (FX-I01). Tẩy: vụn tẩy nhỏ (FX-E01) + vệt chà ngắn (FX-E03), dấu xóa cục bộ.
- Không dissolve cả thân, không phát Death VFX, không làm mất silhouette. Hit flash, squash, knockback, timing chờ Game Feel spec sau.
- Hook: `k_EnemyHit` (Kế hoạch, README CV4).

## Default Death M1 + M2 (đã chốt)
Gameplay xác nhận chết → vài giọt mực bắn ra (FX-I01) → thân co xuống, tan thành mực (FX-I05 melt mask + scale / deform) → vết mực trên giấy (FX-I03 Death Puddle) → nhạt dần, biến mất (tween).
- Vui, hữu cơ, nét sáp; không máu, không xác, không kinh dị. Không bắt buộc sprite sheet death riêng từng quái. Boss: bản lớn hơn hoặc nhiều lớp, vẫn đọc rõ.
- Death Puddle chỉ là hình: không sát thương, không cản đường, không sinh quái; phải khác Spawn Puddle (`docs/Map-Art-Spec/03`) và Ink River (bảng ở `09`).

## Eraser Death M3 (đã chốt)
Áp khi nguồn kết liễu là W02 hoặc W05: nét chà xuất hiện (FX-E03) → thân biến mất theo erase mask bất quy tắc (FX-E04) → vài vụn tẩy rơi (FX-E01) → vụn mờ dần.
- Không instant kill, không xóa terrain / vật cản, không để lỗ vĩnh viễn trên map.
- **Dependency (README CV3):** `k_EnemyDied` chưa có nguồn kết liễu. Chưa có thì dùng M1 + M2 cho mọi quái; art không tự tạo damage attribution.

## Asset mới của module (sau pilot)
FX-I01 Ink Droplet, FX-I03 Death Puddle, FX-I05 Ink Melt Mask (grayscale), FX-E04 Erase Mask (grayscale), FX-M02 Impact Stroke. Mask grayscale opaque nếu shader yêu cầu; kiểm channel theo TDD khi Batch làm shader.
