using Npgsql;
using KlinikAPI.Helpers;

namespace KlinikAPI.Models
{
    public class PasienContext
    {
        private string __constr;
        private string __ErrorMsg;

        public PasienContext(string pConstr) { __constr = pConstr; }

        public List<Pasien> ListPasien()
        {
            List<Pasien> list = new List<Pasien>();
            string query = @"SELECT id, nama, tanggal_lahir, jenis_kelamin, alamat, no_telepon, email FROM pasien ORDER BY id";
            sqlDBHelper db = new sqlDBHelper(this.__constr);
            try
            {
                NpgsqlCommand cmd = db.getCommand(query);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Pasien()
                    {
                        id = int.Parse(reader["id"].ToString()),
                        nama = reader["nama"].ToString(),
                        tanggal_lahir = reader["tanggal_lahir"].ToString(),
                        jenis_kelamin = reader["jenis_kelamin"].ToString(),
                        alamat = reader["alamat"].ToString(),
                        no_telepon = reader["no_telepon"].ToString(),
                        email = reader["email"].ToString()
                    });
                }
                cmd.Dispose();
                db.closeConnection();
            }
            catch (Exception ex) { __ErrorMsg = ex.Message; }
            return list;
        }

        public Pasien GetPasien(int id)
        {
            Pasien pasien = null;
            string query = string.Format(@"SELECT id, nama, tanggal_lahir, jenis_kelamin, alamat, no_telepon, email FROM pasien WHERE id={0}", id);
            sqlDBHelper db = new sqlDBHelper(this.__constr);
            try
            {
                NpgsqlCommand cmd = db.getCommand(query);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    pasien = new Pasien()
                    {
                        id = int.Parse(reader["id"].ToString()),
                        nama = reader["nama"].ToString(),
                        tanggal_lahir = reader["tanggal_lahir"].ToString(),
                        jenis_kelamin = reader["jenis_kelamin"].ToString(),
                        alamat = reader["alamat"].ToString(),
                        no_telepon = reader["no_telepon"].ToString(),
                        email = reader["email"].ToString()
                    };
                }
                cmd.Dispose();
                db.closeConnection();
            }
            catch (Exception ex) { __ErrorMsg = ex.Message; }
            return pasien;
        }

        public bool TambahPasien(Pasien pasien)
        {
            sqlDBHelper db = new sqlDBHelper(this.__constr);
            try
            {
                NpgsqlCommand cmd = db.getCommandWithParams(
                    "INSERT INTO pasien (nama, tanggal_lahir, jenis_kelamin, alamat, no_telepon, email) VALUES (@nama, @tanggal_lahir, @jenis_kelamin, @alamat, @no_telepon, @email)");
                cmd.Parameters.AddWithValue("@nama", pasien.nama);
                cmd.Parameters.AddWithValue("@tanggal_lahir", DateTime.Parse(pasien.tanggal_lahir));
                cmd.Parameters.AddWithValue("@jenis_kelamin", pasien.jenis_kelamin);
                cmd.Parameters.AddWithValue("@alamat", pasien.alamat ?? "");
                cmd.Parameters.AddWithValue("@no_telepon", pasien.no_telepon ?? "");
                cmd.Parameters.AddWithValue("@email", pasien.email ?? "");
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                db.closeConnection();
                return true;
            }
            catch (Exception ex) { __ErrorMsg = ex.Message; return false; }
        }

        public bool UpdatePasien(Pasien pasien)
        {
            sqlDBHelper db = new sqlDBHelper(this.__constr);
            try
            {
                NpgsqlCommand cmd = db.getCommandWithParams(
                    "UPDATE pasien SET nama=@nama, tanggal_lahir=@tanggal_lahir, jenis_kelamin=@jenis_kelamin, alamat=@alamat, no_telepon=@no_telepon, email=@email, updated_at=CURRENT_TIMESTAMP WHERE id=@id");
                cmd.Parameters.AddWithValue("@nama", pasien.nama);
                cmd.Parameters.AddWithValue("@tanggal_lahir", DateTime.Parse(pasien.tanggal_lahir));
                cmd.Parameters.AddWithValue("@jenis_kelamin", pasien.jenis_kelamin);
                cmd.Parameters.AddWithValue("@alamat", pasien.alamat ?? "");
                cmd.Parameters.AddWithValue("@no_telepon", pasien.no_telepon ?? "");
                cmd.Parameters.AddWithValue("@email", pasien.email ?? "");
                cmd.Parameters.AddWithValue("@id", pasien.id);
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                db.closeConnection();
                return true;
            }
            catch (Exception ex) { __ErrorMsg = ex.Message; return false; }
        }

        public bool HapusPasien(int id)
        {
            sqlDBHelper db = new sqlDBHelper(this.__constr);
            try
            {
                NpgsqlCommand cmd = db.getCommandWithParams("DELETE FROM pasien WHERE id=@id");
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