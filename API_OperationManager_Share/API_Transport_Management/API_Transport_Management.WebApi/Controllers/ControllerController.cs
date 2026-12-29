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
    public class ControllerController : ControllerBase
    {
        private readonly IS_Controller _s_Controller;

        public ControllerController(IS_Controller Controller)
        {
            _s_Controller = Controller;
        }

        [HttpPost]
        public async Task<IActionResult> Create(MReq_Controller request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_Controller>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _s_Controller.Create(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Update(MReq_Controller request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_Controller>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _s_Controller.Update(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStatus(int id, short status, int updatedBy)
        {
            var res = await _s_Controller.UpdateStatus(id, status, updatedBy);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteBy(int id, int deleteBy)
        {
            var res = await _s_Controller.UpdateStatus(id, -1, deleteBy);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteHard(int id)
        {
            var res = await _s_Controller.Delete(id);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var res = await _s_Controller.GetById(id);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByStatus(short status)
        {
            var res = await _s_Controller.GetListByStatus(status);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListControllerSequenceStatus(string sequenceStatus)
        {
            var res = await _s_Controller.GetListBySequenceStatus(sequenceStatus);
            return Ok(res);
        }

    }
}
