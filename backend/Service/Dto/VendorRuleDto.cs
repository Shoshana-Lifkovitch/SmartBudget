namespace Service.Dto
{
    public class VendorRuleDto
    {
        public int UserId { get; set; }// כדאי להוסיף ID כדי שנוכל לעדכן חוק ספציפי
        public string Name { get; set; } // במקום Keyword
        public string VatId { get; set; } // השדה החדש לזיהוי ודאי
        public int? MappedCategoryId { get; set; }
    }
}