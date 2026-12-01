using Repository.Entities;
using Repository.interfaces;
using System.Collections.Generic;
using System.Linq;

namespace Repository.Repositories
{
    public class DefaultCategoryRepository : IRepository<DefaultCategory>
    {
        private readonly IContext _context;

        public DefaultCategoryRepository(IContext context)
        {
            _context = context;
        }

        public List<DefaultCategory> GetAll()
        {
            return _context.DefaultCategories.ToList();
        }

        public DefaultCategory GetById(int id)
        {
            return _context.DefaultCategories.Find(id);
        }

        public DefaultCategory AddItem(DefaultCategory item)
        {
            _context.DefaultCategories.Add(item);
            _context.save();
            return item;
        }

        public DefaultCategory UpdateItem(int id, DefaultCategory item)
        {
            var existing = _context.DefaultCategories.Find(id);
            if (existing != null)
            {
                existing.Name = item.Name;
                existing.ColorHex = item.ColorHex;
                _context.save();
            }
            return existing;
        }

        public void DeleteItem(int id)
        {
            var item = _context.DefaultCategories.Find(id);
            if (item != null)
            {
                _context.DefaultCategories.Remove(item);
                _context.save();
            }
        }
    }
}