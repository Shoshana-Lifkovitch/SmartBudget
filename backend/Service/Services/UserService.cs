using AutoMapper;
using Repository.Entities;
using Repository.interfaces;
using Service.Dto;
using Service.Interface;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Linq;

namespace Service.Services
{
    public class UserService : IUserService
    {
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Category> _categoryRepository; // רפוזיטורי לקטגוריות רגילות
        private readonly IRepository<DefaultCategory> _defaultCategoryRepository; // רפוזיטורי לתבניות מנהל
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;

        public UserService(
            IRepository<User> userRepository,
            IRepository<Category> categoryRepository,
            IRepository<DefaultCategory> defaultCategoryRepository,
            IMapper mapper,
            IConfiguration configuration)
        {
            _userRepository = userRepository;
            _categoryRepository = categoryRepository;
            _defaultCategoryRepository = defaultCategoryRepository;
            _mapper = mapper;
            _configuration = configuration;
        }

        public List<UserDto> GetAll()
        {
            var users = _userRepository.GetAll();
            return _mapper.Map<List<UserDto>>(users);
        }

        public UserDto GetById(int id)
        {
            var user = _userRepository.GetById(id);
            return _mapper.Map<UserDto>(user);
        }

        public UserDto Add(UserRegisterDto registerDto)
        {
            // 1. המרה ל-Entity והצפנת סיסמה
            var userEntity = _mapper.Map<User>(registerDto);
            userEntity.PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);
            userEntity.CreatedAt = DateTime.UtcNow;
            userEntity.IsAdmin = false; // ברירת מחדל למשתמש חדש

            // 2. שמירת המשתמש בבסיס הנתונים
            var addedUser = _userRepository.AddItem(userEntity);

            // 3. שכפול קטגוריות ברירת מחדל מהמנהל למשתמש החדש
            var defaultTemplates = _defaultCategoryRepository.GetAll();

            if (defaultTemplates != null && defaultTemplates.Any())
            {
                foreach (var template in defaultTemplates)
                {
                    _categoryRepository.AddItem(new Category
                    {
                        Name = template.Name,
                        ColorHex = template.ColorHex,
                        UserId = addedUser.Id // הקישור למשתמש שזה עתה נוצר
                    });
                }
            }

            return _mapper.Map<UserDto>(addedUser);
        }

        public UserDto Update(int id, UserRegisterDto registerDto)
        {
            var userEntity = _mapper.Map<User>(registerDto);
            userEntity.PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

            var updatedUser = _userRepository.UpdateItem(id, userEntity);
            return _mapper.Map<UserDto>(updatedUser);
        }

        public void UpdateEmailCredentials(int id, EmailSettingsUpdateDto settings)
        {
            var userEntity = _userRepository.GetById(id);
            if (userEntity == null) throw new Exception("User not found");

            string encryptionKey = _configuration["Encryption:Key"];

            if (!string.IsNullOrEmpty(settings.EmailAppPassword))
            {
                userEntity.EmailAppPassword = EncryptionHelper.Encrypt(settings.EmailAppPassword, encryptionKey);
            }

            userEntity.EmailHost = settings.EmailHost;
            userEntity.EmailPort = settings.EmailPort;
            userEntity.HasEmailIntegration = true;

            _userRepository.UpdateItem(id, userEntity);
        }

        public void UpdateMonthlyCredentials(int id, MonthlySettingsUpdateDto settings)
        {
            var userEntity = _userRepository.GetById(id);
            if (userEntity == null) throw new Exception("User not found");

            userEntity.MonthlyIncome = settings.MonthlyIncome;
            _userRepository.UpdateItem(id, userEntity);
        }

        public void Delete(int id)
        {
            _userRepository.DeleteItem(id);
        }
    }
}