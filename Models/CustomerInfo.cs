namespace ElectronicInvoiceV2_API.Models
{
    public class CustomerInfo
    {
        public int clientID { get; set; }
        public string? cttype { get; set; }
        public string? rfc { get; set; }
        public string? gln { get; set; }
        public string? codigo { get; set; }
        public string? client { get; set; }
        public string? calle { get; set; }
        public string? numeroint { get; set; }
        public string? numeroext { get; set; }
        public string? colonia { get; set; }
        public string? localidad { get; set; }
        public string? municipio { get; set; }
        public string? estado { get; set; }
        public string? cp { get; set; }
        public string? pais { get; set; }
        public string? glncomprador { get; set; }
        public string? contacto { get; set; }
        public string? noproveedor { get; set; }
        public string? tipocliente { get; set; }
        public string? tipoimporte { get; set; }
        public decimal iva1 { get; set; }
        public decimal iva2 { get; set; }
        public string? company { get; set; }
        public string? destine { get; set; }
        public string? adenda { get; set; }
        public string? wwho { get; set; }
        public DateTime wwhen { get; set; }
        public string? usr { get; set; }
        public int refid { get; set; }
    }

    public class CustomerInvoice
    {
        public int clientID { get; set; }
        public string? cttype { get; set; }
        public string? rfc { get; set; }
        public string? gln { get; set; }
        public string? codigo { get; set; }
        public string? client { get; set; }
        public string? calle { get; set; }
        public string? numeroint { get; set; }
        public string? numeroext { get; set; }
        public string? colonia { get; set; }
        public string? localidad { get; set; }
        public string? municipio { get; set; }
        public string? estado { get; set; }
        public string? cp { get; set; }
        public string? pais { get; set; }
        public string? glncomprador { get; set; }
        public string? contacto { get; set; }
        public string? noproveedor { get; set; }
        public string? tipocliente { get; set; }
        public string? tipoimporte { get; set; }
        public decimal iva1 { get; set; }
        public decimal iva2 { get; set; }
        public string? company { get; set; }
        public string? destine { get; set; }
        public string? adenda { get; set; }
        public string? wwho { get; set; }
        public DateTime wwhen { get; set; }
        public string? usr { get; set; }
        public int refid { get; set; }
        public string? regfiscal { get; set; }
    }

}
