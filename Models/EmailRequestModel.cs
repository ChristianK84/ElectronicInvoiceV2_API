namespace ElectronicInvoiceV2_API.Models
{
    public class EmailRequestModel
    {
        public string FromMail { get; set; } = string.Empty;
        public string FromName { get; set; } = string.Empty;

        public string To { get; set; } = string.Empty;  // Múltiples correos separados por ';'
        public string? Cc { get; set; }
        public string? Bcc { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public bool IsHtml { get; set; } = true;
        public List<EmailAttachment>? Attachments { get; set; }
    }

    public class EmailAttachment
    {
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public string ContentBase64 { get; set; } = string.Empty;
    }

    public class EmailResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Error { get; set; }
    }
}
