using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Dto
{
    public class MonthlyBudgetDto
    {
        public int UserId { get; set; }
        public int Id { get; set; }
        public string? CategoryName { get; set; }
        public int CategoryId { get; set; }
        public decimal BudgetLimit { get; set; }
        public decimal CalculatedAmount { get; set; }
        public decimal TotalSpentSoFar { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
    }
}
