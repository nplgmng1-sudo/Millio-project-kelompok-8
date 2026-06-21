using System.Collections.Generic;
using Millio.DataAccess;
using Millio.Models;

namespace Millio.Controllers
{
    public class TransaksiController : BaseController<Transaksi>
    {
        private readonly TransaksiRepository _repo = new TransaksiRepository();
        public override bool Validate(Transaksi t) => base.Validate(t) && t.BeratKg > 0 && t.PelangganId > 0 && t.KomoditasId > 0 && t.MesinId > 0;
        public decimal HitungTotalBiaya(decimal berat, decimal biayaPerKg) => berat * biayaPerKg;
        public override List<Transaksi> GetAll() => _repo.GetAll();
        public List<Transaksi> GetByOperator(int opId) => _repo.GetByOperator(opId);
        public List<Transaksi> GetAll3Months() => _repo.GetAll3Months();
        public int GetTotalCount() => _repo.GetTotalCount();
        public int GetCountByOperator(int opId) => _repo.GetCountByOperator(opId);
        public int GetTodayCountByOperator(int opId) => _repo.GetTodayCountByOperator(opId);
        public override bool Create(Transaksi t) => Validate(t) && _repo.Create(t);
        public override bool Update(Transaksi t) => Validate(t) && _repo.Update(t);
        public override bool Delete(int id) => _repo.Delete(id);
    }
}
