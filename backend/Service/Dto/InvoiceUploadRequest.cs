namespace Service.Dto
{
    public class InvoiceUploadRequest
    {
            public int UserId { get; set; }
            public IFormFile InvoiceFile { get; set; }
        
    }
}
