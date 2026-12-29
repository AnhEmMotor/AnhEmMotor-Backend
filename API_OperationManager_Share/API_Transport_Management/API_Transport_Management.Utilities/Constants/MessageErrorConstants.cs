namespace API_Transport_Management.Utilities.Constants
{
    public class MessageErrorConstants
    {
        // FAILED
        public const string DO_NOT_FIND_DATA = "Không tìm thấy dữ liệu!";
        public const string REQUEST_DATA_INVALID = "Dữ liệu đầu vào không hợp lệ!";
        public const string DATA_ALREADY_EXISTS = "Dữ liệu đã tồn tại!";
        public const string ACCESS_DENIED = "Không có quyền thao tác!";
        public const string EXCEPTION_DO_NOT_CREATE = "Xảy ra lỗi trong quá trình thêm dữ liệu!";
        public const string EXCEPTION_DO_NOT_UPDATE = "Xảy ra lỗi trong quá trình cập nhật dữ liệu!";
        public const string EXCEPTION_DO_NOT_DELETE = "Xảy ra lỗi trong quá trình xóa dữ liệu!";
        public const string EXCEPTION_DO_NOT_ACCESS_DATA = "Xảy ra lỗi trong quá trình truy cập dữ liệu. Thử lại sau!";

        //
        public const string CODE_ALREADY_EXIST = "Code đã tồn tại!";
        public const string NAME_ALREADY_EXIST = "Tên đã tồn tại!";
        public const string SHORTNAME_ALREADY_EXIST = "Tên rút gọn đã tồn tại!";
        public const string DO_NOT_FIND_VEHICLE_CATEGORY = "Không tìm thấy phân loại phương tiện";
        public const string DO_NOT_FIND_HUB_LOCATION = "Không tìm thấy điểm trạm";
        //

        // SUCCESS
        public const string CREATE_SUCCESS = "Thêm dữ liệu thành công!";
        public const string UPDATE_SUCCESS = "Cập nhật dữ liệu thành công!";
        public const string DELETE_SUCCESS = "Xóa dữ liệu thành công!";
    }
}
