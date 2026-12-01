using Repository.Entities;
using Repository.interfaces;
using System.Collections.Generic;
using System.Linq;

namespace Repository.Repositories
{
    public class AlertRepository : IRepository<Alert>
    {
        private readonly IContext _context;
        public AlertRepository(IContext context) => _context = context;

        public List<Alert> GetAll() => _context.Alerts.ToList();
        public Alert GetById(int id) => _context.Alerts.FirstOrDefault(x => x.Id == id);

        public Alert AddItem(Alert item)
        {
            _context.Alerts.Add(item); // שימוש ישיר ב-DbSet
            _context.save();
            return item;
        }

        public Alert UpdateItem(int id, Alert item)
        {
            var alert = GetById(id);
            if (alert != null)
            {
                alert.Message = item.Message;
                alert.IsRead = item.IsRead;
                _context.save();
            }
            return alert;
        }

        public void DeleteItem(int id)
        {
            var item = GetById(id);
            if (item != null)
            {
                _context.Alerts.Remove(item); // שימוש ישיר ב-DbSet
                _context.save();
            }
        }
        public List<Alert> GetAllByUserId(int userId)
        {
            return _context.Alerts.Where(a => a.UserId == userId).ToList();
        }
    }
}