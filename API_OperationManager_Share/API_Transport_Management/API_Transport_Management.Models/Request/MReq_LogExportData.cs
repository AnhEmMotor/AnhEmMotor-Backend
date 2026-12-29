using API_Transport_Management.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Dữ liệu LogExportData.</summary>
    public class MReq_LogExportData
    {
        /// <summary>
        /// 0: Thống kê khảo sát; 1: Thống kê nông hộ; 2: Dữ liệu địa chính; 3: Export data;
        /// </summary>
        public short Type { get; set; }

        [StringLength(150, ErrorMessage = "Ghi chú không được vượt quá {1} ký tự")]
        public string Remark { get; set; }

        public int CreatedBy { get; set; }
    }

    /// <summary>Dữ liệu LogExportData.</summary>
    public class MReq_LogExportDataPaging : PagingRequestBase
    {
        public int? Type { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? FDate { get; set; }

        public DateTime? TDate { get; set; }

        public bool Desc { get; set; }

        public string Column { get; set; }
    }
}
