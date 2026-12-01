# Quy chuẩn Backend API .NET

Dùng cho ASP.NET Core Web API layered; đọc mục liên quan đến task.
Các ranh giới, phê duyệt và bảo mật thao tác nằm tại [AGENTS.md](AGENTS.md).
Phiên bản .NET/EF Core, package, schema và ngoại lệ lấy từ dự án thực tế; không tự nâng cấp để khớp ví dụ cũ.
Khi code/review, đọc các mục liên quan sau khi nạp đủ `AGENTS.md` và `PROJECT_RULES.md`. Khi thiết lập context lần đầu, có thể dùng tài liệu này để đối chiếu quy chuẩn chung. Việc đọc không mở rộng phạm vi được phép thay đổi.

## 1. Kiến trúc

| Tầng | Trách nhiệm | Phụ thuộc mặc định |
|---|---|---|
| `*.WebApi` | Controller, DI/composition root, pipeline | Application, Data, Models |
| `*.Application` | Nghiệp vụ, validate critical, query, transaction, mapping | Data, Models, Utilities |
| `*.Data` | Entity scaffold và DbContext | Không reference ngược tầng trên |
| `*.Models` | DTO/Common/Enum thuần dữ liệu | Độc lập với Data/Application/Utilities |
| `*.Utilities` | Constants và helper tĩnh | Không reference ngược tầng trên |

- Controller không inject DbContext/IMapper, không LINQ/SQL hoặc mở transaction.
- Service inject trực tiếp DbContext và các dependency cần dùng; không thêm Repository, UnitOfWork, CQRS hoặc tầng trung gian cho task nhỏ.
- `IS_{Entity}` và `S_{Entity}` chung file `Services/S_{Entity}.cs`.
- Giữ pattern BaseService/logging nếu module đang dùng; không ép tất cả Service sang một base mới.
- Đăng ký DI theo composition root hiện có; mặc định AddScoped cho Service dùng DbContext. Không tự đổi sang scanning hoặc thay lifetime.
- DB-first: schema được cập nhật theo chỉ thị rồi scaffold; không dùng migration hoặc sửa tay generated để thay đổi schema.
- Giữ tên thư mục/namespace hiện có, kể cả `Ultilities`; không áp lỗi chính tả của dự án cũ làm tên bắt buộc cho dự án mới.

## 2. Naming và DTO

| Thành phần | Quy ước |
|---|---|
| Project | `{Solution}.{Layer}` |
| Entity | PascalCase, khớp scaffold/bảng thật |
| Controller | `{Entity}Controller.cs` |
| Service/interface | `S_{Entity}` / `IS_{Entity}`, chung file |
| Request | `MReq_{Entity}`, biến thể rõ mục đích như `MReq_{Entity}_FullParam` |
| Response | `MRes_{Entity}`, biến thể rút gọn `MRes_{Entity}_Min` khi cần |
| Enum | `EN_{Tên}`, khai rõ giá trị số |
| Options | `Config_{Tên}` |
| Model join nội bộ | `MJ_{Tên}` |
| Service ngoài/interface | `SE_{Tên}` / `ISE_{Tên}` |
| Quan hệ một/nhiều trong response | Hậu tố `Obj` / `Objs` |
| Constants | Tái sử dụng `MessageErrorConstants`, `GlobalVariable` hoặc tên hiện có |

- Class/interface/method/property dùng PascalCase; biến/tham số camelCase; hằng số theo convention hiện có.
- Giữ convention hậu tố Async của module; không đổi chữ ký cũ chỉ để đồng nhất style.
- Response envelope giữ tên field hiện có, không đổi JSON contract vì quy tắc PascalCase.
- MReq sắp nhóm Sequence → Id → Datetime → điều kiện khác; giữ field trong nhóm theo nghĩa và pattern dự án.
- Khóa ngoại, tiền, khối lượng, thời gian giữ đúng kiểu/nullable và đơn vị thật; không tự chuyển int thành long, decimal thành double hoặc ngày thành UTC.
- Dùng nullable khi cần phân biệt không truyền với 0/false; không ép về giá trị mặc định làm mất ý nghĩa filter.
- ID filter null/0 mặc định là không chọn; không áp quy tắc này cho Type/Status nếu 0 là giá trị nghiệp vụ.
- Dùng `BaseModel.History` khi DTO cần các trường đó và project đã có; FullParam không kế thừa PagingRequestBase. Request cho GetListByPaging được duyệt có thể kế thừa PagingRequestBase theo convention dự án.
- Model mới có summary ngắn giải thích mục đích; comment bổ sung cho field có đơn vị/ngữ nghĩa đặc biệt. Không comment lại từng phép gán.
- Không trả password/hash, token nội bộ hoặc secret trong DTO.
- Dùng lại DTO/helper có cùng ngữ nghĩa; không tạo lớp, enum hoặc file phiên bản mới chỉ để né sửa đúng nơi.

