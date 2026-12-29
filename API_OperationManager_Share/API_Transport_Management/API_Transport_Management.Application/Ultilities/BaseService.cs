using API_Transport_Management.Data.EF;
using Microsoft.Extensions.Logging;

namespace API_Transport_Management.Application.Ultilities
{
    /// <summary>Cung cấp DbContext và logger cho các service; response được xử lý tại từng hàm.</summary>
    public abstract class BaseService<TService>
    {
        protected readonly MainDbContext _context;
        protected readonly ILogger<TService> _logger;

        protected BaseService(MainDbContext context, ILogger<TService> logger)
        {
            _context = context;
            _logger = logger;
        }
    }
}
