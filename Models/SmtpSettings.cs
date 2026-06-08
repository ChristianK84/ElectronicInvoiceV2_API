namespace ElectronicInvoiceV2_API.Models
{
    public class SmtpSettings
    {
        public string Host { get; set; }
        public int Port { get; set; }
        public string FromName { get; set; }
        public string FromEmail { get; set; }
    }
}
