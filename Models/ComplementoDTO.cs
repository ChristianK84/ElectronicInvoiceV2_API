using System.Security.Policy;

namespace ElectronicInvoiceV2_API.Models
{
    public class ComplementoDTO
    {
        public int id { get; set; }
        public string? Serie { get; set; }
        public int Folio { get; set; }
        public DateTime? Fecha { get; set; }
        public string? Complemento { get; set; }
        public string? LugarExpedicion { get; set; }
        public string? RFCEmisor { get; set; }
        public string? NombreEmisor { get; set; }
        public int RegimenFiscal { get; set; }
        public string? RFCReceptor { get; set; }
        public string? NombreReceptor { get; set; }
        public decimal MontoTotalPagado { get; set; }
        public decimal MontoTotalPagadoMXN { get; set; }

        //public decimal totalImporteNetoPendiente { get; set; }
        public DatosFiscales? DatosFiscales { get; set; }
        public List<Factura>? DocumentosRelacionados { get; set; }

        public Pago? Pago { get; set; }

        public CustomerInvoice? CustomerInvoice { get; set; }
    }

    public class Pago
    {
        public int id { get; set; }
        public DateTime? FechaPago { get; set; }
        public string FormaPago { get; set; }
        public decimal TipoCambio { get; set; }
        public string Moneda { get; set; }
        public decimal Monto { get; set; }
        public string NumeroOperacion { get; set; }
        /*Emisor*/
        public string EmisorRFCCtaOrdenante { get; set; }
        public string BancoOrdenanteExterior { get; set; }
        public string CuentaOrdenante { get; set; }
        public string EmisorRFCCtaBeneficiaria { get; set; }
        public string CuentaBeneficiaria { get; set; }

        public List<Factura> DocumentosRelacionados { get; set; }

    }

    /// <summary>
    /// Nombre real de la tabla fiscalcompany
    /// </summary>
    public class FiscalCompany
    {
        public int caddressID { get; set; }
        public string nomenclatura { get; set; }
        public string comname { get; set; }
        public string rfc { get; set; }
        public string calle { get; set; }
        public string numeroint { get; set; }
        public string numeroext { get; set; }
        public string colonia { get; set; }
        public string localidad { get; set; }
        public string municipio { get; set; }
        public string estado { get; set; }
        public string cp { get; set; }
        public string pais { get; set; }
        public string csdemisor { get; set; }
        public string csdsat { get; set; }
        public string impuesto1 { get; set; }
        public string impuesto2 { get; set; }
        public string impuesto3 { get; set; }
        public decimal iva1 { get; set; }
        public decimal iva2 { get; set; }
        public decimal iva3 { get; set; }
        public string clase1 { get; set; }
        public string clase2 { get; set; }
        public string clase3 { get; set; }
        public string nocuenta1 { get; set; }
        public string nocuenta2 { get; set; }
        public string cuentades1 { get; set; }
        public string cuentades2 { get; set; }
        public string ctaCliente { get; set; }
        public string ctaIngreso { get; set; }
        public string modoPago { get; set; }
        public int noperiodos { get; set; }
        public string moneda { get; set; }
        public decimal tipocambio { get; set; }
        public int noaprobacion { get; set; }
        public int añoaprobacion { get; set; }
        public string regimenfiscal { get; set; }
        public string wwho { get; set; }
        public DateTime wwhen { get; set; }
        public string company { get; set; }
        public string acountnumber { get; set; }
    }

    /// <summary>
    /// Nombre real de la tabla lyheader
    /// </summary>
    public class LayoutHeader
    {
        // Primary Key
        public int lyheaderid { get; set; }

        // Document Information
        public long referencesid { get; set; }
        public string CFD { get; set; }
        public string Version { get; set; }
        public string TipoCliente { get; set; }
        public string EfectoCFD { get; set; }
        public string Serie { get; set; }
        public long Folio { get; set; }
        public string Fecha { get; set; }
        public string FormaPago { get; set; }
        public string CondPago { get; set; }
        public string DivisOp { get; set; }
        public decimal TC { get; set; }

        // References
        public string NoRecep { get; set; }
        public string FecNoRecep { get; set; }
        public string OrdComp { get; set; }
        public string FecOrdComp { get; set; }
        public string NoDocInt { get; set; }
        public string NoRem { get; set; }
        public string Pago { get; set; }
        public string MetPago { get; set; }

        // Location/Account
        public string LugarExp { get; set; }
        public string NoCta { get; set; }
        public string Notas { get; set; }
        public string NotasImp { get; set; }
        public string ImpLetra { get; set; }

        // Custom Fields
        public string Campo0 { get; set; }
        public string Campo1 { get; set; }
        public string Campo2 { get; set; }

        // Emitter Information (Emisor)
        public string ERFC { get; set; }
        public string ENombre { get; set; }
        public string RegFiscal { get; set; }
        public string ECalle { get; set; }
        public string ENoext { get; set; }
        public string EColon { get; set; }
        public string EMunic { get; set; }
        public string EEdo { get; set; }
        public string Epais { get; set; }
        public string ECP { get; set; }
        public string ERef { get; set; }
        public string ELoc { get; set; }
        public string Eemail { get; set; }

