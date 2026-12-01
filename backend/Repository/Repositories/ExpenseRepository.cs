using Repository.Entities;
using Repository.interfaces;
using System.Collections.Generic;
using System.Linq;

namespace Repository.Repositories
{
    public class ExpenseRepository : IRepository<Expense>
    {
        private readonly IContext _context;
        public ExpenseRepository(IContext context) => _context = context;

        public List<Expense> GetAll() => _context.Expenses.ToList();
        public Expense GetById(int id) => _context.Expenses.FirstOrDefault(x => x.Id == id);

        public Expense AddItem(Expense item)
        {
            _context.Expenses.Add(item);
            _context.save();
            return item;
        }

        public Expense UpdateItem(int id, Expense item)
        {
            var existing = GetById(id);
            if (existing != null)
            {
                existing.CategoryId = item.CategoryId;
           
                _context.save();
            }
            return existing;
        }

        public void DeleteItem(int id)
        {
            var item = GetById(id);
            if (item != null)
            {
                _context.Expenses.Remove(item);
                _context.save();
            }
        }
    }
}