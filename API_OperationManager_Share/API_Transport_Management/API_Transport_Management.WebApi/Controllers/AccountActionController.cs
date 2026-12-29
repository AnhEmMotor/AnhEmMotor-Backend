using API_Transport_Management.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Transport_Management.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    [Authorize]
    public class AccountActionController : ControllerBase
    {
        private readonly IS_AccountAction _s_AccountAction;

        public AccountActionController(IS_AccountAction AccountAction)
        {
            _s_AccountAction = AccountAction;
        }

        [HttpPost]
        public async Task<IActionResult> Update(string jsonlstActionId, int accountId, int supplierId, int updatedBy)
        {
            var res = await _s_AccountAction.Update(jsonlstActionId, accountId, supplierId, updatedBy);
            return Ok(res);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateListByListAccountIdListActionId(string jsonLstAccountId, string jsonlstActionId, int supplierId, int updatedBy)
        {
            var res = await _s_AccountAction.UpdateListByListAccountIdListActionId(jsonLstAccountId, jsonlstActionId, supplierId, updatedBy);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListBySupplierIdAccountId(int supplierId, int accountId)
        {
            var res = await _s_AccountAction.GetListBySupplierIdAccountId(supplierId, accountId);
            return Ok(res);
        }
    }
}
