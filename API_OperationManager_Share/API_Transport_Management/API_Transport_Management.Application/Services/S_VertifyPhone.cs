using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Enums;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using AutoMapper.QueryableExtensions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Security.Cryptography;
using static API_Transport_Management.Application.Services.SharedSystemSupport;

namespace API_Transport_Management.Application.Services
{
    public interface IS_VertifyPhone
    {
        Task<ResponseData<MRes_VertifyPhone>> Create(MReq_VertifyPhone request);
        Task<ResponseData<MRes_VertifyPhone>> Update(MReq_VertifyPhone request);
        Task<ResponseData<int>> UpdateStatus(int id, short status, int updatedBy);
        Task<ResponseData<int>> Delete(int id);
        Task<ResponseData<MRes_VertifyPhone>> GetById(int id);
        Task<ResponseData<MRes_VertifyPhone>> ResendCode(int id);
    }

    /// <summary>Quản trị mã xác minh trong Supplier; mã và thời hạn luôn do BE cấp.</summary>
    public class S_VertifyPhone : IS_VertifyPhone
    {
        private readonly IMapper _mapper;
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;
        private readonly ISendMailSMTP _sendMailSMTP;
        private readonly ISendSmsVnpt _sendSmsVnpt;

        public S_VertifyPhone(MainDbContext context, ICurrentUser actor, ISendMailSMTP mail, ISendSmsVnpt sms, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
            _currentUser = actor;
            _sendMailSMTP = mail;
            _sendSmsVnpt = sms;
        }

        private IQueryable<VertifyPhone> Scoped() => _context.VertifyPhones.Where(x => _context.Accounts.Any(a => a.Id == x.ActiveId && a.SupplierId == _currentUser.SupplierId));

