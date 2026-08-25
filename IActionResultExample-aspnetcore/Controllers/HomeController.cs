using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using System.IO;
        
namespace IActionResultExample.Controllers
{
    public class HomeController : Controller
    {
        private readonly IWebHostEnvironment _env;

        public HomeController(IWebHostEnvironment env)
        {
            _env = env;
        }
        [Route("book")]         
        public IActionResult Index()    
        {
            if (!Request.Query.ContainsKey("bookid"))
            {
                Response.StatusCode = 400; // Bad Request
                return Content("bookid is not supplied \n");
            }
            if (string.IsNullOrEmpty(Request.Query["bookid"]))
            {
                Response.StatusCode = 400; // Bad Request
                return Content("bookid is empty \n");
            }

            // bookid should be 1 - 1000
            int bookid = Convert.ToInt32(Request.Query["bookid"]);
            if (bookid < 1 || bookid > 1000)
            {
                Response.StatusCode = 400; // Bad Request
                return Content("bookid is out of range \n");
            }
            // isloggedin should be true
            if (!Convert.ToBoolean(Request.Query["isloggedin"]))
            {
                Response.StatusCode = 401; // Unauthorized
                return Content("Unauthorized user must login first \n");
            }
            else
            {
                // Serve the file from the wwwroot folder (physical path) and return 404 if missing
                var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                var filePath = Path.Combine(webRoot, "sample1.pdf");
                if (!System.IO.File.Exists(filePath))
                {
                    Response.StatusCode = 404; // Not Found
                    return Content("Requested file not found\n");
                }

                return PhysicalFile(filePath, "application/pdf");
            }
        }
    }
}
