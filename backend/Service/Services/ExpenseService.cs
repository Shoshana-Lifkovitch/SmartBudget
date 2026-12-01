using AutoMapper;
using Repository.Entities;
using Repository.interfaces;
using Service.Dto;
using Service.Interface;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
namespace Service.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly IRepository<Expense> _repo;
        private readonly IRepository<Invoice> _invoiceRepo;// הוספת השדה
        private readonly IMapper _map;
        private readonly IRepository<MonthlyBudget> _budgetRepo; // תוס
        private readonly IAlertService _alertService;
        private readonly IRepository<Category> _categoryRepo;
        private readonly IMonthlyService _monthlyService;
        // תוס


        // עדכון הקונסטרקטור
        public ExpenseService(IMonthlyService monthlyService,IRepository<Expense> repo, IAlertService alertService, IRepository<Invoice> invoiceRepo, IMapper map, IRepository<MonthlyBudget> budgetRepo, IRepository<Category> categoryRepo)
        {
            _monthlyService = monthlyService;
            _repo = repo;
            _budgetRepo = budgetRepo;
            _invoiceRepo = invoiceRepo;
            _map = map;
            _alertService = alertService;
            _categoryRepo = categoryRepo;
        }
        

        // עכשיו את יכולה להשתמש ב-_invoiceRepo בתוך הפונקציות


        // חשוב להוסיף את ה-Using הזה

        public List<ExpenseDto> GetAll()
        {
            // 1. שליפת כל הנתונים מה-Repos (כולם מחזירים List)
            var expenseEntities = _repo.GetAll();
            var invoices = _invoiceRepo.GetAll();
            var categories = _categoryRepo.GetAll(); // שליפת כל הקטגוריות

            // 2. מיפוי ל-DTO (בשלב זה VendorName ו-CategoryName ריקים)
            var dtos = _map.Map<List<ExpenseDto>>(expenseEntities);

            // 3. השלמת מידע ידנית
            foreach (var dto in dtos)
            {
                // הצמדת שם ספק מהחשבונית
                var relatedInvoice = invoices.FirstOrDefault(i => i.Id == dto.InvoiceId);
                dto.VendorName = relatedInvoice != null ? relatedInvoice.VendorName : "הוצאה ידנית";

                // הצמדת שם קטגוריה מהטבלה
                var relatedCategory = categories.FirstOrDefault(c => c.Id == dto.CategoryId);
                dto.CategoryName = relatedCategory != null ? relatedCategory.Name : "ללא קטגוריה";
            }

            return dtos;
        }

        public ExpenseDto GetById(int id)
        {
            var entity = _repo.GetById(id);
            return _map.Map<ExpenseDto>(entity);
        }
        private void CheckAndAlertBudget(MonthlyBudget budget, string categoryName)
        {
            if (budget == null) return;

            // 1. חישוב אחוז הניצול (כמה אחוז מהתקציב נוצל עד כה)
            // הערה: בגלל שזה decimal, אנחנו כופלים ב-100 כדי לקבל אחוז שלם
            decimal usagePercentage = (budget.TotalSpentSoFar / budget.CalculatedAmount) * 100;

            // 2. לוגיקת ההתראות
            if (usagePercentage >= 100)
            {
                // חריגה מלאה
                _alertService.CreateBudgetExceededAlert(budget.UserId, categoryName, budget.TotalSpentSoFar, budget.CalculatedAmount);
            }
            else if (usagePercentage >= 90)
            {
                // אזהרה לפני חריגה
                _alertService.CreateBudgetWarningAlert(budget.UserId, categoryName, (int)usagePercentage);
            }
        }
        public void CreateExpenseFromInvoice(Invoice invoice, int? categoryId, string rawCategoryName)
        {
            // 1. יצירת ישות ההוצאה
            var newExpense = new Expense
            {
                UserId = invoice.UserId,
                CategoryId = categoryId,
                FinalAmount = invoice.TotalAmount,
                TransactionDate = invoice.InvoiceDate,
                InvoiceId = invoice.Id,
                IsAutoCategorized = categoryId.HasValue,
                RawCategoryFromApi = rawCategoryName ?? "Not Identified",
                UserNote = categoryId.HasValue ? $"סריקה אוטומטית: {invoice.VendorName}" : "ממתין לסיווג ידני"
            };

            _repo.AddItem(newExpense);

            // 2. עדכון תקציב חודשי והתראות חריגה (רק אם זוהתה קטגוריה)
            if (categoryId.HasValue)
            {
                // הפונקציה הזו כבר מטפלת בבדיקת ה-90% וה-100%
                _monthlyService.UpdateSpentAmount(
                    invoice.UserId,
                    categoryId.Value,
                    invoice.InvoiceDate,
                    invoice.TotalAmount
                );
            }
        }
        public ExpenseDto Add(ExpenseDto expenseDto)
        {
            // 1. מיפוי ל-Entity
            var entity = _map.Map<Expense>(expenseDto);

            // 2. בדיקה: האם ההוצאה הזו הגיעה מחשבונית?
            if (entity.InvoiceId.HasValue)
            {
                // אפשר לשלוף את נתוני החשבונית כדי להשלים נתונים אוטומטית
                var invoice = _invoiceRepo.GetById(entity.InvoiceId.Value);
                if (invoice != null)
                {
                    entity.FinalAmount = invoice.TotalAmount; // לקיחת הסכום מהחשבונית
                    entity.TransactionDate = invoice.InvoiceDate; // לקיחת התאריך מהחשבונית
                }
            }

            // 3. שמירת ההוצאה
            var result = _repo.AddItem(entity);

            // 4. עדכון התקציב החודשי (כמו שהסברתי קודם)
            _monthlyService.UpdateBudget(entity);

            return _map.Map<ExpenseDto>(result);
        }
        public void Update(int id, ExpenseDto expenseDto)
        {
            // ממפים את ה-DTO לישות (Entity)
            var entity = _map.Map<Expense>(expenseDto);

            // קוראים ל-Repository שמעדכן רק את ה-CategoryId
            _repo.UpdateItem(id, entity);
        }
        public void UpdateCategory(int id, int categoryId)
        {
            // שולפים את הישות מה-Repository
            var entity = _repo.GetById(id);

            if (entity != null)
            {
                // מעדכנים רק את השדה המבוקש
                entity.CategoryId = categoryId;

                // קוראים ל-Update של ה-Repository שכולל SaveChanges
                _repo.UpdateItem(id, entity);
            }
        }
        public void Delete(int id)
        {
            // 1. שליפת ההוצאה לפני המחיקה כדי לדעת מה היה הסכום והקטגוריה שלה
            var expense = _repo.GetById(id);

            if (expense != null)
            {
                // 2. עדכון התקציב (הפחתת הסכום)
                _monthlyService.UpdateBudget(expense, isDeletion: true);

                // 3. מחיקה פיזית של ההוצאה
                _repo.DeleteItem(id);
            }
        }
    }
}