## 3. Controller và contract API

- Route mặc định `[Route("[controller]/[action]")]`; xác thực theo pattern dự án, giữ ngoại lệ công khai đã chốt.
- DTO/tham số đầu vào action bắt buộc khai `[FromQuery]`, kể cả POST/PUT; Controller chuyển nguyên dữ liệu cho Service. Không tự chọn body/form theo HTTP verb, cấu trúc DTO hoặc kích thước payload.
- Sắp action POST → PUT → DELETE → GET. Không đổi HTTP verb/route cũ ngoài phạm vi được duyệt.
- Create/CreateList dùng POST; Update/UpdateStatus dùng PUT; Delete/DeleteHard dùng DELETE; GetById/GetListByFullParam và GetListByPaging đã được duyệt dùng GET khi nghiệp vụ cần.
- Không sinh đủ mọi endpoint CRUD nếu chưa được yêu cầu. Hard delete chỉ có khi được chốt riêng.
- Validation nghiệp vụ ở Service; không thêm DataAnnotation/ModelState check về định dạng, độ dài hoặc dải giá trị chỉ theo mẫu cũ.
- Giữ model binding và xử lý lỗi đầu vào hiện có; không sửa pipeline toàn cục để phục vụ một API.
- API list mặc định là `GetListByFullParam`: filter tại DB, sắp xếp xác định, trả toàn bộ kết quả phù hợp; không Skip/Take, Page/Record hoặc top ngầm.
- Khi một lần GET dự kiến hoặc có số liệu cho thấy lấy nhiều dữ liệu, ví dụ trên 2.000 bản ghi sau lọc, AI chủ động đánh giá số lượng, kích thước response, bộ nhớ, độ trễ và nhu cầu sử dụng rồi đề xuất có nên phân trang. Mốc 2.000 là tham chiếu đánh giá, không tự động chuyển sang paging hoặc cắt kết quả.
- Đề xuất phải nêu căn cứ, lợi/hại và contract endpoint phân trang; chỉ sau khi User duyệt mới tạo thêm `GetListByPaging`. Giữ nguyên FullParam không paging, không tự đổi route hoặc chuyển hướng client.
- Với GetListByPaging được duyệt: chốt Page/Record, kích thước trang và metadata; lọc, sắp xếp ổn định với khóa phân biệt rồi Skip/Take tại DB. Không tải toàn bộ về RAM để phân trang; tổng số bản ghi nếu cần được tính theo cùng bộ lọc.
- Đánh giá từ source, yêu cầu và số liệu đã có; không tự truy cập DB/chạy Count hoặc benchmark môi trường thật để quyết định paging khi chưa được chỉ định.
- Nếu yêu cầu list có thể quét toàn bảng mà chưa rõ scope/khoảng dữ liệu, hỏi để chốt filter hoặc chủ đích lấy toàn bộ; việc thêm endpoint paging vẫn theo quy trình đánh giá và duyệt trên.
- Chỉ trường hợp đặc biệt mới đề xuất cách truyền khác FromQuery: nêu rõ API, lý do, cách truyền thay thế và tác động FE/contract; chờ User duyệt trước khi áp dụng, ghi ngoại lệ đúng phạm vi trong PROJECT_RULES. API cũ/receiver có ngoại lệ đã được duyệt thì giữ contract đó; nếu chưa rõ quyết định, hỏi trước khi đổi.

## 4. Response, trạng thái và null

