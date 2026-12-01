using Repository.Entities;
using Repository.interfaces;
using Service.Dto;
using Service.Interface;
using System.Linq;

namespace Service.Services
{
    public class LoginService : ILogin
    {
        private readonly IRepository<User> _repository;

        public LoginService(IRepository<User> repository)
        {
            _repository = repository;
        }

        // שינינו את זה שיקבל מחרוזות פשוטות ויחזיר את ה-Entity המלא
        public async Task<User> AuthenticateAsync(string email, string password)
        {
            var users =  _repository.GetAll();
            var user = users.FirstOrDefault(u => u.Email == email);

            if (user == null) return null;

            // הפונקציה הזו לוקחת את הסיסמה "הנקייה" מהלוגין
            // ובודקת אם היא מתאימה לערבול ששמור ב-DB
            bool isValidPassword = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);

            if (!isValidPassword) return null;

            return user;
        }
    }
}
