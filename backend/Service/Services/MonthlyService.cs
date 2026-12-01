using AutoMapper;
using Repository.Entities;
using Repository.interfaces;
using Repository.Repositories;
using Service.Dto;
using Service.Interface;
using System.Collections.Generic;
using System.Linq;

namespace Service.Services
{
    public class MonthlyService : IMonthlyService
    {
        private readonly IRepository<MonthlyBudget> _repo;
        private readonly IMapper _map;
        private readonly MonthlyBudgetRepository _repo2;
        private readonly IRepository<User> _userRepo;
        private readonly IRepository<Category> _categoryRepo;
        private readonly IAlertService _alertService;
        private readonly IRepository<Expense> _expenseRepo; // שינוי מ-Invoice ל-Expense

        public MonthlyService(
            IRepository<MonthlyBudget> r,
            IMapper m,
            IRepository<User> userRepo,
            MonthlyBudgetRepository repo2,
            IRepository<Category> categoryRepo,
            IAlertService alertService,
            IRepository<Expense> expenseRepo)
        {
            _repo = r;
            _map = m;
            _repo2 = repo2;
            _userRepo = userRepo;
            _categoryRepo = categoryRepo;
            _alertService = alertService;
            _expenseRepo = expenseRepo;
        }

        public MonthlyBudgetDto Add(MonthlyBudgetDto dto)
        {
            // 1. בדיקת קיום משתמש
            var user = _userRepo.GetById(dto.UserId);
            if (user == null) throw new Exception("User not found");

            // 2. מיפוי ל-Entity
            var entity = _map.Map<MonthlyBudget>(dto);

            // 3. קריאה לפונקציה החדשה לחישוב סכום החשבוניות הקיימות
            entity.TotalSpentSoFar = CalculateInitialSpent(dto.UserId, dto.CategoryId, dto.Month, dto.Year);

            // 4. חישוב הסכום המוגבל בשקלים (לצורך שמירה ב-CalculatedAmount)
            if (user.MonthlyIncome > 0)
            {
                entity.CalculatedAmount = (entity.BudgetLimit / 100) * user.MonthlyIncome;
            }

            // 5. שמירה בבסיס הנתונים
            var result = _repo.AddItem(entity);

            // 6. בדיקה האם כבר עכשיו חרג מהתקציב ושליחת התראה במידת הצורך
            CheckAndTriggerAlerts(result, user);

            return _map.Map<MonthlyBudgetDto>(result);
        }
        public void UpdateBudget(Expense expense, bool isDeletion = false)
        {
            // 1. מחפשים את התקציב המתאים
            var budget = _repo.GetAll().FirstOrDefault(b =>
                b.CategoryId == expense.CategoryId &&
                b.Month == expense.TransactionDate.Month &&
                b.Year == expense.TransactionDate.Year);

            if (budget != null)
            {
                // 2. עדכון הסכום: אם זו מחיקה - מחסירים, אם זו הוספה - מוסיפים
                if (isDeletion)
                {
                    budget.TotalSpentSoFar -= expense.FinalAmount;
                }
                else
                {
                    budget.TotalSpentSoFar += expense.FinalAmount;
                }

                // וידוא שהסכום לא יורד מתחת ל-0 בטעות
                if (budget.TotalSpentSoFar < 0) budget.TotalSpentSoFar = 0;

                // 3. שמירה
                _repo.UpdateItem(budget.Id, budget);
            }
        }

        // --- הפונקציה החדשה שביקשת ---
        private decimal CalculateInitialSpent(int userId, int categoryId, int month, int year)
        {
            return _expenseRepo.GetAll()
                .Where(exp => exp.UserId == userId &&
                              exp.CategoryId == categoryId &&
                              exp.TransactionDate.Month == month &&
                              // בדיקה מול שנה מלאה או מקוצרת
                              (exp.TransactionDate.Year == year || exp.TransactionDate.Year % 100 == year))
                .Sum(exp => exp.FinalAmount);
        }

        // פונקציית עזר לבדיקת חריגות והתראות
        private void CheckAndTriggerAlerts(MonthlyBudget budget, User user)
        {
            decimal limitInShekels = (budget.BudgetLimit / 100) * user.MonthlyIncome;
            if (limitInShekels <= 0) return;

            decimal percentage = (budget.TotalSpentSoFar / limitInShekels) * 100;
            var categoryName = _categoryRepo.GetById(budget.CategoryId)?.Name ?? "כללי";

            if (percentage >= 100)
            {
                _alertService.CreateBudgetExceededAlert(user.Id, categoryName, budget.TotalSpentSoFar, limitInShekels);
            }
            else if (percentage >= 90)
            {
                _alertService.CreateBudgetWarningAlert(user.Id, categoryName, (int)percentage);
            }
        }
    
// מחיקת תקציב
        public void Delete(int id)
        {
            _repo.DeleteItem(id);
        }
        public MonthlyBudgetDto Update(int id, MonthlyBudgetDto dto)
        {
            // 1. מיפוי ה-DTO לישות (Entity) של בסיס הנתונים
            var entity = _map.Map<MonthlyBudget>(dto);

            // 2. קריאה ל-Repository לעדכון האובייקט לפי ה-ID
            var updatedEntity = _repo.UpdateItem(id, entity);

            // 3. החזרת הנתון המעודכן כ-DTO
            return _map.Map<MonthlyBudgetDto>(updatedEntity);
        }

