using System;
using System.Collections.Generic;
using Npgsql;
using Millio.Models;

namespace Millio.DataAccess
{
    public class TransaksiRepository : BaseRepository<Transaksi>
    {
        private const string Sql = @"SELECT t.id_transaksi,t.operator_id,u.nama_lengkap,t.pelanggan_id,p.nama,t.komoditas_id,k.nama_komoditas,t.mesin_id,m.nama_mesin,t.berat_kg,t.total_biaya,t.tanggal_transaksi,t.keterangan FROM transaksi t JOIN users u ON t.operator_id=u.id_users JOIN pelanggan p ON t.pelanggan_id=p.id_pelanggan JOIN komoditas k ON t.komoditas_id=k.id_komoditas JOIN mesin m ON t.mesin_id=m.id_mesin";
        private Transaksi Map(NpgsqlDataReader r) => new Transaksi { IdTransaksi = r.GetInt32(0), OperatorId = r.GetInt32(1), NamaOperator = r.GetString(2), PelangganId = r.GetInt32(3), NamaPelanggan = r.GetString(4), KomoditasId = r.GetInt32(5), NamaKomoditas = r.GetString(6), MesinId = r.GetInt32(7), NamaMesin = r.GetString(8), BeratKg = r.GetDecimal(9), TotalBiaya = r.GetDecimal(10), TanggalTransaksi = r.GetDateTime(11), Keterangan = r.IsDBNull(12) ? "" : r.GetString(12) };
        public override List<Transaksi> GetAll() => ExecuteQuery(Sql + " ORDER BY t.tanggal_transaksi DESC", Map);
        public List<Transaksi> GetByOperator(int opId) => ExecuteQuery(Sql + " WHERE t.operator_id=@o ORDER BY t.tanggal_transaksi DESC", Map, new NpgsqlParameter("@o", opId));
        public List<Transaksi> GetAll3Months() => ExecuteQuery(Sql + " WHERE t.tanggal_transaksi>=CURRENT_DATE-INTERVAL '3 months' ORDER BY t.tanggal_transaksi DESC", Map);
        public int GetTotalCount() => Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM transaksi"));
        public int GetCountByOperator(int opId) => Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM transaksi WHERE operator_id=@o", new NpgsqlParameter("@o", opId)));
        public int GetTodayCountByOperator(int opId) => Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM transaksi WHERE operator_id=@o AND tanggal_transaksi::date=CURRENT_DATE", new NpgsqlParameter("@o", opId)));
        public override bool Create(Transaksi t) => ExecuteNonQuery("INSERT INTO transaksi(operator_id,pelanggan_id,komoditas_id,mesin_id,berat_kg,total_biaya,keterangan) VALUES(@op,@p,@k,@m,@b,@tot,@ket)", new NpgsqlParameter("@op", t.OperatorId), new NpgsqlParameter("@p", t.PelangganId), new NpgsqlParameter("@k", t.KomoditasId), new NpgsqlParameter("@m", t.MesinId), new NpgsqlParameter("@b", t.BeratKg), new NpgsqlParameter("@tot", t.TotalBiaya), new NpgsqlParameter("@ket", (object)t.Keterangan ?? DBNull.Value)) > 0;
        public override bool Update(Transaksi t) => ExecuteNonQuery("UPDATE transaksi SET pelanggan_id=@p,komoditas_id=@k,mesin_id=@m,berat_kg=@b,total_biaya=@tot,keterangan=@ket WHERE id_transaksi=@id", new NpgsqlParameter("@p", t.PelangganId), new NpgsqlParameter("@k", t.KomoditasId), new NpgsqlParameter("@m", t.MesinId), new NpgsqlParameter("@b", t.BeratKg), new NpgsqlParameter("@tot", t.TotalBiaya), new NpgsqlParameter("@ket", (object)t.Keterangan ?? DBNull.Value), new NpgsqlParameter("@id", t.IdTransaksi)) > 0;
        public override bool Delete(int id) => ExecuteNonQuery("DELETE FROM transaksi WHERE id_transaksi=@id", new NpgsqlParameter("@id", id)) > 0;
    }
}
