using Service.Dto;
using System;
using System.Collections.Generic;

namespace Service.Interface
{
    public interface IAlertService
    {
        // פונקציות ה-CRUD הבסיסיות
        List<AlertDto> GetAll();
        AlertDto GetById(int id);
        AlertDto Add(AlertDto dto);
        List<AlertDto> GetByUserId(int userId);
        void Update(int id, AlertDto dto);
        void Delete(int id);

        // --- הפונקציות הספציפיות החדשות ---

        // התראה על חריגה מהתקציב (100%+)
        void CreateBudgetExceededAlert(int userId, string categoryName, decimal spent, decimal limit);

        // אזהרה לפני חריגה (למשל כשהגיע ל-90%)
        void CreateBudgetWarningAlert(int userId, string categoryName, int percentage);

        // התראה על זיהוי ספק חדש מהחשבונית
        void CreateNewVendorAlert(int userId, string vendorName);

        // סיכום חודשי (חיסכון או חריגה)
        void CreateMonthlySummaryAlert(int userId, string monthName, decimal totalSavings);

        // סימון התראה כנקראה (חשוב מאוד ל-UI)
        void MarkAsRead(int id);

        List<AlertDto> GetAllByUserId(int userId);
    }
}