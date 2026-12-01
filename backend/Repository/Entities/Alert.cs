using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Entities
{
    public class Alert
    {
        [Key]
        public int Id { get; set; }

        // הקשר למשתמש
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        // כותרת ההתראה (למשל: "חריגה בתקציב")
        [Required]
        [MaxLength(100)]
        public string Title { get; set; }

        // תוכן ההתראה (למשל: "הוצאת 1,200 ש"ח על מזון החודש")
        [Required]
        public string Message { get; set; }

        // סוג ההתראה - יעזור לנו ב-React לצבוע את ההתראה או לשים אייקון מתאים
        // ערכים אפשריים: "Info", "Warning", "Success", "Danger"
        public string AlertType { get; set; }

        // האם המשתמש כבר ראה את ההתראה?
        public bool IsRead { get; set; } = false;

        // זמן יצירת ההתראה
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // אופציונלי: קישור לדף ספציפי ב-React (למשל לדף ההוצאות)
        public string? TargetUrl { get; set; }
    }
}
