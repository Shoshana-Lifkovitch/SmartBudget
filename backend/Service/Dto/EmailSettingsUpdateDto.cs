namespace Service.Dto
{
    public class EmailSettingsUpdateDto
    {
        public string EmailHost { get; set; } // למשל imap.gmail.com
        public int EmailPort { get; set; } = 993;
        public string EmailAppPassword { get; set; }
    }
}
