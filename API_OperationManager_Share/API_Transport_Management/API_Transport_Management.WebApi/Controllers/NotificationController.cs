using API_Transport_Management.Application.Services;
using API_Transport_Management.Models.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Transport_Management.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    [Authorize]
    public class NotificationController : ControllerBase
    {
        private readonly IS_Notification _s_Notification;

        public NotificationController(IS_Notification Notification)
        {
            _s_Notification = Notification;
        }

        [HttpPost]
        public async Task<IActionResult> CreateByAccountId(MReq_Notification_AccountId request, int createdBy)
        {
            var res = await _s_Notification.CreateByAccountId(request, createdBy);
            return Ok(res);
        }

        [HttpPost]
        public async Task<IActionResult> CreateByListAccountId(MReq_Notification_ListAccountId request, int createdBy)
        {
            var res = await _s_Notification.CreateByListAccountId(request, createdBy);
            return Ok(res);
        }

        [HttpPost]
        public async Task<IActionResult> CreateByGroupPermitId(MReq_Notification_GroupPermit request, int createdBy)
        {
            var res = await _s_Notification.CreateByGroupPermitId(request, createdBy);
            return Ok(res);
        }

        [HttpPost]
        public async Task<IActionResult> CreateByListGroupPermitId(MReq_Notification_ListGroupPermit request, int createdBy)
        {
            var res = await _s_Notification.CreateByListGroupPermitId(request, createdBy);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStatus(int id, short status, int updatedBy)
        {
            var res = await _s_Notification.UpdateStatus(id, status, updatedBy);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> ReadAll(int accountId)
        {
            var res = await _s_Notification.UpdateListStatus(accountId, 2);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByAccountId(int accountId)
        {
            var res = await _s_Notification.GetListByAccountId(accountId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var res = await _s_Notification.GetById(id);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> CountUnread(int accountId)
        {
            var res = await _s_Notification.CountUnread(accountId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListById(int accountId, string sequenceStatus, int startId, int recordNumber)
        {
            var res = await _s_Notification.GetListById(accountId, sequenceStatus, startId, recordNumber);
            return Ok(res);
        }

    }
}
