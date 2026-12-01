using Repository.Entities;
using Service.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Interface
{
    // חייב להיות public כדי שה-WebAPI יראה אותו
    public interface IExpenseService
    {

        List<ExpenseDto> GetAll();
        ExpenseDto GetById(int id);
        ExpenseDto Add(ExpenseDto expenseDto);
        void Update(int id, ExpenseDto expenseDto);
        void UpdateCategory(int id, int categoryId);
        void Delete(int id);
        void CreateExpenseFromInvoice(Invoice invoice, int? categoryId, string rawCategoryName);
    }
}
