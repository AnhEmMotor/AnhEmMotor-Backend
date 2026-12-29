using API_Transport_Management.Application.ExtensionMethods;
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
    public class LinkedAppConnectController : ControllerBase
    {
        private readonly IS_LinkedAppConnect _s_LinkedAppConnect;

        public LinkedAppConnectController(IS_LinkedAppConnect LinkedAppConnect)
        {
            _s_LinkedAppConnect = LinkedAppConnect;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAndSendWebHook(MReq_LinkedAppConnect request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_LinkedAppConnect>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _s_LinkedAppConnect.CreateAndSendWebHook(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> AcceptAndSendWebHook(int id)
        {
            var accessToken = this.GetAccessTokenByHeaderAuthorization();
            var res = await _s_LinkedAppConnect.AcceptAndSendWebHook(accessToken, id);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> RejectAndSendWebHook(int id)
        {
            var accessToken = this.GetAccessTokenByHeaderAuthorization();
            var res = await _s_LinkedAppConnect.RejectAndSendWebHook(accessToken, id);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> SyncInfoAndSendWebHook(int id)
        {
            var accessToken = this.GetAccessTokenByHeaderAuthorization();
            var res = await _s_LinkedAppConnect.SyncInfoAndSendWebHook(accessToken, id);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Block(int id)
        {
            var accessToken = this.GetAccessTokenByHeaderAuthorization();
            var res = await _s_LinkedAppConnect.Block(accessToken, id);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Cancel(int id)
        {
            var accessToken = this.GetAccessTokenByHeaderAuthorization();
            var res = await _s_LinkedAppConnect.Cancel(accessToken, id);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Update(MReq_LinkedAppConnect request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_LinkedAppConnect>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _s_LinkedAppConnect.Update(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStatus(int id, short status, int updatedBy)
        {
            var res = await _s_LinkedAppConnect.UpdateStatus(id, status, updatedBy);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStatusList(string sequenceIds, short status, int updatedBy)
        {
            var res = await _s_LinkedAppConnect.UpdateStatusList(sequenceIds, status, updatedBy);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id, int updatedBy)
        {
            var res = await _s_LinkedAppConnect.UpdateStatus(id, -1, updatedBy);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteHard(int id)
        {
            var res = await _s_LinkedAppConnect.Delete(id);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var res = await _s_LinkedAppConnect.GetById(id);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByStatus(short status)
        {
            var res = await _s_LinkedAppConnect.GetListByStatus(status);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListBySequenceStatusFdateTdate(string sequenceStatus, DateTime? fDate, DateTime? tDate)
        {
            var res = await _s_LinkedAppConnect.GetListBySequenceStatusFdateTdate(sequenceStatus, fDate, tDate);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> CheckConnectLinkedApp(string tokenAccountInput)
        {
            var accessToken = this.GetAccessTokenByHeaderAuthorization();
            var res = await _s_LinkedAppConnect.CheckConnectLinkedApp(accessToken, tokenAccountInput);
            return Ok(res);
        }

    }
}
