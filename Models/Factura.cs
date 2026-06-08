using Microsoft.AspNetCore.Components.Forms;

namespace ElectronicInvoiceV2_API.Models
{
    public class Factura
    {
        // Del nodo Comprobante
        public string? Serie { get; set; }
        public string? Folio { get; set; }
        public string? Fecha { get; set; }
        public string? FormaPago { get; set; }
        public string? NoCertificado { get; set; } // omitido por ahora
        public string? CondicionesDePago { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Descuento { get; set; }
        public decimal TotalFactura { get; set; }
        public string? Moneda { get; set; }
        public string? TipoCambio { get; set; }
        public string? TipoComprobante { get; set; }
        public string? Exportacion { get; set; }
        public string? MetodoPago { get; set; }
        public string? LugarExpedicion { get; set; }
        public string? Confirmacion { get; set; }
        public string? Version { get; set; }

        // Procesados o calculados
        public string SerieCompleta => $"{Serie}{Folio}";
        public decimal ImporteNeto { get; set; }
        public string? Uuid { get; set; }

        public Emisor? Emisor { get; set; }
        public Receptor? Receptor { get; set; }
        public List<Concepto> Conceptos { get; set; } = new();
        public decimal TotalImpuestosTrasladados { get; set; }
        public decimal TotalImpuestosRetenidos { get; set; }

        //Extras
        public int Parcialidad { get; set; }
        public decimal ImporteSaldoAnterior { get; set; }
        public decimal ImportePagado { get; set; }
        public decimal SaldoInsoluto { get; set; }

        // Para el Pago
        public bool isAdded { get; set; }
        public int lineaPago { get; set; }
        public int lineaRel {  get; set; }

        public decimal equivalenciaDR { get; set; }
        public bool forzarMXN { get; set; }
        public decimal SaldoInsolutoMXN { get; set; }
        public decimal ImportePagadoMXN { get; set; }
    }

    public class Emisor
    {
        public string? Rfc { get; set; }
        public string? Nombre { get; set; }
        public string? RegimenFiscal { get; set; }
    }

    public class Receptor
    {
        public string? Rfc { get; set; }
        public string? Nombre { get; set; }
        public string? UsoCFDI { get; set; }
        public string? DomicilioFiscalReceptor { get; set; }
        public string? RegimenFiscalReceptor { get; set; }
        
    }


    public class Concepto
    {
        public string? ClaveProdServ { get; set; }
        public string? NoIdentificacion { get; set; }
        public decimal Cantidad { get; set; }
        public string? ClaveUnidad { get; set; }
        public string? Unidad { get; set; }
        public string? Descripcion { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal Importe { get; set; }
        public decimal Descuento { get; set; }
        public string? ObjetoImp { get; set; }
        public List<ImpuestoTrasladado> Traslados { get; set; } = new();
        public List<ImpuestoRetenido> Retenciones { get; set; } = new();
    }

    public class ImpuestoTrasladado
    {
        public decimal Base { get; set; }
        public string? Impuesto { get; set; }
        public string? TipoFactor { get; set; }
        public decimal TasaOCuota { get; set; }
        public decimal Importe { get; set; }
    }

    public class ImpuestoRetenido
    {
        public decimal Base { get; set; }
        public string? Impuesto { get; set; }
        public string? TipoFactor { get; set; }
        public decimal TasaOCuota { get; set; }
        public decimal Importe { get; set; }
    }


}
