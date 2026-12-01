using Repository.Entities;
using Repository.interfaces;
using System.Collections.Generic;
using System.Linq;

namespace Repository.Repositories
{
    public class CategoryRepository : IRepository<Category>
    {
        private readonly IContext _context;
        public CategoryRepository(IContext context) => _context = context;

        public List<Category> GetAll() => _context.Categories.ToList();
        public Category GetById(int id) => _context.Categories.FirstOrDefault(x => x.Id == id);

        public Category AddItem(Category item)
        {
            _context.Categories.Add(item);
            _context.save();
            return item;
        }

        public Category UpdateItem(int id, Category item)
        {
            var category = GetById(id);
            if (category != null)
            {
                category.Name = item.Name;
                category.ColorHex = item.ColorHex;

                _context.save();
            }
            return category;
        }

        public void DeleteItem(int id)
        {
            var category = GetById(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                _context.save();
            }
        }
        public List<Category> GetByUserId(int userId)
        {
            // הסינון מתבצע ברמת בסיס הנתונים - הכי יעיל
            return _context.Categories.Where(x => x.UserId == userId).ToList();
        }

    }
}