using System.Collections.Generic;
using Millio.DataAccess;
using Millio.Models;

namespace Millio.Controllers
{
    public class KomoditasController : BaseController<Komoditas>
    {
        private readonly KomoditasRepository _repo = new KomoditasRepository();
        public override bool Validate(Komoditas k) => base.Validate(k) && !string.IsNullOrWhiteSpace(k.NamaKomoditas) && k.HargaPerKg >= 0 && k.BiayaGilingPerKg >= 0;
        public override List<Komoditas> GetAll() => _repo.GetAll();
        public override bool Create(Komoditas k) => Validate(k) && _repo.Create(k);
        public override bool Update(Komoditas k) => Validate(k) && _repo.Update(k);
        public override bool Delete(int id) => _repo.Delete(id);
    }
}
