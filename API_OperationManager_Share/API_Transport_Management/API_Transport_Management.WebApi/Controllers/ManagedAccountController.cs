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
    public class ManagedAccountController : ControllerBase
    {
        private readonly IS_ManagedAccount _s_ManagedAccount;

        public ManagedAccountController(IS_ManagedAccount ManagedAccount)
        {
            _s_ManagedAccount = ManagedAccount;
        }

        [HttpPost]
        public async Task<IActionResult> Create(MReq_ManagedAccount request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_ManagedAccount>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _s_ManagedAccount.Create(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Update(MReq_ManagedAccount request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_ManagedAccount>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _s_ManagedAccount.Update(request);
            return Ok(res);
        }

        [HttpPost]
        public async Task<IActionResult> CreateListByManagerAccountId(int managerAccountId, string jsonlstAccountId, int updatedBy)
        {
            var res = await _s_ManagedAccount.CreateListByManagerAccountId(managerAccountId, jsonlstAccountId, updatedBy);
            return Ok(res);
        }

        [HttpPost]
        public async Task<IActionResult> CreateListByAccountId(int accountId, string jsonlstManagerAccountId, int updatedBy)
        {
            var res = await _s_ManagedAccount.CreateListByAccountId(accountId, jsonlstManagerAccountId, updatedBy);
            return Ok(res);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateListByManagerAccountId(int managerAccountId, string jsonlstAccountId, int updatedBy)
        {
            var res = await _s_ManagedAccount.UpdateListByManagerAccountId(managerAccountId, jsonlstAccountId, updatedBy);
            return Ok(res);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateListByAccountId(int accountId, string jsonlstManagerAccountId, int updatedBy)
        {
            var res = await _s_ManagedAccount.UpdateListByAccountId(accountId, jsonlstManagerAccountId, updatedBy);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStatus(int id, short status, int updatedBy)
        {
            var res = await _s_ManagedAccount.UpdateStatus(id, status, updatedBy);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStatusList(string sequenceIds, short status, int updatedBy)
        {
            var res = await _s_ManagedAccount.UpdateStatusList(sequenceIds, status, updatedBy);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id, int updatedBy)
        {
            var res = await _s_ManagedAccount.UpdateStatus(id, -1, updatedBy);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteAllByManagerId(int managerAccountId)
        {
            var res = await _s_ManagedAccount.DeleteAllByManagerId(managerAccountId);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteAllByAccountId(int accountId)
        {
            var res = await _s_ManagedAccount.DeleteAllByAccountId(accountId);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteHard(int id)
        {
            var res = await _s_ManagedAccount.Delete(id);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var res = await _s_ManagedAccount.GetById(id);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByStatus(short status)
        {
            var res = await _s_ManagedAccount.GetListByStatus(status);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListBySequenceStatusManagerAccountIdAccountId(string sequenceStatus, int? managerAccountId, int? accountId)
        {
            var res = await _s_ManagedAccount.GetListBySequenceStatusManagerAccountIdAccountId(sequenceStatus, managerAccountId, accountId);
            return Ok(res);
        }

    }
}