- Tái sử dụng `ResponseData<T>`: result, time, dataDescription, data, data2nd, error theo shape thực tế; không tạo envelope song song.
- `result=1` thành công; `0` lỗi nghiệp vụ; `-1` exception. Set rõ result khi thành công.
- Trong Service, lỗi nghiệp vụ phải gán tường minh `res.result = 0`, `res.error.code`, `res.error.message`, sau đó `return res`. Lỗi từ helper như `CheckAccess` cũng phải gán các field này vào `res`, với `result` theo loại lỗi; không trả trực tiếp `ErrorResponseBase` bằng implicit conversion như `return denied` hoặc `return accessError`. Tham khảo code cũ không được dùng để bỏ qua quy chuẩn hiện hành.
- error.code mặc định theo hệ thống: thành công 200/201, lỗi nghiệp vụ 400, exception 500; đây là mã trong envelope.
- Action trả `Ok(res)` cho kết quả Service. Không đổi cơ chế HTTP của Auth/model binding/middleware ngoài task.
- data đúng DTO; data2nd chỉ chứa metadata đã định nghĩa, không tự thêm totalRecords cho FullParam nếu contract không cần.
- Danh mục dùng quy ước active=1/inactive=0/deleted=-1 khi đúng mô hình dự án; query mặc định loại xóa mềm nếu entity có cơ chế này.
- Trạng thái quy trình nghiệp vụ lấy từ enum/quyết định riêng; không ép 0/1/-1 lên mọi bảng.
- Xóa mềm giữ lịch sử/FK theo nghiệp vụ; hard delete không phải cách thay thế khi soft delete bị chặn.
- Sau FirstOrDefault/SingleOrDefault/Find trả object phải xử lý null trước khi sử dụng. Không thêm query Any chỉ để kiểm tồn tại rồi lại đọc cùng bản ghi.
- Danh sách nền rỗng phải được xử lý theo nghiệp vụ trước khi tính toán. GET danh sách rỗng có thể là kết quả thành công hợp lệ.

## 5. Service và validate critical

Luồng nên đọc được theo thứ tự: nhận/chuẩn hóa cần thiết → kiểm scope/quyền và điều kiện nghiệp vụ → query theo tập → cập nhật → lưu → lấy response.

- Giữ logic trong đúng hàm được giao; dùng early return, tên biến rõ nghĩa và các khối xử lý ngắn.
- Hạn chế private/helper. Chỉ đề xuất helper nếu có tái sử dụng thực sự hoặc làm rõ khối phức tạp; không bắt tạo một hàm phân tầng chung cho mọi Service.
- Chuẩn hóa mã/chuỗi khi contract yêu cầu: Trim, chuẩn hoa theo convention; không tự sửa dữ liệu có phân biệt hoa thường.
- Validate critical gồm quyền/scope, bản ghi đích hợp lệ để thao tác, chuyển trạng thái được phép, ràng buộc duy nhất thực sự, bảo toàn chi tiết và điều kiện tính toán/lịch/tồn kho đã chốt.
- Không thêm validate định dạng, độ dài, FK tồn tại đơn thuần, dải status/sequence status hoặc JSON hợp lệ. Không bắt JsonException riêng chỉ để thêm nhánh validate định dạng.
- Kiểm quyền sở hữu/phân tầng của tham chiếu là kiểm nghiệp vụ, vẫn giữ khi cần; khác với kiểm FK tồn tại đơn thuần.
- Không dùng việc FE chọn từ dropdown làm lý do gỡ scope/quyền. Các phần tin FE phải được chốt cụ thể tại dự án.
- Nếu nghiệp vụ cần danh sách không rỗng hoặc khóa không trùng, kiểm đúng điều kiện đó; không áp dụng check trùng mã cho entity không có yêu cầu unique.
- Khi query để sửa, giữ tracking hoặc dùng cập nhật theo điều kiện theo pattern đã có; không áp AsNoTracking cho entity cần thay đổi rồi quên attach.
- Sau ghi, tái sử dụng GetById/projection phù hợp để trả đúng response; nếu GetById trả lỗi thì không gán thành công mù quáng.
- Không dùng mapper để ghi đè trường quyền, audit hoặc field bất biến do FE không được phép sửa.

## 6. Phạm vi dữ liệu và quyền

