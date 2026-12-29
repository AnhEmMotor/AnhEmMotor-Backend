using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("IntegrationOutbox")]
[Index("Status", "LockedUntil", "Id", Name = "IX_IntegrationOutbox_Status_LockedUntil")]
[Index("Status", "NextAttemptAt", "Id", Name = "IX_IntegrationOutbox_Status_NextAttemptAt")]
public partial class IntegrationOutbox
{
    /// <summary>
    /// ID sự kiện chờ gửi.
    /// </summary>
    [Key]
    [Column("id")]
    public long Id { get; set; }

    /// <summary>
    /// Mã sự kiện dùng chung cho các lần gửi lại.
    /// </summary>
    [Column("event_id")]
    public Guid EventId { get; set; }

    /// <summary>
    /// Doanh nghiệp sở hữu dữ liệu đồng bộ.
    /// </summary>
    [Column("supplier_id")]
    public int SupplierId { get; set; }

    /// <summary>
    /// Loại đối tượng: TransportVehicle hoặc Trip.
    /// </summary>
    [Required]
    [Column("entity_type")]
    [StringLength(50)]
    [Unicode(false)]
    public string EntityType { get; set; }

    /// <summary>
    /// ID đối tượng nội bộ DV.
    /// </summary>
    [Column("entity_id")]
    public int EntityId { get; set; }

    /// <summary>
    /// Loại sự kiện đồng bộ.
    /// </summary>
    [Required]
    [Column("event_type")]
    [StringLength(30)]
    [Unicode(false)]
    public string EventType { get; set; }

    /// <summary>
    /// JSON dữ liệu tại thời điểm phát sinh sự kiện.
    /// </summary>
    [Required]
    [Column("payload")]
    public string Payload { get; set; }

    /// <summary>
    /// Phiên bản cấu trúc payload.
    /// </summary>
    [Column("payload_version")]
    public int PayloadVersion { get; set; }

    /// <summary>
    /// 0: Chờ gửi; 1: Đang xử lý; 2: Đã gửi; 3: Tạm dừng.
    /// </summary>
    [Column("status")]
    public short Status { get; set; }

    /// <summary>
    /// Số lần thử gửi.
    /// </summary>
    [Column("attempt_count")]
    public int AttemptCount { get; set; }

    /// <summary>
    /// Thời điểm được thử gửi tiếp.
    /// </summary>
    [Column("next_attempt_at")]
    [Precision(3)]
    public DateTime? NextAttemptAt { get; set; }

    /// <summary>
    /// Thời hạn giữ lượt xử lý gửi.
    /// </summary>
    [Column("locked_until")]
    [Precision(3)]
    public DateTime? LockedUntil { get; set; }

    /// <summary>
    /// Lỗi gửi gần nhất.
    /// </summary>
    [Column("last_error")]
    [StringLength(2000)]
    public string LastError { get; set; }

    /// <summary>
    /// Thời điểm tạo sự kiện (giờ Việt Nam).
    /// </summary>
    [Column("created_at")]
    [Precision(3)]
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Thời điểm bên nhận xác nhận lưu thành công.
    /// </summary>
    [Column("sent_at")]
    [Precision(3)]
    public DateTime? SentAt { get; set; }

    [ForeignKey("SupplierId")]
    [InverseProperty("IntegrationOutboxes")]
    public virtual Supplier Supplier { get; set; }
}
