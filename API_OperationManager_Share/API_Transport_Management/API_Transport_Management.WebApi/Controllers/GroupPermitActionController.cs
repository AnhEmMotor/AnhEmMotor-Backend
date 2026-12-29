using API_Transport_Management.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Transport_Management.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    [Authorize]
    public class GroupPermitActionController : ControllerBase
    {
        private readonly IS_GroupPermitAction _s_GroupPermitAction;

        public GroupPermitActionController(IS_GroupPermitAction GroupPermitAction)
        {
            _s_GroupPermitAction = GroupPermitAction;
        }

        [HttpPost]
        public async Task<IActionResult> Update(string jsonlstActionId, int groupPermitId, int updatedBy)
        {
            var res = await _s_GroupPermitAction.Update(jsonlstActionId, groupPermitId, updatedBy);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByGroupPermitId(int groupPermitId)
        {
            var res = await _s_GroupPermitAction.GetListByGroupPermitId(groupPermitId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByListGroupPermitId(string listGroupPermitId)
        {
            var res = await _s_GroupPermitAction.GetListByListGroupPermitId(listGroupPermitId);
            return Ok(res);
        }
    }
}
