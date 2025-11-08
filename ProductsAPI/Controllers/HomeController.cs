using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ProductsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]         //Attributes 
    public class HomeController : ControllerBase
    {
        public string GetName()
        {
            return "Faith Infotech";
        }
    }
}