- Xác định cơ chế quyền và phạm vi dữ liệu thật trong source/quyết định dự án; không mặc định dự án có phân tầng tenant hoặc helper query chung.
- Supplier/Company/Farm/BusinessUnit chỉ là các khả năng; không mặc định dự án nào cũng có SupplierId hoặc quyền ADM.
- Nếu có phân tầng, áp dụng điều kiện đã chốt cho đọc và ghi, kể cả tìm theo ID; các entity liên quan phải đáp ứng ràng buộc sở hữu khi nghiệp vụ yêu cầu.
- Không coi ID hợp lệ hoặc FK tồn tại là đã bảo đảm quyền truy cập.
- Điều kiện trạng thái entity/cha, quyền bỏ qua giới hạn và cách đọc lịch sử theo contract dự án; không tự thêm hoặc gỡ điều kiện.
- Tái sử dụng cách kiểm quyền/lọc dữ liệu hiện có. Tên, chữ ký và nhu cầu tạo helper là quyết định riêng của dự án, không phải convention của base.
- Không tự thêm phân quyền chức năng, quan hệ quản lý hoặc ngày hiệu lực của tài khoản nếu nghiệp vụ dự án chưa yêu cầu.

## 7. EF Core, mapping và dữ liệu lớn

- Truy vấn chỉ đọc dùng AsNoTracking; xây Where/Join/Select trên IQueryable trước khi ToListAsync.
- Filter theo scope, khoảng thời gian rồi điều kiện nghiệp vụ; chỉ lấy cột cần cho response/tính toán.
- Ưu tiên `ProjectTo<MRes_...>(_mapper.ConfigurationProvider)` khi mapping phù hợp và dịch được xuống DB; filter/sort ở query nguồn trước projection.
- Query nhiều quan hệ hoặc tổng hợp phức tạp dùng query syntax và projection DTO trực tiếp. Không Include cả graph rồi map trong RAM chỉ để lấy vài field.
- Mapping đặt tại profile hiện có; cấu hình CreateMap mới bổ sung ReverseMap theo convention base. Không dùng map ngược để cho FE ghi trường ngoài quyền.
- Không sửa map dùng chung hoặc shape JSON khi chưa kiểm reference chịu ảnh hưởng.
- Gom khóa Distinct → query theo tập → Dictionary/Lookup → tra cứu trong vòng lặp. Không query DB, lazy-load navigation hoặc SaveChanges theo từng phần tử.
- Không quét lại toàn danh sách trong mỗi vòng lặp nếu có thể tạo Dictionary/Lookup một lần.
- Batch lớn phải xem xét kích thước query/khóa/memory; chia lô theo phương án được chốt khi cần, không cố ép mọi quy mô vào một truy vấn khổng lồ.
- Không chạy truy vấn đồng thời trên cùng một DbContext để rút ngắn thời gian.
- LINQ/EF Core là mặc định. Stored procedure/raw SQL chỉ dùng khi có lý do theo task; tham số hóa, không nối SQL từ input.
- Không tạo index/constraint/trigger hoặc đổi schema chỉ vì dự đoán hiệu năng.
- Filter ngày thường dùng DateOnly: đầu kỳ bao gồm, cuối kỳ bao gồm hết ngày theo contract; có thể dùng mốc đầu ngày kế tiếp loại trừ, xử lý giới hạn ngày khi cần.
- Thời điểm nghiệp vụ dùng DateTime/DateTimeOffset theo dự án; không tự suy múi giờ, đơn vị hoặc quy tắc làm tròn.

## 8. Batch, ID và transaction

