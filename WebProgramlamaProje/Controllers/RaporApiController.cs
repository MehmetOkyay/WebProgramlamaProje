using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebProgramlamaProje.Models;
using WebProgramlamaProje.Service;

namespace WebProgramlamaProje.Controllers
{
    [ApiController]                    
    [Route("api/rapor")]             
    [Authorize(Roles = "Admin")]
    public class RaporApiController : ControllerBase
    {
        private IRandevuServis randevuServis;

        public RaporApiController(IRandevuServis randevuServis)
        {
            this.randevuServis = randevuServis;
        }

        [HttpGet("hizmetler")]
        public ActionResult<List<HizmetRaporu>> hizmetRapor()
        {
            return Ok(randevuServis.hizmetRaporu());
        }
    }
}