        // Receiver Information (Receptor)
        public string RRFC { get; set; }
        public string RNombre { get; set; }
        public string RResFiscal { get; set; }
        public string RNumRegTrib { get; set; }
        public string RUsoCfdi { get; set; }
        public string RCalle { get; set; }
        public string RNoext { get; set; }
        public string RColon { get; set; }
        public string RLoc { get; set; }
        public string RMunic { get; set; }
        public string REdo { get; set; }
        public string Rpais { get; set; }
        public string RCP { get; set; }
        public string RDomFiscal { get; set; }
        public string RRegFiscal { get; set; }
        public string RGLN { get; set; }
        public string RRef { get; set; }

        // Provider Information (Proveedor)
        public string PrNoProv { get; set; }
        public string PrGLN { get; set; }

        // Merchant Information (Comerciante)
        public string RmNombre { get; set; }
        public string RmGLN { get; set; }
        public string RmCalle { get; set; }
        public string RmMunic { get; set; }
        public string RmEdo { get; set; }
        public string Rmpais { get; set; }
        public string RmCP { get; set; }

        // Additional Fields
        public int NumPeriodos { get; set; }
        public string TpNoSP { get; set; }
        public string NoSP { get; set; }
        public string Cont { get; set; }
        public string NombreCon { get; set; }
        public string EmailCont { get; set; }
        public string invflagtype { get; set; }
        public string Complemento { get; set; }
        public string Exportacion { get; set; }
        public string DtTipo { get; set; }
        public string NotasEmp { get; set; }

        // Tax Flags
        public bool naiva { get; set; }
        public bool exento { get; set; }

        // Client Reference
        public int clientid { get; set; }

        // Audit Fields
        public string wwho { get; set; }
        public DateTime wwhen { get; set; }
        public string comments { get; set; }

        public List<LayoutDetails> LstDetails { get; set; }
        public List<LayoutAmounts> LstAmount { get; set; }
    }


    /// <summary>
    /// Nombre real de la tabla lydetails
    /// </summary>
    public class LayoutDetails
    {
        public int lydtlsid { get; set; }
        public int lyheaderid { get; set; }
        public int Numlin { get; set; }
        public string ClaveProdServ { get; set; }
        public string ClaveUnidad { get; set; }
        public string EAN { get; set; }
        public string CodigoArt { get; set; }
        public string CodArtPro { get; set; }
        public decimal Cant { get; set; }
        public string Descc { get; set; }
        public decimal DescuentoArt { get; set; }
        public string UM { get; set; }
        public decimal PrecMX { get; set; }
        public decimal PrecBruto { get; set; }
        public decimal ImporMX { get; set; }
        public string Pedimen { get; set; }
        public string NumCPred { get; set; }
        public decimal ImporBruto { get; set; }
        public decimal ImporNeto { get; set; }
        public string PPClaveProdServ { get; set; }
        public string PPCodArtPro { get; set; }
        public decimal PPCant { get; set; }
        public string PPUM { get; set; }
        public string PDesc { get; set; }
        public decimal PPrecMX { get; set; }
        public decimal PPImporMX { get; set; }
        public string PPedimen { get; set; }
        public string DescTipoImpT { get; set; }
        public string CategImpT { get; set; }
        public decimal BaseImpT { get; set; }
        public string TipoFactorT { get; set; }
        public decimal PorImpTT { get; set; }
        public decimal ImporImpT { get; set; }
        public string DescTipoImpR { get; set; }
        public string CategImpR { get; set; }
        public decimal BaseImpR { get; set; }
        public string TipoFactorR { get; set; }
        public decimal PorImpR { get; set; }
        public decimal ImporImpR { get; set; }
        public string NivOrdComp { get; set; }
        public string LinOrdComp { get; set; }
        public string Notaslin { get; set; }
        public string IENumPalet { get; set; }
        public string ILNumLote { get; set; }
        public string ILFechaLote { get; set; }
        public string DtIndDC { get; set; }
        public decimal DtPorcentaje { get; set; }
        public string DescTipoImp { get; set; }
        public decimal PorImp { get; set; }
        public decimal ImporImp { get; set; }
        public string wwho { get; set; }
        public DateTime wwhen { get; set; }
        public string fraccion { get; set; }
        public string ObjetoImp { get; set; }
        public string NoReleased { get; set; }
        public string NotasImp { get; set; }
    }


    /// <summary>
    /// Nombre real de la tabla lyamount
    /// </summary>
    public class LayoutAmounts
    {
        public int lyamountid { get; set; }
        public int lyheaderid { get; set; }
        public string TpMonto { get; set; }
        public decimal Monto { get; set; }
        public decimal TotNeto { get; set; }
        public decimal TotBruto { get; set; }
        public decimal TotImpR { get; set; }
        public decimal TotImpT { get; set; }
        public decimal TotImp { get; set; }
        public decimal TotCargDesc { get; set; }
        public decimal Importe { get; set; }
        public string TipImpR { get; set; }
        public decimal MonImpR { get; set; }
        public string TipImpT { get; set; }
        public string TipFactT { get; set; }
        public decimal PorImpT { get; set; }
        public decimal MonImpT { get; set; }
        public string Campo1 { get; set; }
        public string wwho { get; set; }
        public DateTime wwhen { get; set; }
        public decimal BaseImpT { get; set; }
    }


}
