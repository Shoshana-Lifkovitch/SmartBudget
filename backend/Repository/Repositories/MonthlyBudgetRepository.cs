using Repository.Entities;
using Repository.interfaces;
using System.Collections.Generic;
using System.Linq;

namespace Repository.Repositories
{
    public class MonthlyBudgetRepository : IRepository<MonthlyBudget>
    {
        private readonly IContext _context;
        private readonly UserRepository user;

        public MonthlyBudgetRepository(IContext context) => _context = context;

        public List<MonthlyBudget> GetAll() => _context.MonthlyBudgets.ToList();

        public MonthlyBudget GetById(int id) => _context.MonthlyBudgets.FirstOrDefault(x => x.Id == id);

        public MonthlyBudget AddItem(MonthlyBudget item)
        {
            _context.MonthlyBudgets.Add(item);
            _context.save();
            return item;
        }

        public MonthlyBudget UpdateItem(int id, MonthlyBudget item)
        {
            var budget = GetById(id);
            if (budget != null)
            {
                budget.BudgetLimit = item.BudgetLimit;
                budget.TotalSpentSoFar = item.TotalSpentSoFar;
                _context.save();
            }
            return budget;
        }

        public void DeleteItem(int id)
        {
            var budget = GetById(id);
            if (budget != null)
            {
                _context.MonthlyBudgets.Remove(budget);
                _context.save();
            }
        }
        public MonthlyBudget UpdateLimitItem(int id, MonthlyBudget item)
        {
            var rule = GetById(id);
            if (rule != null)
            {
                rule.BudgetLimit = item.BudgetLimit;
                rule.CalculatedAmount = item.CalculatedAmount;
                _context.save();
            }
            return rule;
        }
    }
}