using Microsoft.AspNetCore.Mvc;

namespace _2026_Teachers.Controllers
{
        [ApiController]
        [Route("api/[Controller]")]
        public class Teacherscontroller : ControllerBase
        {
            //[HttpGet]
            //[Route("getheaders")]
            //public async Task<IActionResult> getheaders()
            //{
            //    //var data = new List<string>() { "mahendra", "misard" };
            //    var request = HttpContext.Request;
            //    return Ok(request.Headers);
            //}


            [HttpGet]
            [Route("GetTeachers")]
            public async Task<IActionResult> getstudents()
            {

                List<string> data = new List<string>
            {
                "Madan",
                "Manvika",
                "Kavya",
                "vamsi"
            };

                return Ok(data);
            }
        }
    }


