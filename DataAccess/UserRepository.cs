using System;
using System.Collections.Generic;
using Npgsql;
using Millio.Models;

namespace Millio.DataAccess
{
    public class UserRepository : BaseRepository<User>
    {
        public User Login(string username, string password)
        {
            using (var conn = OpenConnection())
            using (var cmd = new NpgsqlCommand("SELECT id_users,username,password_hash,nama_lengkap,role,no_telp FROM users WHERE username=@u", conn))
            {
                cmd.Parameters.AddWithValue("@u", username);
                using (var r = cmd.ExecuteReader())
                    if (r.Read() && BCrypt.Net.BCrypt.Verify(password, r.GetString(2)))
                        return new User { IdUser = r.GetInt32(0), Username = r.GetString(1), NamaLengkap = r.GetString(3), Role = r.GetString(4), NoTelp = r.GetString(5) };
            }
            return null;
        }

        public override List<User> GetAll() => ExecuteQuery("SELECT id_users,username,nama_lengkap,role,no_telp FROM users ORDER BY id_users", r => new User { IdUser = r.GetInt32(0), Username = r.GetString(1), NamaLengkap = r.GetString(2), Role = r.GetString(3), NoTelp = r.GetString(4) });
        public int GetOperatorCount() => Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM users WHERE role='Operator'"));
        public override bool Create(User u) => false;
        public bool Create(User u, string password) => ExecuteNonQuery("INSERT INTO users(username,password_hash,nama_lengkap,role,no_telp) VALUES(@u,@p,@n,@r,@t)", new NpgsqlParameter("@u", u.Username), new NpgsqlParameter("@p", BCrypt.Net.BCrypt.HashPassword(password)), new NpgsqlParameter("@n", u.NamaLengkap), new NpgsqlParameter("@r", u.Role), new NpgsqlParameter("@t", u.NoTelp)) > 0;
        public override bool Update(User u) => ExecuteNonQuery("UPDATE users SET username=@u,nama_lengkap=@n,role=@r,no_telp=@t WHERE id_users=@id", new NpgsqlParameter("@u", u.Username), new NpgsqlParameter("@n", u.NamaLengkap), new NpgsqlParameter("@r", u.Role), new NpgsqlParameter("@t", u.NoTelp), new NpgsqlParameter("@id", u.IdUser)) > 0;
        public User GetByUsername(string username) { var list = ExecuteQuery("SELECT id_users,username,nama_lengkap,role,no_telp FROM users WHERE username=@u", r => new User { IdUser = r.GetInt32(0), Username = r.GetString(1), NamaLengkap = r.GetString(2), Role = r.GetString(3), NoTelp = r.GetString(4) }, new NpgsqlParameter("@u", username)); return list.Count > 0 ? list[0] : null; }
        public override bool Delete(int id) => ExecuteNonQuery("DELETE FROM users WHERE id_users=@id", new NpgsqlParameter("@id", id)) > 0;
        public bool ResetPassword(int id, string pwd) => ExecuteNonQuery("UPDATE users SET password_hash=@p WHERE id_users=@id", new NpgsqlParameter("@p", BCrypt.Net.BCrypt.HashPassword(pwd)), new NpgsqlParameter("@id", id)) > 0;
    }
}
