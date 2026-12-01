
using AutoMapper;

using Repository.Entities;

using Repository.interfaces;
using Repository.Repositories;
using Service.Dto;

using Service.Interface;

using System;

using System.Collections.Generic;

using System.Linq;



namespace Service.Services

{

    public class AlertService : IAlertService

    {

        private readonly IRepository<Alert> _repo;

        private readonly IMapper _map;
        private readonly AlertRepository _alertRepository;



        public AlertService(IRepository<Alert> r, IMapper m, AlertRepository alertRepository)

        {
            _alertRepository = alertRepository;
            _repo = r;

            _map = m;

        }



        public List<AlertDto> GetAll() => _map.Map<List<AlertDto>>(_repo.GetAll());

        public AlertDto GetById(int id) => _map.Map<AlertDto>(_repo.GetById(id));

        public AlertDto Add(AlertDto d) { var e = _map.Map<Alert>(d); _repo.AddItem(e); return _map.Map<AlertDto>(e); }

        public void Update(int id, AlertDto d) => _repo.UpdateItem(id, _map.Map<Alert>(d));

        public void Delete(int id) => _repo.DeleteItem(id);



        public List<AlertDto> GetByUserId(int userId)

        {

            var userAlerts = _repo.GetAll().Where(a => a.UserId == userId).ToList();

            return _map.Map<List<AlertDto>>(userAlerts);

        }
        public List<AlertDto> GetAllByUserId(int userId)
    => _map.Map<List<AlertDto>>(_alertRepository.GetAllByUserId(userId));



        public void MarkAsRead(int id)

        {

            var alert = _repo.GetById(id);

            if (alert != null)

            {

                alert.IsRead = true;

                _repo.UpdateItem(id, alert);

            }

        }



        // --- פונקציות מעודכנות עם פרטים דינמיים ---



        // 1. התראת חריגה (כולל שם הקטגוריה בכותרת)

        public void CreateBudgetExceededAlert(int userId, string categoryName, decimal spent, decimal limit)

        {

            var alert = new AlertDto

            {

                UserId = userId,

                Title = $"🚨 חריגה בתקציב {categoryName}!", // הוספת שם הקטגוריה לכותרת

                Message = $"חרגת מהיעד שהצבת עבור {categoryName}. הוצאת {spent} ש\"ח, בעוד שהתקציב המוגדר הוא {limit} ש\"ח.",

                AlertType = "Danger",

                CreatedAt = DateTime.Now,

                IsRead = false

            };

            this.Add(alert);

        }



        // 2. התראת אזהרה - 90%

        public void CreateBudgetWarningAlert(int userId, string categoryName, int percentage)

        {

            var alert = new AlertDto

            {

                UserId = userId,

                Title = $"⚠️ כמעט הגעת ליעד ב-{categoryName}", // כותרת מפורטת

                Message = $"שים לב: ניצלת {percentage}% מתקציב הקטגוריה '{categoryName}'. נותרו לך שקלים בודדים עד לסוף החודש.",

                AlertType = "Warning",

                CreatedAt = DateTime.Now,

                IsRead = false

            };

            this.Add(alert);

        }



        // 3. התראת ספק חדש

        public void CreateNewVendorAlert(int userId, string vendorName)

        {

            var alert = new AlertDto

            {

                UserId = userId,

                Title = $"🛒 ספק חדש: {vendorName}", // הוספת שם הספק לכותרת

                Message = $"המערכת זיהתה הוצאה חדשה מבית '{vendorName}'. ההוצאה קוטלגה בהצלחה במערכת.",

                AlertType = "Info",

                CreatedAt = DateTime.Now,

                IsRead = false

            };

            this.Add(alert);

        }



        // 4. התראת סיכום חודשי

        public void CreateMonthlySummaryAlert(int userId, string monthName, decimal totalSavings)

        {

            bool isPositive = totalSavings > 0;

            var alert = new AlertDto

            {

                UserId = userId,

                Title = isPositive ? $"📊 סיכום חודש {monthName}: הצלחה!" : $"📊 סיכום חודש {monthName}",

                Message = isPositive

                    ? $"סיכמת את חודש {monthName} עם חיסכון מרשים של {totalSavings} ש\"ח מהתקציב המתוכנן!"

                    : $"חודש {monthName} הסתיים. היו כמה חריגות מהתקציב המקורי, כדאי לעבור על הגרפים כדי ללמוד לקראת החודש הבא.",

                AlertType = isPositive ? "Success" : "Info",

                CreatedAt = DateTime.Now,

                IsRead = false

            };

            this.Add(alert);

        }

    }

}