using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Dto
{
    public class AlertDto
    {

            public int Id { get; set; }
            public int UserId { get; set; }
            public string Title { get; set; }
            public string Message { get; set; }
            public string AlertType { get; set; } // "Danger", "Warning", "Info"
            public bool IsRead { get; set; }
            public DateTime CreatedAt { get; set; }
            public string? TargetUrl { get; set; }
    }
}

