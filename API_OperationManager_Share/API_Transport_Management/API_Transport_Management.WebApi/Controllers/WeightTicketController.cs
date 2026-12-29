using API_Transport_Management.Application.Services;
using API_Transport_Management.Models.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Transport_Management.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    [Authorize]
    public class WeightTicketController : ControllerBase
    {
        private readonly IS_WeightTicket _s_WeightTicket;

        public WeightTicketController(IS_WeightTicket weightTicket)
        {
            _s_WeightTicket = weightTicket;
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] long id, [FromQuery] int supplierId)
        {
            var res = await _s_WeightTicket.GetById(id, supplierId);
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetListByFullParam([FromQuery] MReq_WeightTicket_FullParam request)
        {
            var res = await _s_WeightTicket.GetListByFullParam(request);
            return Ok(res);
        }
    }
}
