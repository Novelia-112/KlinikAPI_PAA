using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KlinikAPI.Models;

namespace KlinikAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DokterController : ControllerBase
    {
        private string __constr;

        public DokterController(IConfiguration configuration)
        {
            __constr = configuration.GetConnectionString("koneksi");
        }

        [HttpGet]
        [Authorize]
        public ActionResult<List<Dokter>> ListDokter()
        {
            DokterContext context = new DokterContext(this.__constr);
            var list = context.ListDokter();
            return Ok(new { status = "success", data = list });
        }

        [HttpGet("{id}")]
        [Authorize]
        public ActionResult<Dokter> GetDokter(int id)
        {
            DokterContext context = new DokterContext(this.__constr);
            var dokter = context.GetDokter(id);
            if (dokter == null)
                return NotFound(new { status = "error", message = "Dokter tidak ditemukan" });
            return Ok(new { status = "success", data = dokter });
        }

        [HttpPost]
        [Authorize]
        public ActionResult TambahDokter([FromBody] Dokter dokter)
        {
            DokterContext context = new DokterContext(this.__constr);
            bool hasil = context.TambahDokter(dokter);
            if (hasil) return Ok(new { status = "success", message = "Dokter berhasil ditambahkan" });
            return BadRequest(new { status = "error", message = "Gagal menambahkan dokter" });
        }

        [HttpPut("{id}")]
        [Authorize]
        public ActionResult UpdateDokter(int id, [FromBody] Dokter dokter)
        {
            dokter.id = id;
            DokterContext context = new DokterContext(this.__constr);
            bool hasil = context.UpdateDokter(dokter);
            if (hasil) return Ok(new { status = "success", message = "Dokter berhasil diupdate" });
            return BadRequest(new { status = "error", message = "Gagal update dokter" });
        }

        [HttpDelete("{id}")]
        [Authorize]
        public ActionResult HapusDokter(int id)
        {
            DokterContext context = new DokterContext(this.__constr);
            bool hasil = context.HapusDokter(id);
            if (hasil) return Ok(new { status = "success", message = "Dokter berhasil dihapus" });
            return BadRequest(new { status = "error", message = "Gagal menghapus dokter" });
        }
    }
}