- Request CreateList/UpdateList/import mặc định dùng DTO chứa JsonData và ngữ cảnh cần thiết; không tự thêm UserId nếu actor đã lấy từ JWT.
- Service deserialize bằng thư viện hiện có, ví dụ `JsonConvert.DeserializeObject<List<T>>(request.JsonData) ?? []`; collection expression chỉ dùng khi phiên bản C# hỗ trợ.
- Không thêm kiểm JSON hợp lệ riêng; sau deserialize, xử lý danh sách rỗng theo yêu cầu nghiệp vụ.
- Chuẩn hóa một lần; khi có khóa unique, kiểm trùng nội bộ và trùng DB theo tập trước ghi. Update loại chính bản ghi đang sửa khỏi kiểm trùng.
- Đối chiếu đầy đủ bản ghi đích/chi tiết khi nghiệp vụ yêu cầu; không âm thầm bỏ qua ID không được phép sửa rồi báo cả lô thành công.
- Gom tập thêm/sửa/xóa; AddRange/UpdateRange hoặc tracking phù hợp. Mặc định một SaveChangesAsync mỗi batch; không lưu bên trong vòng lặp.
- IDENTITY/generated key để DB sinh. Chỉ dùng Max(Id)+1 hoặc lấy ID lớn nhất một lần rồi tăng trong RAM nếu bảng thật sự cấp ID thủ công.
- ID thủ công cần cơ chế đồng thời đã chốt của dự án; không đổi schema hoặc thêm khóa để tự giải quyết ngoài task.
- Ghi đơn bảng thông thường không cần transaction tường minh. Ghi nhiều bảng/master-detail cần transaction, using/await using và rollback khi lỗi.
- Ưu tiên graph quan hệ để lưu cùng đợt. Chỉ có nhiều SaveChanges khi có phụ thuộc khóa/thứ tự ghi hoặc contract được duyệt; giữ chúng trong cùng transaction.
- Lấy response trước commit nếu transaction cần bảo đảm rollback khi bước lấy response thất bại.
- Mặc định chỉ gửi mail/SMS hoặc gọi API bên ngoài sau khi ghi DB thành công; nếu có transaction tường minh thì phải đợi commit. Trường hợp nghiệp vụ yêu cầu thứ tự khác phải được User duyệt và mô tả rõ cách xử lý khi lỗi. Giữ ngoại lệ đã chốt tại `PROJECT_RULES.md` và contract liên quan; không yêu cầu duyệt lại cùng quyết định.
- Transaction không tự bảo đảm chống mọi request đồng thời. Cơ chế khóa, concurrency, retry, constraint hoặc giới hạn được chấp nhận phải theo quyết định dự án.

## 9. Exception, audit và bảo mật

- Xử lý lỗi theo pattern Service hiện có: try/catch cục bộ hoặc helper BaseService đã được dùng. Không tự thay bằng middleware toàn cục.
- Lỗi nghiệp vụ và lỗi từ helper: gán tường minh vào `res` rồi `return res` theo mục 4. Exception: result=-1, error.code=500 và message theo format hiện có.
- Giữ format lỗi hiện có, ví dụ `$"Exception: {ex.Message}\r\n{ex.InnerException?.Message}"`, nhưng không để secret/tham số nhạy cảm lọt vào response hoặc log, kể cả từ nội dung exception.
- Dùng MessageErrorConstants khi đã có; không tạo message hoặc hằng số trùng ngữ nghĩa.
- Audit thao tác có xác thực lấy từ identity/JWT và thời gian server; không tin CreatedBy/UpdatedBy/ApprovedBy FE gửi. Giữ audit tạo khi update.
- Với đăng ký/public/webhook không JWT, dùng actor/cơ chế server đã xác nhận; không mặc định gán 0 hoặc thêm yêu cầu JWT vào luồng công khai. Thời gian audit theo cơ chế thời gian đã chốt của dự án.
- Tái sử dụng Auth/JWT/password hashing/logging/helper hiện có; không tự viết lại trong Service feature.
- Không thay chính sách quyền dự án để giống module tham khảo. Ngoại lệ quyền và các endpoint nền khai báo trong PROJECT_RULES.
- Chỉ đọc cấu hình/truy cập DB theo ranh giới AGENTS; mô tả cách dùng IConfiguration/Options trong code không phải quyền mở file secret.

## 10. Tạo module và kiểm tra

1. Chốt yêu cầu, scope, bộ trạng thái, contract, schema/scaffold và cách sinh khóa liên quan.
2. Xem pattern cùng loại nếu cần; xác định file/tác động, chỉ trình duyệt phần chưa được phép rồi thực hiện trong phạm vi đã duyệt.
3. Thêm đúng DTO, Service/interface, Controller, mapping/DI/constants nếu cần; không tạo endpoint thừa.
4. Đối chiếu response/nullable, quyền, query theo tập, transaction và khả năng dịch projection.
5. Build project/solution phù hợp và kiểm tra theo [TESTING.md](TESTING.md); không khởi chạy kết nối môi trường thật khi chưa được chỉ định.
6. Rà diff/UTF-8; cập nhật contract/nghiệp vụ/nhật ký đúng dự án và bàn giao theo AGENTS.

Chỉ đổi tài liệu: kiểm nội dung, liên kết, tính nhất quán và encoding; không chạy build/test nghiệp vụ không liên quan.
