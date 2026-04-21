namespace KlinikAPI.Models
{
    public class Pasien
    {
        public int id { get; set; }
        public string nama { get; set; }
        public string tanggal_lahir { get; set; }
        public string jenis_kelamin { get; set; }
        public string alamat { get; set; }
        public string no_telepon { get; set; }
        public string email { get; set; }
        public string username { get; set; }
        public string password { get; set; }
    }
}
