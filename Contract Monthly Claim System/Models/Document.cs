namespace Contract_Monthly_Claim_System.Models
{
    public class Document
    {
        public int Id { get; set; }
        public int ClaimId { get; set; }
        // Navigation property back to Claim
        public Claim Claim { get; set; } = null!;
        public string FileName { get; set; } = string.Empty;
        public string StoragePath { get; set; } = string.Empty;
        public long FileSize { get; set; } //file size limit 
        public string ContentType { get; set; } = string.Empty; //Type>>pdf, .docx, and .xlsx.
        public DateTime UploadDate { get; set; } = DateTime.Now;
    }
}
