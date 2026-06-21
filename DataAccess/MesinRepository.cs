using System.Collections.Generic;
using Npgsql;
using Millio.Models;

namespace Millio.DataAccess
{
    public class MesinRepository : BaseRepository<Mesin>
    {
        private Mesin Map(NpgsqlDataReader r) => new Mesin { IdMesin = r.GetInt32(0), OperatorId = r.GetInt32(1), NamaMesin = r.GetString(2), KapasitasKg = r.GetInt32(3), Status = r.GetString(4) };
        public override List<Mesin> GetAll() => ExecuteQuery("SELECT id_mesin,operator_id,nama_mesin,kapasitas_kg,status FROM mesin ORDER BY id_mesin", Map);
        public List<Mesin> GetByOperator(int opId) => ExecuteQuery("SELECT id_mesin,operator_id,nama_mesin,kapasitas_kg,status FROM mesin WHERE operator_id=@o ORDER BY id_mesin", Map, new NpgsqlParameter("@o", opId));
        public List<Mesin> GetActiveByOperator(int opId) => ExecuteQuery("SELECT id_mesin,operator_id,nama_mesin,kapasitas_kg,status FROM mesin WHERE operator_id=@o AND status='Aktif' ORDER BY id_mesin", Map, new NpgsqlParameter("@o", opId));
        public override bool Create(Mesin m) => ExecuteNonQuery("INSERT INTO mesin(operator_id,nama_mesin,kapasitas_kg,status) VALUES(@o,@n,@k,@s)", new NpgsqlParameter("@o", m.OperatorId), new NpgsqlParameter("@n", m.NamaMesin), new NpgsqlParameter("@k", m.KapasitasKg), new NpgsqlParameter("@s", m.Status)) > 0;
        public override bool Update(Mesin m) => ExecuteNonQuery("UPDATE mesin SET nama_mesin=@n,kapasitas_kg=@k,status=@s WHERE id_mesin=@id", new NpgsqlParameter("@n", m.NamaMesin), new NpgsqlParameter("@k", m.KapasitasKg), new NpgsqlParameter("@s", m.Status), new NpgsqlParameter("@id", m.IdMesin)) > 0;
        public override bool Delete(int id) => ExecuteNonQuery("DELETE FROM mesin WHERE id_mesin=@id", new NpgsqlParameter("@id", id)) > 0;
    }
}
