using Npgsql;
using KlinikAPI.Helpers;

namespace KlinikAPI.Models
{
    public class DokterContext
    {
        private string __constr;
        private string __ErrorMsg;

        public DokterContext(string pConstr) { __constr = pConstr; }

        public List<Dokter> ListDokter()
        {
            List<Dokter> list = new List<Dokter>();
            string query = @"SELECT id, nama, spesialisasi, no_telepon, email FROM dokter ORDER BY id";
            sqlDBHelper db = new sqlDBHelper(this.__constr);
            try
            {
                NpgsqlCommand cmd = db.getCommand(query);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Dokter()
                    {
                        id = int.Parse(reader["id"].ToString()),
                        nama = reader["nama"].ToString(),
                        spesialisasi = reader["spesialisasi"].ToString(),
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

        public Dokter GetDokter(int id)
        {
            Dokter dokter = null;
            string query = string.Format(@"SELECT id, nama, spesialisasi, no_telepon, email FROM dokter WHERE id={0}", id);
            sqlDBHelper db = new sqlDBHelper(this.__constr);
            try
            {
                NpgsqlCommand cmd = db.getCommand(query);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    dokter = new Dokter()
                    {
                        id = int.Parse(reader["id"].ToString()),
                        nama = reader["nama"].ToString(),
                        spesialisasi = reader["spesialisasi"].ToString(),
                        no_telepon = reader["no_telepon"].ToString(),
                        email = reader["email"].ToString()
                    };
                }
                cmd.Dispose();
                db.closeConnection();
            }
            catch (Exception ex) { __ErrorMsg = ex.Message; }
            return dokter;
        }

        public bool TambahDokter(Dokter dokter)
        {
            sqlDBHelper db = new sqlDBHelper(this.__constr);
            try
            {
                NpgsqlCommand cmd = db.getCommandWithParams(
                    "INSERT INTO dokter (nama, spesialisasi, no_telepon, email) VALUES (@nama, @spesialisasi, @no_telepon, @email)");
                cmd.Parameters.AddWithValue("@nama", dokter.nama);
                cmd.Parameters.AddWithValue("@spesialisasi", dokter.spesialisasi);
                cmd.Parameters.AddWithValue("@no_telepon", dokter.no_telepon ?? "");
                cmd.Parameters.AddWithValue("@email", dokter.email ?? "");
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                db.closeConnection();
                return true;
            }
            catch (Exception ex) { __ErrorMsg = ex.Message; return false; }
        }

        public bool UpdateDokter(Dokter dokter)
        {
            sqlDBHelper db = new sqlDBHelper(this.__constr);
            try
            {
                NpgsqlCommand cmd = db.getCommandWithParams(
                    "UPDATE dokter SET nama=@nama, spesialisasi=@spesialisasi, no_telepon=@no_telepon, email=@email, updated_at=CURRENT_TIMESTAMP WHERE id=@id");
                cmd.Parameters.AddWithValue("@nama", dokter.nama);
                cmd.Parameters.AddWithValue("@spesialisasi", dokter.spesialisasi);
                cmd.Parameters.AddWithValue("@no_telepon", dokter.no_telepon ?? "");
                cmd.Parameters.AddWithValue("@email", dokter.email ?? "");
                cmd.Parameters.AddWithValue("@id", dokter.id);
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                db.closeConnection();
                return true;
            }
            catch (Exception ex) { __ErrorMsg = ex.Message; return false; }
        }

        public bool HapusDokter(int id)
        {
            sqlDBHelper db = new sqlDBHelper(this.__constr);
            try
            {
                NpgsqlCommand cmd = db.getCommandWithParams("DELETE FROM dokter WHERE id=@id");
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