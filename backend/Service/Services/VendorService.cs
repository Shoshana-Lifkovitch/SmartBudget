using AutoMapper;
using Repository.Entities;
using Repository.interfaces;
using Repository.Repositories;
using Service.Dto;
using Service.Interface;
using System.Collections.Generic;

namespace Service.Services
{
    public class VendorService : IVendorService
    {
        private readonly IRepository<VendorRule> _repo;
        private readonly VendorRuleRepository _repo2;

        private readonly IMapper _map;

        public VendorService(IRepository<VendorRule> repo, VendorRuleRepository repo2, IMapper map)
        {
            _repo = repo;
            _map = map;
            _repo2 = repo2;
        }

        public List<VendorRuleDto> GetAll()
        {
            var entities = _repo.GetAll();
            // המיפוי כאן ימיר את רשימת הישויות לרשימת DTOs
            return _map.Map<List<VendorRuleDto>>(entities);
        }

        public VendorRuleDto GetById(int id)
        {
            var entity = _repo.GetById(id);
            return _map.Map<VendorRuleDto>(entity);
        }

        public VendorRuleDto Add(VendorRuleDto dto)
        {
            var entity = _map.Map<VendorRule>(dto);
            var result = _repo.AddItem(entity);
            return _map.Map<VendorRuleDto>(result);
        }

        public void Update(int id, VendorRuleDto dto)
        {
            var entity = _map.Map<VendorRule>(dto);
            _repo.UpdateItem(id, entity);
        }
        public void UpdateCategoryOnly(int id, int newCategoryId)
        {
            // יצירת אובייקט עם ה-ID החדש לעדכון
            var updateInfo = new VendorRule { MappedCategoryId = newCategoryId };

            // קריאה ל-Repo - ודא שגם ב-IRepository השם תואם
            _repo2.UpdateCategoryOnlyItem(id, updateInfo);
        }
      

        public void Delete(int id)
        {
            _repo.DeleteItem(id);
        }
    }
}