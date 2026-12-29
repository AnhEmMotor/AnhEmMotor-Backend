namespace API_Transport_Management.Models.Enums.BusinessEnum
{
    /// <summary>Loại chi phí chứng từ theo bảng mã đã chốt.</summary>
    public enum EN_TripExpenseDocument_ExpenseType : byte
    {
        /// <summary>Nhiên liệu xăng dầu.</summary>
        Fuel = 0,

        /// <summary>Vé cầu đường/BOT.</summary>
        Toll = 1,

        /// <summary>Phí bến bãi/gửi xe.</summary>
        Parking = 2,

        /// <summary>Sửa chữa.</summary>
        Repair = 3,

        /// <summary>Phí lưu đêm/ăn uống.</summary>
        OvernightAndMeals = 4,

        /// <summary>Chi phí khác.</summary>
        Other = 5
    }
}

