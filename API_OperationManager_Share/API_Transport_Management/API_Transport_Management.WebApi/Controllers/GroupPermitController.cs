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
    public class GroupPermitController : ControllerBase
    {
        private readonly IS_GroupPermit _s_GroupPermit;

        public GroupPermitController(IS_GroupPermit GroupPermit)
        {
            _s_GroupPermit = GroupPermit;
        }

        [HttpPost]
        public async Task<IActionResult> Create(MReq_GroupPermit request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_GroupPermit>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _s_GroupPermit.Create(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Update(MReq_GroupPermit request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_GroupPermit>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _s_GroupPermit.Update(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStatus(int id, short status, int updatedBy)
        {
            var res = await _s_GroupPermit.UpdateStatus(id, status, updatedBy);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStatusList(string jsonLstId, short status, int updatedBy)
        {
            var res = await _s_GroupPermit.UpdateStatusList(jsonLstId, status, updatedBy);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id, int updatedBy)
        {
            var res = await _s_GroupPermit.UpdateStatus(id, -1, updatedBy);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteHard(int id)
        {
            var res = await _s_GroupPermit.Delete(id);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var res = await _s_GroupPermit.GetById(id);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByStatus(short status, int? supplierId = null)
        {
            var res = await _s_GroupPermit.GetListByStatus(status, supplierId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByPaging(MReq_GroupPermitPaging request)
        {
            var res = await _s_GroupPermit.GetListByPaging(request);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListBySequenceStatusSupplierId(string sequenceStatus, int supplierId, byte? type)
        {
            var res = await _s_GroupPermit.GetListBySequenceStatusSupplierId(sequenceStatus, supplierId, type);
            return Ok(res);
        }
    }
}
