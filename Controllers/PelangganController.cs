using System.Collections.Generic;
using Millio.DataAccess;
using Millio.Models;

namespace Millio.Controllers
{
    public class PelangganController : BaseController<Pelanggan>
    {
        private readonly PelangganRepository _repo = new PelangganRepository();
        public override bool Validate(Pelanggan p) => base.Validate(p) && !string.IsNullOrWhiteSpace(p.Nama);
        public override List<Pelanggan> GetAll() => _repo.GetAll();
        public List<Pelanggan> GetByOperator(int opId) => _repo.GetByOperator(opId);
        public int GetCountByOperator(int opId) => _repo.GetCountByOperator(opId);
        public override bool Create(Pelanggan p) => Validate(p) && _repo.Create(p);
        public override bool Update(Pelanggan p) => Validate(p) && _repo.Update(p);
        public override bool Delete(int id) => _repo.Delete(id);
    }
}
