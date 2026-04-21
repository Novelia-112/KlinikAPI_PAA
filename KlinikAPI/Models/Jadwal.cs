namespace KlinikAPI.Models
{
    public class Jadwal
    {
        public int id { get; set; }
        public int id_dokter { get; set; }
        public int id_pasien { get; set; }
        public string tanggal { get; set; }
        public string jam { get; set; }
        public string keluhan { get; set; }
        public string status { get; set; }
        public string nama_dokter { get; set; }
        public string nama_pasien { get; set; }
    }
}
