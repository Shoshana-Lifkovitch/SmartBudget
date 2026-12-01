using Repository.Entities;
using Repository.interfaces;
using System.Collections.Generic;
using System.Linq;

namespace Repository.Repositories
{
    public class UserRepository : IRepository<User>
    {
        private readonly IContext _context;
        public UserRepository(IContext context) => _context = context;

        public List<User> GetAll() => _context.Users.ToList();
        public User GetById(int id) => _context.Users.FirstOrDefault(x => x.Id == id);

        public User AddItem(User item)
        {
            _context.Users.Add(item);
            _context.save();
            return item;
        }

        public User UpdateItem(int id, User item)
        {
            var user = GetById(id);
            if (user != null)
            {
                user.MonthlyIncome = item.MonthlyIncome;
                _context.save();
            }
            return user;
        }

        public void DeleteItem(int id)
        {
            var user = GetById(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.save();
            }
        }
    }
}