using API_Transport_Management.Application.Services;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using API_Transport_Management.WebApi.Lib;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Transport_Management.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    [Authorize]
    public class LogSessionAccountController : ControllerBase
    {
        private readonly IS_LogSessionAccount _s_LogSessionAccount;

        public LogSessionAccountController(IS_LogSessionAccount LogSessionAccount)
        {
            _s_LogSessionAccount = LogSessionAccount;
        }

        [HttpPost]
        public async Task<IActionResult> Create(MReq_LogSessionAccount request, bool checkTime = true)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_LogSessionAccount>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _s_LogSessionAccount.Create(request, checkTime);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(long id)
        {
            var res = await _s_LogSessionAccount.Delete(id);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById(long id)
        {
            var res = await _s_LogSessionAccount.GetById(id);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByPaging(MReq_LogSessionAccountPaging request)
        {
            var res = await _s_LogSessionAccount.GetListByPaging(request);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByAccountIdFDateTDate(int? accountId, DateTime? fDate, DateTime? tDate)
        {
            var res = await _s_LogSessionAccount.GetListByAccountIdFDateTDate(accountId, fDate, tDate);
            return Ok(res);
        }
    }
}
