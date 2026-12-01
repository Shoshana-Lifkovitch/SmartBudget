using Repository.Entities;
using Repository.interfaces;
using System.Collections.Generic;
using System.Linq;

namespace Repository.Repositories
{
    public class InvoiceRepository : IRepository<Invoice>
    {
        private readonly IContext _context;
        public InvoiceRepository(IContext context) => _context = context;

        public List<Invoice> GetAll() => _context.Invoices.ToList();
        public Invoice GetById(int id) => _context.Invoices.FirstOrDefault(x => x.Id == id);

        public Invoice AddItem(Invoice item)
        {
            _context.Invoices.Add(item);
            _context.save();
            return item;
        }

        public Invoice UpdateItem(int id, Invoice item)
        {
            var invoice = GetById(id);
            if (invoice != null)
            {
                invoice.VendorName = item.VendorName;
                invoice.TotalAmount = item.TotalAmount;
                invoice.InvoiceDate = item.InvoiceDate;
                _context.save();
            }
            return invoice;
        }

        public void DeleteItem(int id)
        {
            var invoice = GetById(id);
            if (invoice != null)
            {
                _context.Invoices.Remove(invoice);
                _context.save();
            }
        }
    }
}