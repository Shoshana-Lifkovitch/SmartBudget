using Repository.Entities;
using Repository.interfaces;
using System.Collections.Generic;
using System.Linq;

namespace Repository.Repositories
{
    public class VendorRuleRepository : IRepository<VendorRule>
    {
        private readonly IContext _context;
        public VendorRuleRepository(IContext context) => _context = context;

        public List<VendorRule> GetAll() => _context.VendorRules.ToList();
        
        public VendorRule GetById(int id) => _context.VendorRules.FirstOrDefault(x => x.Id == id);

        public VendorRule AddItem(VendorRule item)
        {
            _context.VendorRules.Add(item);
            _context.save();
            return item;
        }

        public VendorRule UpdateItem(int id, VendorRule item)
        {
            var rule = GetById(id);
            if (rule != null)
            {
                // עדכון השדות החדשים במקום Keyword
                rule.Name = item.Name;
                rule.VatId = item.VatId;
                rule.MappedCategoryId = item.MappedCategoryId;
                rule.UserId = item.UserId; // אם רלוונטי

                _context.save();
            }
            return rule;
        }
        public VendorRule UpdateCategoryOnlyItem(int id, VendorRule item)
        {
            var rule = GetById(id);
            if (rule != null)
            {
                rule.MappedCategoryId = item.MappedCategoryId;
                _context.save();
            }
            return rule;
        }

        public void DeleteItem(int id)
        {
            var item = GetById(id);
            if (item != null)
            {
                _context.VendorRules.Remove(item);
                _context.save();
            }
        }
    }
}