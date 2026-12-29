using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("TransportVehicleTrip")]
[Index("BusinessUnitId", Name = "IX_TransportVehicleTrip_BusinessUnitId")]
public partial class TransportVehicleTrip
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Trip được xe thực hiện.
    /// </summary>
    [Column("trip_id")]
    public int TripId { get; set; }

    /// <summary>
    /// Xe được phân công vào Trip.
    /// </summary>
    [Column("transport_vehicle_id")]
    public int TransportVehicleId { get; set; }

    /// <summary>
    /// Tài xế thực tế của phân công xe.
    /// </summary>
    [Column("driver_id")]
    public int DriverId { get; set; }

    /// <summary>
    /// Thời điểm xe bắt đầu chuyến.
    /// </summary>
    [Column("started_at", TypeName = "datetime")]
    public DateTime? StartedAt { get; set; }

    /// <summary>
    /// Thời điểm xe kết thúc chuyến.
    /// </summary>
    [Column("ended_at", TypeName = "datetime")]
    public DateTime? EndedAt { get; set; }

    /// <summary>
    /// Chỉ số công tơ mét khi bắt đầu (km nguyên).
    /// </summary>
    [Column("start_odo")]
    public int? StartOdo { get; set; }

    /// <summary>
    /// Chỉ số công tơ mét khi kết thúc (km nguyên).
    /// </summary>
    [Column("end_odo")]
    public int? EndOdo { get; set; }

    /// <summary>
    /// 0: Hủy phân công; 1: Còn hiệu lực.
    /// </summary>
    [Column("status")]
    public short Status { get; set; }

    /// <summary>
    /// Đơn vị chủ xe tại thời điểm tạo phân công Trip (BusinessUnit.id), là đơn vị chịu chi phí của phân công. Giữ nguyên khi xe được bàn giao; không lấy đơn vị điều chuyến hoặc đơn vị mượn xe. NULL: chưa có dữ liệu lịch sử được xác nhận; không tự suy từ chủ xe hiện tại.
    /// </summary>
    [Column("business_unit_id")]
    public int? BusinessUnitId { get; set; }

    [ForeignKey("BusinessUnitId")]
    [InverseProperty("TransportVehicleTrips")]
    public virtual BusinessUnit BusinessUnit { get; set; }

    [ForeignKey("DriverId")]
    [InverseProperty("TransportVehicleTrips")]
    public virtual Account Driver { get; set; }

    [InverseProperty("TransportVehicleTrip")]
    public virtual ICollection<TransportIncidentReport> TransportIncidentReports { get; set; } = new List<TransportIncidentReport>();

    [ForeignKey("TransportVehicleId")]
    [InverseProperty("TransportVehicleTrips")]
    public virtual TransportVehicle TransportVehicle { get; set; }

    [InverseProperty("TransportVehicleTrip")]
    public virtual ICollection<TransportVehicleTripExpense> TransportVehicleTripExpenses { get; set; } = new List<TransportVehicleTripExpense>();

    [InverseProperty("TransportVehicleTrip")]
    public virtual ICollection<TransportVehicleTripLocation> TransportVehicleTripLocations { get; set; } = new List<TransportVehicleTripLocation>();

    [InverseProperty("TransportVehicleTrip")]
    public virtual ICollection<TransportVehicleTripLog> TransportVehicleTripLogs { get; set; } = new List<TransportVehicleTripLog>();

    [ForeignKey("TripId")]
    [InverseProperty("TransportVehicleTrips")]
    public virtual Trip Trip { get; set; }

    [InverseProperty("TransportVehicleTrip")]
    public virtual ICollection<WeightTicket> WeightTickets { get; set; } = new List<WeightTicket>();
}
