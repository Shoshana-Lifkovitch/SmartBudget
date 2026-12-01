using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository.Entities;
using Service.Dto;

namespace Service.Interface
{
    public interface IVendorService
    {
        List<VendorRuleDto> GetAll();
        VendorRuleDto GetById(int id);
        VendorRuleDto Add(VendorRuleDto dto);
        // שנה את השורה הזו בממשק
        void UpdateCategoryOnly(int id, int newCategoryId);
        void Update(int id, VendorRuleDto dto);
        void Delete(int id);
    }
}
