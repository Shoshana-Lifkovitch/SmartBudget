using Repository.Entities;
using Service.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Interface
{
    public interface IMonthlyService
    {
        List<MonthlyBudgetDto> GetAll(); // לראות את כל הסיכומי
        MonthlyBudgetDto Add(MonthlyBudgetDto dto);
        void Delete(int id);
        MonthlyBudgetDto Update(int id, MonthlyBudgetDto dto);
        void UpdateBudgetLimit(int id, decimal budgetLimit);
        void UpdateSpentAmount(int userId, int categoryId, DateTime date, decimal amountToAdd);
        MonthlyBudgetDto GetById(int id);
        List<MonthlyBudgetDto> GetByUserId(int userId);
        void UpdateBudget(Expense expense, bool isDeletion = false);
    }
}
