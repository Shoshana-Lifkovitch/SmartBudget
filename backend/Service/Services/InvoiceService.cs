using AutoMapper;
using Microsoft.AspNetCore.Http;
using Repository.Entities;
using Repository.interfaces;
using Repository.Repositories;
using Service.Dto;
using Service.Interface;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Service.Dto;
using System.Numerics;
using Service.Services;


namespace Service.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IRepository<Invoice> _repo;
        private readonly IRepository<Expense> _expenseRepo;
        private readonly IRepository<MonthlyBudget> _monthlyBudgetRepo;
        private readonly IExpenseService _expenseService;
        private readonly ICategoryService _categoryService;
        private readonly IMapper _map;
        private readonly GoogleAIClient _aiClient;
        private readonly IRepository<Category> _categoryRepo;
        private readonly IRepository<VendorRule> _vendorRuleRepo;
        private readonly IAlertService _alertService;// הוסיפי את זה למעלה
        private readonly IMonthlyService _monthlyService;

        public InvoiceService(
            IRepository<Invoice> repo,
            IRepository<Expense> expenseRepo,
            ICategoryService categoryService,
            IMapper map,
            IRepository<Category> categoryRepo,
            IRepository<MonthlyBudget> monthlyBudgetRepo,
            IRepository<VendorRule> vendorRuleRepo, // הזרקה כאן
            IExpenseService expenseService,
            IMonthlyService monthlyService,
            GoogleAIClient aiClient, IAlertService alertService)
        {
            _repo = repo;
            _expenseRepo = expenseRepo;
            _categoryService = categoryService;
            _map = map;
            _categoryRepo = categoryRepo;
            _aiClient = aiClient;
            _monthlyBudgetRepo = monthlyBudgetRepo;
            _vendorRuleRepo = vendorRuleRepo;
            _alertService = alertService;// אתחול כאן
            _expenseService=expenseService;
            _monthlyService = monthlyService;
        }

        public async Task<InvoiceDto> ScanInvoice(IFormFile file, int userId)
        {
            try
            {
                // 1. שמירת הקובץ הפיזי בשרת
                string savedPath = SaveFile(file);

                // 2. הכנה ושליחה ל-AI
                using var fileStream = file.OpenReadStream();
                var categories = _categoryRepo.GetAll().Where(c => c.UserId == userId).ToList();
                var categoryNamesString = string.Join(", ", categories.Select(c => c.Name));

                var scanResult = await _aiClient.AnalyzeInvoiceAsync(fileStream, file.ContentType, categoryNamesString);

                if (scanResult == null || string.IsNullOrEmpty(scanResult.VatId))
                {
                    Console.WriteLine($"[ScanService] File {file.FileName} rejected: Missing AI data or Business ID.");
                    return null;
                }

                // 3. יצירת ושמירת ישות החשבונית ב-DB
                var invoiceEntity = new Invoice
                {
                    VendorName = scanResult.VendorName,
                    TotalAmount = scanResult.Amount,
                    VatId = scanResult.VatId,
                    InvoiceDate = DateTime.TryParse(scanResult.Date, out var dt) ? dt : DateTime.Now,
                    UserId = userId,
                    InvoiceFilePath = savedPath
                };
                var savedInvoice = _repo.AddItem(invoiceEntity);

                // 4. זיהוי ספק וקביעת קטגוריה
                int? categoryIdToSave = DetermineCategory(scanResult, userId, categories);

                // 5. קריאה לפונקציה המשותפת ליצירת ההוצאה (הקוד הנקי!)
                _expenseService.CreateExpenseFromInvoice(savedInvoice, categoryIdToSave, scanResult.MatchedCategory);

                // 6. החזרת DTO
                var resultDto = _map.Map<InvoiceDto>(savedInvoice);
                resultDto.CategoryId = categoryIdToSave;
                resultDto.RequiresManualMapping = !categoryIdToSave.HasValue;
                resultDto.AiSuggestedCategory = scanResult.MatchedCategory ?? scanResult.CategoryName;

                return resultDto;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error] ScanInvoice failed: {ex.Message}");
                return null;
            }
        }





        public string SaveFile(IFormFile file)
        {
            var folderName = Path.Combine("wwwroot", "uploads");
            if (!Directory.Exists(folderName)) Directory.CreateDirectory(folderName);

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var fullPath = Path.Combine(folderName, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            return Path.Combine("uploads", fileName);
        }

        // --- פונקציות CRUD מלאות ---

        public async Task<List<InvoiceDto>> GetAll()
        {
            var items = _repo.GetAll();
            return _map.Map<List<InvoiceDto>>(items);
        }

        public async Task<InvoiceDto> GetById(int id)
        {
            var item = _repo.GetById(id);
            return _map.Map<InvoiceDto>(item);
        }

        public async Task<InvoiceDto> Add(InvoiceDto dto)
        {
            var entity = _map.Map<Invoice>(dto);
            var result = _repo.AddItem(entity);
            return _map.Map<InvoiceDto>(result);
        }

        public async Task<InvoiceDto> Update(int id, InvoiceDto dto)
        {
            var entity = _map.Map<Invoice>(dto);
            var result = _repo.UpdateItem(id, entity);
            return _map.Map<InvoiceDto>(result);
        }

        public async Task<bool> Delete(int id)
        {
            try
            {
                _repo.DeleteItem(id);
                return true;
            }
            catch
            {
                return false;
            }
        }
        public async Task<bool> FinalizeInvoiceCategory(int invoiceId, int categoryId, int userId)
        {
            // 1. שליפת החשבונית
            var invoice = _repo.GetById(invoiceId);
            if (invoice == null) return false;

            // 2. עדכון/יצירת ההוצאה (Expense)
            var existingExpense = _expenseRepo.GetAll().FirstOrDefault(e => e.InvoiceId == invoiceId);
            if (existingExpense != null)
            {
                existingExpense.CategoryId = categoryId;
                existingExpense.UserNote = $"אושר ידנית: {invoice.VendorName}";
                existingExpense.IsAutoCategorized = false;
                _expenseRepo.UpdateItem(existingExpense.Id, existingExpense);
            }
            else
            {
                _expenseRepo.AddItem(new Expense
                {
                    UserId = userId,
                    CategoryId = categoryId,
                    FinalAmount = invoice.TotalAmount,
                    TransactionDate = invoice.InvoiceDate,
                    InvoiceId = invoice.Id,
                    UserNote = $"אושר ידנית: {invoice.VendorName}",
                    IsAutoCategorized = false,
                    RawCategoryFromApi = "Manual Selection"
                });
            }

            // 3. עדכון התקציב ושליחת התראות חכמות (השינוי הקריטי!)
            // במקום כל ה-if-ים המסובכים, קוראים לפונקציה המרכזית ב-MonthlyService
            _monthlyService.UpdateSpentAmount(userId, categoryId, invoice.InvoiceDate, invoice.TotalAmount);

            // 4. עדכון חוק ספק (VendorRule)
            var existingRule = _vendorRuleRepo.GetAll().FirstOrDefault(v => v.VatId == invoice.VatId && v.UserId == userId);
            if (existingRule != null)
            {
                existingRule.MappedCategoryId = categoryId;
                _vendorRuleRepo.UpdateItem(existingRule.Id, existingRule);
            }
            else
            {
                _vendorRuleRepo.AddItem(new VendorRule
                {
                    Name = invoice.VendorName,
                    VatId = invoice.VatId,
                    MappedCategoryId = categoryId,
                    UserId = userId
                });
                _alertService.CreateNewVendorAlert(userId, invoice.VendorName);
            }

            return true;
        }
        private int? DetermineCategory(dynamic scanResult, int userId, List<Category> categories)
        {
            // בדיקה אם קיים חוק ספק (VendorRule)
            var existingVendor = _vendorRuleRepo.GetAll()
                .FirstOrDefault(v => v.VatId == scanResult.VatId && v.UserId == userId);

            if (existingVendor != null) return existingVendor.MappedCategoryId;

            // ניסיון התאמה לפי שם קטגוריה שה-AI החזיר
            var matchedCategory = categories.FirstOrDefault(c =>
                c.Name.Trim().Equals(scanResult.CategoryName?.Trim(), StringComparison.OrdinalIgnoreCase));

            if (matchedCategory != null)
            {
                // אם מצאנו קטגוריה מתאימה - יוצרים חוק ספק חדש לעתיד
                _alertService.CreateNewVendorAlert(userId, scanResult.VendorName);
                _vendorRuleRepo.AddItem(new VendorRule
                {
                    Name = scanResult.VendorName,
                    VatId = scanResult.VatId,
                    MappedCategoryId = matchedCategory.Id,
                    UserId = userId
                });
                return matchedCategory.Id;
            }

            return null; // לא זוהתה קטגוריה
        }
    }
}