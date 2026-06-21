using System.Collections.Generic;
using Millio.DataAccess;
using Millio.Models;

namespace Millio.Controllers
{
    public class UserController : BaseController<User>
    {
        private readonly UserRepository _repo = new UserRepository();
        public override bool Validate(User u) => base.Validate(u) && !string.IsNullOrWhiteSpace(u.Username) && !string.IsNullOrWhiteSpace(u.NamaLengkap);
        public override List<User> GetAll() => _repo.GetAll();
        public int GetOperatorCount() => _repo.GetOperatorCount();
        public override bool Create(User u) => false;
        public bool Create(User u, string pwd) => Validate(u) && !string.IsNullOrWhiteSpace(pwd) && _repo.Create(u, pwd);
        public override bool Update(User u) => Validate(u) && _repo.Update(u);
        public override bool Delete(int id) => _repo.Delete(id);
        public User GetByUsername(string username) => _repo.GetByUsername(username);
        public bool ResetPassword(int id, string pwd) => !string.IsNullOrWhiteSpace(pwd) && _repo.ResetPassword(id, pwd);
    }
}
