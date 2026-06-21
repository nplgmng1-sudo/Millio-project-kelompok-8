using System.Collections.Generic;
using Npgsql;
using Millio.Models;

namespace Millio.DataAccess
{
    public class KomoditasRepository : BaseRepository<Komoditas>
    {
        public override List<Komoditas> GetAll() => ExecuteQuery("SELECT id_komoditas,nama_komoditas,satuan,harga_per_kg,biaya_giling_per_kg,updated_at FROM komoditas ORDER BY id_komoditas", 
            r => new Komoditas { IdKomoditas = r.GetInt32(0), NamaKomoditas = r.GetString(1), Satuan = r.GetString(2), HargaPerKg = r.GetDecimal(3), BiayaGilingPerKg = r.GetDecimal(4), UpdatedAt = r.GetDateTime(5) });

        public override bool Create(Komoditas k) => ExecuteNonQuery("INSERT INTO komoditas(nama_komoditas,satuan,harga_per_kg,biaya_giling_per_kg) VALUES(@n,@s,@h,@b)",
            new NpgsqlParameter("@n", k.NamaKomoditas), new NpgsqlParameter("@s", k.Satuan), new NpgsqlParameter("@h", k.HargaPerKg), new NpgsqlParameter("@b", k.BiayaGilingPerKg)) > 0;

        public override bool Update(Komoditas k) => ExecuteNonQuery("UPDATE komoditas SET nama_komoditas=@n,satuan=@s,harga_per_kg=@h,biaya_giling_per_kg=@b,updated_at=CURRENT_TIMESTAMP WHERE id_komoditas=@id",
            new NpgsqlParameter("@n", k.NamaKomoditas), new NpgsqlParameter("@s", k.Satuan), new NpgsqlParameter("@h", k.HargaPerKg), new NpgsqlParameter("@b", k.BiayaGilingPerKg), new NpgsqlParameter("@id", k.IdKomoditas)) > 0;

        public override bool Delete(int id) => ExecuteNonQuery("DELETE FROM komoditas WHERE id_komoditas=@id", new NpgsqlParameter("@id", id)) > 0;
    }
}
