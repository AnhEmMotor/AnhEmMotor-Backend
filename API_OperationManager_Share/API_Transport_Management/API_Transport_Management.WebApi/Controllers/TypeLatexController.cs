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
    public class TypeLatexController : ControllerBase
    {
        private readonly IS_TypeLatex _s_TypeLatex;

        public TypeLatexController(IS_TypeLatex typeLatex)
        {
            _s_TypeLatex = typeLatex;
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromQuery] MReq_TypeLatex request)
        {
            if (!ModelState.IsValid)
            {
                return Ok(new ResponseData<MRes_TypeLatex>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            }
            var res = await _s_TypeLatex.Update(request);
            return Ok(res);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStatus([FromQuery] int id, [FromQuery] short status, [FromQuery] int supplierId)
        {
            var res = await _s_TypeLatex.UpdateStatus(id, status, supplierId);
            return Ok(res);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] int id, [FromQuery] int supplierId)
        {
            var res = await _s_TypeLatex.UpdateStatus(id, -1, supplierId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] int id, [FromQuery] int supplierId)
        {
            var res = await _s_TypeLatex.GetById(id, supplierId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByFullParam([FromQuery] MReq_TypeLatex_FullParam request)
        {
            if (!ModelState.IsValid)
            {
                return Ok(new ResponseData<List<MRes_TypeLatex>>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
            }
            var res = await _s_TypeLatex.GetListByFullParam(request);
            return Ok(res);
        }
    }
}
