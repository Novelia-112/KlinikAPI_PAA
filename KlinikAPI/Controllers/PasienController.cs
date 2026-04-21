using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KlinikAPI.Models;

namespace KlinikAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PasienController : ControllerBase
    {
        private string __constr;

        public PasienController(IConfiguration configuration)
        {
            __constr = configuration.GetConnectionString("koneksi");
        }

        [HttpGet]
        [Authorize]
        public ActionResult<List<Pasien>> ListPasien()
        {
            PasienContext context = new PasienContext(this.__constr);
            var list = context.ListPasien();
            return Ok(new { status = "success", data = list });
        }

        [HttpGet("{id}")]
        [Authorize]
        public ActionResult<Pasien> GetPasien(int id)
        {
            PasienContext context = new PasienContext(this.__constr);
            var pasien = context.GetPasien(id);
            if (pasien == null)
                return NotFound(new { status = "error", message = "Pasien tidak ditemukan" });
            return Ok(new { status = "success", data = pasien });
        }

        [HttpPost]
        public ActionResult TambahPasien([FromBody] Pasien pasien)
        {
            PasienContext context = new PasienContext(this.__constr);
            bool hasil = context.TambahPasien(pasien);
            if (hasil) return Ok(new { status = "success", message = "Pasien berhasil didaftarkan" });
            return BadRequest(new { status = "error", message = "Gagal mendaftarkan pasien" });
        }

        [HttpPut("{id}")]
        [Authorize]
        public ActionResult UpdatePasien(int id, [FromBody] Pasien pasien)
        {
            pasien.id = id;
            PasienContext context = new PasienContext(this.__constr);
            bool hasil = context.UpdatePasien(pasien);
            if (hasil) return Ok(new { status = "success", message = "Pasien berhasil diupdate" });
            return BadRequest(new { status = "error", message = "Gagal update pasien" });
        }

        [HttpDelete("{id}")]
        [Authorize]
        public ActionResult HapusPasien(int id)
        {
            PasienContext context = new PasienContext(this.__constr);
            bool hasil = context.HapusPasien(id);
            if (hasil) return Ok(new { status = "success", message = "Pasien berhasil dihapus" });
            return BadRequest(new { status = "error", message = "Gagal menghapus pasien" });
        }
    }
}