using Npgsql;
using KlinikAPI.Helpers;

namespace KlinikAPI.Models
{
    public class JadwalContext
    {
        private string __constr;
        private string __ErrorMsg;

        public JadwalContext(string pConstr) { __constr = pConstr; }

        public List<Jadwal> ListJadwal()
        {
            List<Jadwal> list = new List<Jadwal>();
            string query = @"SELECT j.id, j.id_dokter, j.id_pasien, j.tanggal, j.jam, j.keluhan, j.status,
                            d.nama as nama_dokter, p.nama as nama_pasien
                            FROM jadwal j
                            INNER JOIN dokter d ON j.id_dokter = d.id
                            INNER JOIN pasien p ON j.id_pasien = p.id
                            ORDER BY j.tanggal, j.jam";
            sqlDBHelper db = new sqlDBHelper(this.__constr);
            try
            {
                NpgsqlCommand cmd = db.getCommand(query);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Jadwal()
                    {
                        id = int.Parse(reader["id"].ToString()),
                        id_dokter = int.Parse(reader["id_dokter"].ToString()),
                        id_pasien = int.Parse(reader["id_pasien"].ToString()),
                        tanggal = reader["tanggal"].ToString(),
                        jam = reader["jam"].ToString(),
                        keluhan = reader["keluhan"].ToString(),
                        status = reader["status"].ToString(),
                        nama_dokter = reader["nama_dokter"].ToString(),
                        nama_pasien = reader["nama_pasien"].ToString()
                    });
                }
                cmd.Dispose();
                db.closeConnection();
            }
            catch (Exception ex) { __ErrorMsg = ex.Message; }
            return list;
        }

        public Jadwal GetJadwal(int id)
        {
            Jadwal jadwal = null;
            string query = string.Format(@"SELECT j.id, j.id_dokter, j.id_pasien, j.tanggal, j.jam, j.keluhan, j.status,
                            d.nama as nama_dokter, p.nama as nama_pasien
                            FROM jadwal j
                            INNER JOIN dokter d ON j.id_dokter = d.id
                            INNER JOIN pasien p ON j.id_pasien = p.id
                            WHERE j.id={0}", id);
            sqlDBHelper db = new sqlDBHelper(this.__constr);
            try
            {
                NpgsqlCommand cmd = db.getCommand(query);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    jadwal = new Jadwal()
                    {
                        id = int.Parse(reader["id"].ToString()),
                        id_dokter = int.Parse(reader["id_dokter"].ToString()),
                        id_pasien = int.Parse(reader["id_pasien"].ToString()),
                        tanggal = reader["tanggal"].ToString(),
                        jam = reader["jam"].ToString(),
                        keluhan = reader["keluhan"].ToString(),
                        status = reader["status"].ToString(),
                        nama_dokter = reader["nama_dokter"].ToString(),
                        nama_pasien = reader["nama_pasien"].ToString()
                    };
                }
                cmd.Dispose();
                db.closeConnection();
            }
            catch (Exception ex) { __ErrorMsg = ex.Message; }
            return jadwal;
        }

        public bool TambahJadwal(Jadwal jadwal)
        {
            sqlDBHelper db = new sqlDBHelper(this.__constr);
            try
            {
                NpgsqlCommand cmd = db.getCommandWithParams(
                    "INSERT INTO jadwal (id_dokter, id_pasien, tanggal, jam, keluhan, status) VALUES (@id_dokter, @id_pasien, @tanggal, @jam, @keluhan, @status)");
                cmd.Parameters.AddWithValue("@id_dokter", jadwal.id_dokter);
                cmd.Parameters.AddWithValue("@id_pasien", jadwal.id_pasien);
                cmd.Parameters.AddWithValue("@tanggal", DateTime.Parse(jadwal.tanggal));
                cmd.Parameters.AddWithValue("@jam", TimeSpan.Parse(jadwal.jam));
                cmd.Parameters.AddWithValue("@keluhan", jadwal.keluhan ?? "");
                cmd.Parameters.AddWithValue("@status", jadwal.status ?? "menunggu");
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                db.closeConnection();
                return true;
            }
            catch (Exception ex) { __ErrorMsg = ex.Message; return false; }
        }

        public bool UpdateJadwal(Jadwal jadwal)
        {
            sqlDBHelper db = new sqlDBHelper(this.__constr);
            try
            {
                NpgsqlCommand cmd = db.getCommandWithParams(
                    "UPDATE jadwal SET id_dokter=@id_dokter, id_pasien=@id_pasien, tanggal=@tanggal, jam=@jam, keluhan=@keluhan, status=@status, updated_at=CURRENT_TIMESTAMP WHERE id=@id");
                cmd.Parameters.AddWithValue("@id_dokter", jadwal.id_dokter);
                cmd.Parameters.AddWithValue("@id_pasien", jadwal.id_pasien);
                cmd.Parameters.AddWithValue("@tanggal", DateTime.Parse(jadwal.tanggal));
                cmd.Parameters.AddWithValue("@jam", TimeSpan.Parse(jadwal.jam));
                cmd.Parameters.AddWithValue("@keluhan", jadwal.keluhan ?? "");
                cmd.Parameters.AddWithValue("@status", jadwal.status ?? "menunggu");
                cmd.Parameters.AddWithValue("@id", jadwal.id);
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                db.closeConnection();
                return true;
            }
            catch (Exception ex) { __ErrorMsg = ex.Message; return false; }
        }

        public bool HapusJadwal(int id)
        {
            sqlDBHelper db = new sqlDBHelper(this.__constr);
            try
            {
                NpgsqlCommand cmd = db.getCommandWithParams("DELETE FROM jadwal WHERE id=@id");
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                db.closeConnection();
                return true;
            }
            catch (Exception ex) { __ErrorMsg = ex.Message; return false; }
        }
    }
}