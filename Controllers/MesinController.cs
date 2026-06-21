using System.Collections.Generic;
using Millio.DataAccess;
using Millio.Models;

namespace Millio.Controllers
{
    public class MesinController : BaseController<Mesin>
    {
        private readonly MesinRepository _repo = new MesinRepository();
        public override bool Validate(Mesin m) => base.Validate(m) && !string.IsNullOrWhiteSpace(m.NamaMesin);
        public override List<Mesin> GetAll() => _repo.GetAll();
        public List<Mesin> GetByOperator(int opId) => _repo.GetByOperator(opId);
        public List<Mesin> GetActiveByOperator(int opId) => _repo.GetActiveByOperator(opId);
        public override bool Create(Mesin m) => Validate(m) && _repo.Create(m);
        public override bool Update(Mesin m) => Validate(m) && _repo.Update(m);
        public override bool Delete(int id) => _repo.Delete(id);
    }
}
