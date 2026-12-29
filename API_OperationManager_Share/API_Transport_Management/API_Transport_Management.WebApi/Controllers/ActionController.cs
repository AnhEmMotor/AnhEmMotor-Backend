using API_Transport_Management.Application.Services;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using API_Transport_Management.WebApi.Lib;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace API_Transport_Management.WebApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]/[action]")]
    public class ActionController : ControllerBase
    {
        private readonly IS_Action _s_Action;

        public ActionController(IS_Action Action)
        {
            _s_Action = Action;
        }

        [HttpPost]
        public async Task<IActionResult> Create(MReq_Action request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_Action>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _s_Action.Create(request);
            return Ok(res);
        }

        [HttpPost]
        public async Task<IActionResult> CreateList(string json, int createdBy)
        {
            var res = await _s_Action.CreateList(json, createdBy);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Update(MReq_Action request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_Action>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _s_Action.Update(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStatus(int id, short status, int updatedBy)
        {
            var res = await _s_Action.UpdateStatus(id, status, updatedBy);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteBy(int id, int deleteBy)
        {
            var res = await _s_Action.UpdateStatus(id, -1, deleteBy);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteHard(int id)
        {
            var res = await _s_Action.Delete(id);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var res = await _s_Action.GetById(id);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByStatus(short status)
        {
            var res = await _s_Action.GetListByStatus(status);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListControllerSequenceStatus(string sequenceStatus)
        {
            var res = await _s_Action.GetListBySequenceStatus(sequenceStatus);
            return Ok(res);
        }

    }
}
