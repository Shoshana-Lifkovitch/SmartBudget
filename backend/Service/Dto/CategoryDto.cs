using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Dto
{
   public class CategoryDto
{
    public int Id { get; set; } // חובה להוסיף!
    public string Name { get; set; }
    public string ColorHex { get; set; }
    public int UserId { get; set; }
}
}
