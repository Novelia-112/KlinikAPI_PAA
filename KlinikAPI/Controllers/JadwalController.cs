using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KlinikAPI.Models;

namespace KlinikAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JadwalController : ControllerBase
    {
        private string __constr;

        public JadwalController(IConfiguration configuration)
        {
            __constr = configuration.GetConnectionString("koneksi");
        }

        [HttpGet]
        [Authorize]
        public ActionResult<List<Jadwal>> ListJadwal()
        {
            JadwalContext context = new JadwalContext(this.__constr);
            var list = context.ListJadwal();
            return Ok(new { status = "success", data = list });
        }

        [HttpGet("{id}")]
        [Authorize]
        public ActionResult<Jadwal> GetJadwal(int id)
        {
            JadwalContext context = new JadwalContext(this.__constr);
            var jadwal = context.GetJadwal(id);
            if (jadwal == null)
                return NotFound(new { status = "error", message = "Jadwal tidak ditemukan" });
            return Ok(new { status = "success", data = jadwal });
        }

        [HttpPost]
        [Authorize]
        public ActionResult TambahJadwal([FromBody] Jadwal jadwal)
        {
            JadwalContext context = new JadwalContext(this.__constr);
            bool hasil = context.TambahJadwal(jadwal);
            if (hasil) return Ok(new { status = "success", message = "Jadwal berhasil ditambahkan" });
            return BadRequest(new { status = "error", message = "Gagal menambahkan jadwal" });
        }

        [HttpPut("{id}")]
        [Authorize]
        public ActionResult UpdateJadwal(int id, [FromBody] Jadwal jadwal)
        {
            jadwal.id = id;
            JadwalContext context = new JadwalContext(this.__constr);
            bool hasil = context.UpdateJadwal(jadwal);
            if (hasil) return Ok(new { status = "success", message = "Jadwal berhasil diupdate" });
            return BadRequest(new { status = "error", message = "Gagal update jadwal" });
        }

        [HttpDelete("{id}")]
        [Authorize]
        public ActionResult HapusJadwal(int id)
        {
            JadwalContext context = new JadwalContext(this.__constr);
            bool hasil = context.HapusJadwal(id);
            if (hasil) return Ok(new { status = "success", message = "Jadwal berhasil dihapus" });
            return BadRequest(new { status = "error", message = "Gagal menghapus jadwal" });
        }
    }
}