        public async Task<ResponseData<MRes_VertifyPhone>> Create(MReq_VertifyPhone request)
        {
            var res = new ResponseData<MRes_VertifyPhone>();
            try
            {
                res = await Issue(request, false);
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<MRes_VertifyPhone>> Update(MReq_VertifyPhone request)
        {
            var res = new ResponseData<MRes_VertifyPhone>();
            try
            {
                res = await Issue(request, true);
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<MRes_VertifyPhone>> ResendCode(int id)
        {
            var res = new ResponseData<MRes_VertifyPhone>();
            try
            {
                res = await Issue(new MReq_VertifyPhone { Id = id }, true);
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        private async Task<ResponseData<MRes_VertifyPhone>> Issue(MReq_VertifyPhone request, bool replace)
        {
            var res = new ResponseData<MRes_VertifyPhone>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                if ((request == null) || ((replace) && (request.Id <= 0)))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Dữ liệu đầu vào không hợp lệ";
                    return res;
                }

                Account account;
                VertifyPhone row;
                var code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
                EN_TypeSend channel;
                using (var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable))
                {
                    try
                    {
                        row = replace ? await Scoped()
                            .FirstOrDefaultAsync(x => x.Id == request.Id && x.Status != -1) : null;
                        if ((replace) && (row == null))
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Không tìm thấy mã xác minh trong doanh nghiệp";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        var accountId = replace ? row.ActiveId : request.ActiveId;
                        if (((replace) && (request.ActiveId != 0)) && (request.ActiveId != accountId))
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Không được đổi tài khoản của mã xác minh";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        account = await _context.Accounts.AsNoTracking()
                            .FirstOrDefaultAsync(x => x.Id == accountId && x.SupplierId == _currentUser.SupplierId && (x.Status == 1 || x.Status == 2));
                        if (account == null)
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Tài khoản không tồn tại hoặc không cho phép cấp mã";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        channel = (EN_TypeSend)(replace ? row.VertifyType : request.VertifyType);
                        if (!Enum.IsDefined(channel))
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Kênh gửi mã không hợp lệ";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        var destination = channel == EN_TypeSend.Email ? account.Email : account.Phone;
                        if (string.IsNullOrWhiteSpace(destination))
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Tài khoản chưa có thông tin nhận mã";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        var now = DateTime.Now;
                        var purpose = account.Status == 2 ? "REG:" : "PWD:";
                        var recent = await _context.VertifyPhones.AsNoTracking()
                            .Where(x => x.ActiveId == accountId && x.ActiveCode.StartsWith(purpose))
                            .OrderByDescending(x => x.Timer)
                            .Select(x => (DateTime? )x.Timer)
                            .FirstOrDefaultAsync();
                        if ((recent.HasValue) && (recent > now.AddMinutes(-1)))
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Vui lòng chờ một phút trước khi gửi lại mã";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        await _context.VertifyPhones.Where(x => x.ActiveId == accountId && x.Status == 1 && x.ActiveCode.StartsWith(purpose))
                            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, (short? )0));
                        if (!replace)
                        {
                            var maxId = await _context.VertifyPhones.AsNoTracking()
                                .OrderByDescending(x => x.Id)
                                .Select(x => x.Id)
                                .FirstOrDefaultAsync();
                            row = new VertifyPhone
                            {
                                Id = checked(maxId + 1),
                                ActiveId = accountId,
                                CreatedAt = now,
                                CreatedBy = _currentUser.AccountId
                            };
                            _context.VertifyPhones.Add(row);
                        }

                        row.ActiveCode = purpose + code;
                        row.VertifyType = (int)channel;
                        row.PhoneNumber = destination.Length <= 50 ? destination : null;
                        row.TimesLimitFail = 5;
                        row.TimesFail = 0;
                        row.Timer = now;
                        row.Status = 1;
                        if (replace)
                        {
                            _context.Entry(row).Property(x => x.Status).IsModified = true;
                        }

                        row.UpdatedAt = now;
                        row.UpdatedBy = _currentUser.AccountId;
                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();
                    }
                    catch
                    {
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        throw;
                    }
                }

                var sent = false;
                try
                {
                    var message = $"Mã xác minh tài khoản: {code}. Mã có hiệu lực 5 phút.";
                    if (channel == EN_TypeSend.Email)
                    {
                        var config = await _context.SupplierConfigs.AsNoTracking()
                            .FirstOrDefaultAsync(x => x.SupplierId == account.SupplierId && x.Status == 1);
                        sent = config == null ? await _sendMailSMTP.SendMail(account.Email, "Xác minh tài khoản", message) == 1 : await _sendMailSMTP.SendMailBySupplierConfig(config, account.Email, "Xác minh tài khoản", message) == 1;
                    }
                    else
                    {
                        sent = await _sendSmsVnpt.SendAccountMessage(account.Phone, message);
                    }
                }
                catch
                {
                    sent = false;
                }

                if (!sent)
                {
                    await _context.VertifyPhones.Where(x => x.Id == row.Id && x.Status == 1 && x.ActiveCode == row.ActiveCode)
                        .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, (short? )0));
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Chưa gửi được mã; vui lòng kiểm tra cấu hình gửi tin";
                    return res;
                }

                res = await GetById(row.Id);
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<int>> UpdateStatus(int id, short status, int updatedBy)
        {
            var res = new ResponseData<int>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                if (!(status is -1 or 0))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Chỉ được vô hiệu hóa mã xác minh";
                    return res;
                }

                var row = await Scoped()
                    .FirstOrDefaultAsync(x => x.Id == id && x.Status != -1);
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy dữ liệu";
                    return res;
                }

                row.Status = status;
                row.UpdatedAt = DateTime.Now;
                row.UpdatedBy = _currentUser.AccountId;
                res.data = await _context.SaveChangesAsync();
                res.data2nd = null;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "Thành công";
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<int>> Delete(int id)
        {
            var res = new ResponseData<int>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                var row = await Scoped()
                    .FirstOrDefaultAsync(x => x.Id == id);
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy dữ liệu";
                    return res;
                }

                _context.VertifyPhones.Remove(row);
                res.data = await _context.SaveChangesAsync();
                res.data2nd = null;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "Thành công";
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<MRes_VertifyPhone>> GetById(int id)
        {
            var res = new ResponseData<MRes_VertifyPhone>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                var row = await Scoped()
                    .AsNoTracking()
                    .Where(x => x.Id == id && x.Status != -1)
                    .ProjectTo<MRes_VertifyPhone>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync();
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy dữ liệu";
                    return res;
                }

                res.data = row;
                res.data2nd = null;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "Thành công";
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }
    }
}