        public void UpdateBudgetLimit(int id, decimal budgetLimitPercentage)
        {
            // 1. נשלוף את התקציב הקיים כדי לדעת מי המשתמש שלו
            var budget = _repo.GetById(id);
            if (budget == null)
                throw new Exception("budget not found");
            

            // 3. חישוב התקציב (אחוז מתוך ההכנסה)
            var updateInfo = new MonthlyBudget { BudgetLimit = budgetLimitPercentage };

            // 4. עדכון
            _repo2.UpdateLimitItem(id, updateInfo);
        }
        public List<MonthlyBudgetDto> GetAll()
        {
            // 1. שליפת כל התקציבים מה-DB
            var budgets = _repo.GetAll();

            // 2. מיפוי ראשוני ל-DTO
            var dtos = _map.Map<List<MonthlyBudgetDto>>(budgets);

            // 3. מעבר על כל DTO וחישוב הסכום שלו
            foreach (var dto in dtos)
            {
                var user = _userRepo.GetById(dto.UserId);
                if (user != null && user.MonthlyIncome > 0)
                {
                    dto.CalculatedAmount = (dto.BudgetLimit / 100) * user.MonthlyIncome;
                }
            }

            return dtos;
        }
        public List<MonthlyBudgetDto> GetByUserId(int userId)
        {
            var userBudgets = _repo.GetAll().Where(b => b.UserId == userId).ToList();

            // שליפת כל הקטגוריות כדי להצמיד שמות
            var allCategories = _categoryRepo.GetAll();
            var user = _userRepo.GetById(userId);

            var dtos = userBudgets.Select(b => new MonthlyBudgetDto
            {
                Id = b.Id,
                UserId = b.UserId,
                CategoryId = b.CategoryId,
                BudgetLimit = b.BudgetLimit,
                TotalSpentSoFar = b.TotalSpentSoFar,
                Month = b.Month,
                Year = b.Year,
                CalculatedAmount = b.CalculatedAmount,

                // כאן אנחנו מביאים את השם ידנית בלי Include
                CategoryName = allCategories.FirstOrDefault(c => c.Id == b.CategoryId)?.Name ?? "כללי"
            }).ToList();
            return dtos;
        }
        public void UpdateSpentAmount(int userId, int categoryId, DateTime date, decimal amountToAdd)
        {
            // 1. שליפת התקציב כולל המשתמש (כדי לקבל את המשכורת שלו לחישוב)
            var budget = _repo.GetAll().FirstOrDefault(b =>
                b.UserId == userId &&
                b.CategoryId == categoryId &&
                b.Month == date.Month &&
                (b.Year == date.Year || b.Year == (date.Year % 100)));

            if (budget == null) return;

            // 2. שליפת המשתמש (אם הוא לא נטען אוטומטית ב-budget)
            var user = _userRepo.GetById(userId);
            if (user == null || user.MonthlyIncome <= 0) return;

            // 3. חישוב המגבלה בשקלים (אחוז מתוך המשכורת)
            // אם BudgetLimit הוא 20, אז: (20 / 100) * 5000 = 1000 ש"ח
            decimal limitInShekels = (budget.BudgetLimit / 100) * user.MonthlyIncome;

            // 4. שמירת מצב קודם ועדכון
            decimal oldSpent = budget.TotalSpentSoFar;
            budget.TotalSpentSoFar += amountToAdd;

            _repo.UpdateItem(budget.Id, budget);

            // 5. בדיקת התראות מול ה-limit בשקלים
            if (limitInShekels > 0)
            {
                decimal oldPercentage = (oldSpent / limitInShekels) * 100;
                decimal newPercentage = (budget.TotalSpentSoFar / limitInShekels) * 100;

                var categoryName = _categoryRepo.GetById(categoryId)?.Name ?? "כללי";

                if (oldPercentage < 100 && newPercentage >= 100)
                {
                    _alertService.CreateBudgetExceededAlert(userId, categoryName, budget.TotalSpentSoFar, limitInShekels);
                }
                else if (oldPercentage < 90 && newPercentage >= 90)
                {
                    _alertService.CreateBudgetWarningAlert(userId, categoryName, (int)newPercentage);
                }

            }
        }

        public MonthlyBudgetDto GetById(int id)
        {
            var budget = _repo.GetById(id);
            if (budget == null) return null;

            // שליפת המשתמש כדי לקבל את ההכנסה שלו
            var user = _userRepo.GetById(budget.UserId);

            var dto = _map.Map<MonthlyBudgetDto>(budget);

            if (user != null && user.MonthlyIncome > 0)
            {
                // החישוב: (אחוז / 100) * הכנסה
                dto.CalculatedAmount = (budget.BudgetLimit / 100) * user.MonthlyIncome;
            }

            return dto;
        }
    }
}
