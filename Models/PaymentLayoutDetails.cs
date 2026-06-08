namespace ElectronicInvoiceV2_API.Models
{

    /// <summary>
    /// Nombre real de la tabla plydetails
    /// </summary>
    public class PaymentLayoutDetails
    {
        public int paydetailid { get; set; }
        public int payheaderid { get; set; }
        public int CmPgPago { get; set; }
        public string? CmPgFechaPago { get; set; }
        public string? CmPgFormaDePago { get; set; }
        public string? CmPgDivisOp { get; set; }
        public string? CmPgTC { get; set; }
        public decimal CmPgMonto { get; set; }
        public string? CmPgNumOperacion { get; set; }
        public string? CmPgERfcCtaOrd { get; set; }
        public string? CmPgBancoOrdExt { get; set; }
        public string? CmPgCtaOrd { get; set; }
        public string? CmPgERfcCtaBen { get; set; }
        public string? CmPgCtaBen { get; set; }
        public string? wwho { get; set; }
        public DateTime wwhen { get; set; }
    }

    /// <summary>
    /// Nombre real de la tabla plydetailsadac
    /// </summary>
    public class PaymentLayoutDetailsADAC
    {
        public int paydetailid { get; set; }
        public int payheaderid { get; set; }
        public int CmPgPago { get; set; }
        public string? CmPgFechaPago { get; set; }
        public string? CmPgFormaDePago { get; set; }
        public string? CmPgDivisOp { get; set; }
        public string? CmPgTC { get; set; }
        public decimal CmPgMonto { get; set; }
        public string? CmPgNumOperacion { get; set; }
        public string? CmPgERfcCtaOrd { get; set; }
        public string? CmPgBancoOrdExt { get; set; }
        public string? CmPgCtaOrd { get; set; }
        public string? CmPgERfcCtaBen { get; set; }
        public string? CmPgCtaBen { get; set; }
        public string? wwho { get; set; }
        public DateTime wwhen { get; set; }
        public string? CTRFC { get; set; }
        public string? CTRegFiscal { get; set; }
        public string? CTDomFiscal { get; set; }
        public decimal CmPgMontoTotalPagos { get; set; }
    }

    /// <summary>
    /// Nombre real de la tabla plydetailsspa
    /// </summary>
    public class PaymentLayoutDetailsSPA
    {
        public int paydetailid { get; set; }
        public int payheaderid { get; set; }
        public int CmPgPago { get; set; }
        public string? CmPgFechaPago { get; set; }
        public string? CmPgFormaDePago { get; set; }
        public string? CmPgDivisOp { get; set; }
        public string? CmPgTC { get; set; }
        public decimal CmPgMonto { get; set; }
        public string? CmPgNumOperacion { get; set; }
        public string? CmPgERfcCtaOrd { get; set; }
        public string? CmPgBancoOrdExt { get; set; }
        public string? CmPgCtaOrd { get; set; }
        public string? CmPgERfcCtaBen { get; set; }
        public string? CmPgCtaBen { get; set; }
        public string? wwho { get; set; }
        public DateTime wwhen { get; set; }
        public string? CTRFC { get; set; }
        public string? CTRegFiscal { get; set; }
        public string? CTDomFiscal { get; set; }
        public decimal CmPgMontoTotalPagos { get; set; }
    }

    /// <summary>
    /// Nombre real de la tabla plydetailssdm
    /// </summary>
    public class PaymentLayoutDetailsSDM
    {
        public int paydetailid { get; set; }
        public int payheaderid { get; set; }
        public int CmPgPago { get; set; }
        public string? CmPgFechaPago { get; set; }
        public string? CmPgFormaDePago { get; set; }
        public string? CmPgDivisOp { get; set; }
        public string? CmPgTC { get; set; }
        public decimal CmPgMonto { get; set; }
        public string? CmPgNumOperacion { get; set; }
        public string? CmPgERfcCtaOrd { get; set; }
        public string? CmPgBancoOrdExt { get; set; }
        public string? CmPgCtaOrd { get; set; }
        public string? CmPgERfcCtaBen { get; set; }
        public string? CmPgCtaBen { get; set; }
        public string? wwho { get; set; }
        public DateTime wwhen { get; set; }
        public string? CTRFC { get; set; }
        public string? CTRegFiscal { get; set; }
        public string? CTDomFiscal { get; set; }
        public decimal CmPgMontoTotalPagos { get; set; }
    }

    public class PaymentControl
    {
        public int ctrlid { get; set; }
        public long folio { get; set; }
        public int partialnumber { get; set; }
        public DateTime datepayment { get; set; }
        public decimal inibalance { get; set; }
        public decimal payment { get; set; }
        public decimal finbalance { get; set; }
        public string companyname { get; set; }
        public string customer { get; set; }
        public string wwho { get; set; }
        public DateTime wwhen { get; set; }
    }

}
