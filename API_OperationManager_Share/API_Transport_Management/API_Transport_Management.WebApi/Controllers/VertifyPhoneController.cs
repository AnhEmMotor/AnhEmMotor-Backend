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
    public class VertifyPhoneController : ControllerBase
    {
        private readonly IS_VertifyPhone _s_VertifyPhone;

        public VertifyPhoneController(IS_VertifyPhone VertifyPhone)
        {
            _s_VertifyPhone = VertifyPhone;
        }

        [HttpPost]
        public async Task<IActionResult> Create(MReq_VertifyPhone request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_VertifyPhone>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _s_VertifyPhone.Create(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> Update(MReq_VertifyPhone request)
        {
            if (!ModelState.IsValid)
                return Ok(new ResponseData<MRes_VertifyPhone>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            var res = await _s_VertifyPhone.Update(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStatus(int id, short status, int updatedBy)
        {
            var res = await _s_VertifyPhone.UpdateStatus(id, status, updatedBy);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id, int updatedBy)
        {
            var res = await _s_VertifyPhone.UpdateStatus(id, -1, updatedBy);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteHard(int id)
        {
            var res = await _s_VertifyPhone.Delete(id);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var res = await _s_VertifyPhone.GetById(id);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> ResendCode(int id)
        {
            var res = await _s_VertifyPhone.ResendCode(id);
            return Ok(res);
        }
    }
}
