
using AutoMapper;
using Repository.Entities;
using Repository.interfaces;
using Repository.Repositories;
using Service.Dto;
using Service.Interface;
using System.Collections.Generic;
namespace Service.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly CategoryRepository _repo2;
        private readonly IRepository<Category> _repo;
        private readonly IMapper _map;
        private readonly GoogleAIClient _aiClient;
        private readonly IRepository<Expense> _expenseRepo; // להוסיף
        private readonly IRepository<VendorRule> _vendorRuleRepo;// 1. הוספת הלקוח של ה-AI

        public CategoryService(IRepository<Expense> expenseRepo, IRepository<VendorRule> vendorRuleRepo,IRepository<Category> r, IMapper m, GoogleAIClient aiClient, CategoryRepository repo2)
        {
            _repo = r;
            _map = m;
            _aiClient = aiClient; // 2. אתחול הלקוח
            _repo2 = repo2;
            _vendorRuleRepo = vendorRuleRepo;
            _expenseRepo = expenseRepo;
        }

        public List<CategoryDto> GetAll() => _map.Map<List<CategoryDto>>(_repo.GetAll());
        public CategoryDto GetById(int id) => _map.Map<CategoryDto>(_repo.GetById(id));
        public CategoryDto Add(CategoryDto d) { var e = _map.Map<Category>(d); _repo.AddItem(e); return _map.Map<CategoryDto>(e); }
        // הפונקציה המעודכנת
        public CategoryDto Update(int id, CategoryDto d)
        {
            // 1. מיפוי ה-DTO ל-Entity
            var entity = _map.Map<Category>(d);

            // 2. עדכון ב-Repository
            _repo.UpdateItem(id, entity);

            // 3. החזרת האובייקט המעודכן (אחרי שה-ID והשינויים הוזנו)
            return _map.Map<CategoryDto>(entity);
        }
        public void Delete(int id)
        {
            // 1. בדיקה מול טבלת הוצאות (Expenses)
            // ודאי שב-Expense ה-Property נקרא CategoryId (זה הסטנדרט)
            var hasExpenses = _expenseRepo.GetAll().Any(e => e.CategoryId == id);
            if (hasExpenses)
            {
                throw new Exception("לא ניתן למחוק את הקטגוריה כיוון שקיימות הוצאות המשויכות אליה.");
            }

            // 2. בדיקה מול חוקי ספקים (VendorRules)
            // תיקון השגיאה: שימוש ב-MappedCategoryId במקום CategoryId
            var hasRules = _vendorRuleRepo.GetAll().Any(r => r.MappedCategoryId == id);
            if (hasRules)
            {
                throw new Exception("לא ניתן למחוק את הקטגוריה כיוון שהיא מוגדרת בחוקי סיווג של ספקים.");
            }

            // 3. אם הכל תקין, מוחקים את הקטגוריה
            _repo.DeleteItem(id);
        }

        //3. המימוש של פונקציית הניבוי
        // 3. המימוש המעודכן - פשוט מוצא ID לפי שם
        public async Task<int?> PredictCategoryAsync(string predictedName, List<Category> categories)
        {
            if (string.IsNullOrEmpty(predictedName) || categories == null || !categories.Any())
                return null;

            try
            {
                // חיפוש ה-ID של הקטגוריה לפי השם שהחזיר ה-AI (השם כבר אצלנו ביד)
                var matchedCategory = categories.FirstOrDefault(c =>
          c.Name.Trim().Equals(predictedName.Trim(), StringComparison.OrdinalIgnoreCase));

                return matchedCategory?.Id;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Category Match Error] {ex.Message}");
                return null;
            }
        }

        public List<CategoryDto> GetByUserId(int id)
        {
            // אנחנו מניחים שה-repo הוא ספציפי לקטגוריות
            var categories = _repo2.GetByUserId(id);
            return _map.Map<List<CategoryDto>>(categories);
        }




    }
}