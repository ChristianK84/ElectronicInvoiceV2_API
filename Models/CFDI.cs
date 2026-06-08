namespace ElectronicInvoiceV2_API.Models
{
    /// <summary>
    /// Nombre real de la tabla cfdi
    /// </summary>
    public class CFDI
    {
        public int cfdiid { get; set; }
        public long invoicenumber { get; set; }
        public string uuid { get; set; }
        public string wwho { get; set; }
        public DateTime wwhen { get; set; }
    }
}
