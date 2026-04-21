using Microsoft.AspNetCore.Mvc;
using KlinikAPI.Models;

namespace KlinikAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private string __constr;
        private IConfiguration __config;

        public LoginController(IConfiguration configuration)
        {
            __config = configuration;
            __constr = configuration.GetConnectionString("koneksi");
        }

        [HttpPost("Login")]
        public ActionResult LoginUser(string username, string password)
        {
            LoginContext context = new LoginContext(this.__constr);
            List<Login> result = context.Authentifikasi(username, password, __config);
            if (result.Count == 0)
                return Unauthorized(new { status = "error", message = "Username atau password salah" });
            return Ok(new { status = "success", data = result[0] });
        }
    }
}