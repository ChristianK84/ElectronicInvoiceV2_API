namespace ElectronicInvoiceV2_API.Models
{
    public class ComprobanteInfo
    {
        public string? Serie { get; set; }
        public string? Folio { get; set; }
        public DateTime? Fecha { get; set; }
        public string Complemento { get; set; }
        public string LugarExpedicion { get; set; }
        public string EmisorRFC { get; set; }
        public string EmisorNombre { get; set; }
        public string RegimenFiscal { get; set; }

        public string ReceptorRFC { get; set; }
        public string ReceptorNombre { get; set; }

        public decimal MontoTotalPagado { get; set; }




        public decimal ImporteNeto { get; set; }
        public decimal TotalFactura { get; set; }
        
        public string? Moneda { get; set; }
        public string? TipoCambio { get; set; }
        public string? TipoComprobante { get; set; }
        public string? Version { get; set; }
        public string? Uuid { get; set; }

        

        public string serieFolio { get; set; }
        //Extras
        public  PaymentLayoutDetails pagoActual { get; set; }
    }

    public class DatosFiscales
    {
        public string Serie { get; set; }
        public string LugarExpedicion { get; set; }
        public string RfcEmisor { get; set; }
        public string RegimenFiscal { get; set; }
        public string NombreEmisor { get; set; }
        public string RfcReceptor { get; set; }
        public string NombreReceptor { get; set; }
        public decimal MontoTotal { get; set; }
    }

    public class ResultadoProcesamiento
    {
        public List<ComprobanteInfo> Comprobantes { get; set; }
        public DatosFiscales InformacionFiscal { get; set; }
        public decimal TotalImporteNeto { get; set; }
        public decimal TotalFacturas { get; set; }
    }

}
