using System;
using System.Collections.Generic;
using Npgsql;
using Millio.Models;

namespace Millio.DataAccess
{
    public class PelangganRepository : BaseRepository<Pelanggan>
    {
        private Pelanggan Map(NpgsqlDataReader r) => new Pelanggan { IdPelanggan = r.GetInt32(0), Nama = r.GetString(1), NoTelp = r.GetString(2), Alamat = r.GetString(3), OperatorId = r.GetInt32(4) };
        public override List<Pelanggan> GetAll() => ExecuteQuery("SELECT id_pelanggan,nama,no_telp,alamat,operator_id FROM pelanggan ORDER BY nama", Map);
        public List<Pelanggan> GetByOperator(int opId) => ExecuteQuery("SELECT id_pelanggan,nama,no_telp,alamat,operator_id FROM pelanggan WHERE operator_id=@o ORDER BY nama", Map, new NpgsqlParameter("@o", opId));
        public int GetCountByOperator(int opId) => Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM pelanggan WHERE operator_id=@o", new NpgsqlParameter("@o", opId)));
        public override bool Create(Pelanggan p) => ExecuteNonQuery("INSERT INTO pelanggan(nama,no_telp,alamat,operator_id) VALUES(@n,@t,@a,@o)", new NpgsqlParameter("@n", p.Nama), new NpgsqlParameter("@t", p.NoTelp), new NpgsqlParameter("@a", p.Alamat), new NpgsqlParameter("@o", p.OperatorId)) > 0;
        public override bool Update(Pelanggan p) => ExecuteNonQuery("UPDATE pelanggan SET nama=@n,no_telp=@t,alamat=@a WHERE id_pelanggan=@id", new NpgsqlParameter("@n", p.Nama), new NpgsqlParameter("@t", p.NoTelp), new NpgsqlParameter("@a", p.Alamat), new NpgsqlParameter("@id", p.IdPelanggan)) > 0;
        public override bool Delete(int id) => ExecuteNonQuery("DELETE FROM pelanggan WHERE id_pelanggan=@id", new NpgsqlParameter("@id", id)) > 0;
    }
}
