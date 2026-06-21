using Millio.DataAccess;
using Millio.Models;
using System.Collections.Generic;

namespace Millio.Controllers
{
    public class AuthController : BaseController<User>
    {
        private readonly UserRepository _repo = new UserRepository();
        private readonly DatabaseHelper _db = new DatabaseHelper();
        public void InitializeSystem() { _db.InitializeDatabase(); _db.SeedAdmin(); _db.FixSequences(); }
        public User Login(string username, string password) => string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password) ? null : _repo.Login(username, password);
        public override List<User> GetAll() => _repo.GetAll();
        public override bool Create(User u) => false;
        public override bool Update(User u) => false;
        public override bool Delete(int id) => false;
    }
}
