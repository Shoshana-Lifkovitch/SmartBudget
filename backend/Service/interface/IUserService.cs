using Service.Dto;
using System.Collections.Generic;

namespace Service.Interface
{
    public interface IUserService
    {
            List<UserDto> GetAll();
            UserDto GetById(int id); // מחזיר DTO לצורך תצוגה
            UserDto Add(UserRegisterDto userDto);

            // עדכון כללי (סיסמה, שם וכו')
            UserDto Update(int id, UserRegisterDto userDto);

            // מתודה ייעודית להגדרות מייל - שתפתור את הבעיה בתמונה
            void UpdateEmailCredentials(int id, EmailSettingsUpdateDto settings);

        
              void Delete(int id);
        void UpdateMonthlyCredentials(int id, MonthlySettingsUpdateDto settings);
    }
}