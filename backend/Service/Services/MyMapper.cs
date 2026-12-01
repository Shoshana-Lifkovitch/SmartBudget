using Repository.Entities;
using Service.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
using AutoMapper;
using Repository.Entities; // כדי שיכיר את ה-Entities
using Service.Dto;


namespace Service.Services
{
    public class MyMapper : Profile
    {
        public MyMapper()
        {
            // כאן את מגדירה את כל הזוגות שלך
            // הפקודה ReverseMap אומרת שההמרה עובדת לשני הכיוונים (גם Entity ל-DTO וגם הפוך)
            CreateMap<Alert, AlertDto>().ReverseMap();
            CreateMap<Category, CategoryDto>().ReverseMap();
            CreateMap<UserRegisterDto, User>().ReverseMap();
            //    CreateMap<Expense, ExpenseDto>()
            CreateMap<Expense, ExpenseDto>().ReverseMap();
            CreateMap<Invoice, InvoiceDto>().ReverseMap();
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<VendorRule, VendorRuleDto>().ReverseMap();
            // בתוך MyMapper.cs
            CreateMap<MonthlyBudget, MonthlyBudgetDto>()
                .ForMember(dest => dest.CalculatedAmount, opt => opt.MapFrom(src =>
                    (src.BudgetLimit / 100) * (src.User != null ? src.User.MonthlyIncome : 0)))
                .ReverseMap();
            CreateMap<Alert, AlertDto>().ReverseMap();
            // הוספה עבור עדכון הגדרות המייל בלבד
            CreateMap<EmailSettingsUpdateDto, User>();

        }
    }
}
