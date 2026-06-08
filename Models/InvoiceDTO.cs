namespace ElectronicInvoiceV2_API.Models
{
    public class InvoiceDTO
    {
        public InvoiceHeaderDTO Header { get; set; }
        public List<InvoiceDetailDTO> Items { get; set; }
        public InvoiceAmountDTO Amount { get; set; }
        public List<string> CfdiList { get; set; }
        public string PdfBase64 { get; set; }
        public UserLoginDTO User { get; set; }
    }

    public class InvoiceHeaderDTO
    {
        public int? lyheaderid { get; set; }
        public long? referencesid { get; set; }
        public string Company { get; set; }
        public string Version { get; set; }
        public string TipoCliente { get; set; }
        public string DtTipo { get; set; }
        public string EfectoCFD { get; set; }
        public string Serie { get; set; }
        public long Folio { get; set; }
        public string Fecha { get; set; }
        public string FormaPago { get; set; }
        public string CondPago { get; set; }
        public string DivisOp { get; set; }
        public decimal TC { get; set; }
        public string NoRecep { get; set; }
        public string FecNoRecep { get; set; }
        public string OrdComp { get; set; }
        public string FecOrdComp { get; set; }
        public string NoDocInt { get; set; }
        public string NoRem { get; set; }
        public string Pago { get; set; }
        public string MetPago { get; set; }
        public string LugarExp { get; set; }
        public string NoCta { get; set; }
        public string Notas { get; set; }
        public string NotasImp { get; set; }
        public string NotasEmp { get; set; }
        public string ImpLetra { get; set; }
        public string Campo0 { get; set; }
        public string Campo1 { get; set; }
        public string Campo2 { get; set; }
        public string ERFC { get; set; }
        public string ENombre { get; set; }
        public string RegFiscal { get; set; }
        public string ECalle { get; set; }
        public string ENoext { get; set; }
        public string EColon { get; set; }
        public string EMunic { get; set; }
        public string ELoc { get; set; }
        public string ERef { get; set; }
        public string EEdo { get; set; }
        public string Epais { get; set; }
        public string ECP { get; set; }
        public string Eemail { get; set; }
        public string RRFC { get; set; }
        public string RNombre { get; set; }
        public string RDomFiscal { get; set; }
        public string RRegFiscal { get; set; }
        public string RResFiscal { get; set; }
        public string RNumRegTrib { get; set; }
        public string RUsoCfdi { get; set; }
        public string RCalle { get; set; }
        public string RNoext { get; set; }
        public string RColon { get; set; }
        public string RLoc { get; set; }
        public string RRef { get; set; }
        public string RMunic { get; set; }
        public string REdo { get; set; }
        public string Rpais { get; set; }
        public string RCP { get; set; }
        public string RGLN { get; set; }
        public string PrNoProv { get; set; }
        public string PrGLN { get; set; }
        public string RmNombre { get; set; }
        public string RmGLN { get; set; }
        public string RmCalle { get; set; }
        public string RmMunic { get; set; }
        public string RmEdo { get; set; }
        public string Rmpais { get; set; }
        public string RmCP { get; set; }
        public int? NumPeriodos { get; set; }
        public string TpNoSP { get; set; }
        public string NoSP { get; set; }
        public string Cont { get; set; }
        public string NombreCon { get; set; }
        public string EmailCont { get; set; }
        public string Invflagtype { get; set; }
        public bool? NAIVA { get; set; }
        public bool? Exento { get; set; }
        public string Exportacion { get; set; }
        public string wwho { get; set; }
        public DateTime? wwhen { get; set; }
    }

    public class InvoiceDetailDTO
    {
        public int? lydtlsid { get; set; }
        public int? lyheaderid { get; set; }
        public int Numlin { get; set; }
        public string ClaveProdServ { get; set; }
        public string ClaveUnidad { get; set; }
        public string EAN { get; set; }
        public string CodigoArt { get; set; }
        public string CodArtPro { get; set; }
        public decimal Cant { get; set; }
        public string Desc { get; set; }
        public decimal DescuentoArt { get; set; }
        public string UM { get; set; }
        public decimal PrecMX { get; set; }
        public decimal PrecBruto { get; set; }
        public decimal ImporMX { get; set; }
        public string ObjetoImp { get; set; }
        public string NotasImp { get; set; }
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
        public decimal PorImpT { get; set; }
        public decimal ImporImpT { get; set; }
        public string DescTipoImpR { get; set; }
        public string CategImpR { get; set; }
        public decimal BaseImpR { get; set; }
        public string TipoFactorR { get; set; }
        public decimal PorImpR { get; set; }
        public decimal ImporImpR { get; set; }
        public string NivOrdComp { get; set; }
        public string LinOrdComp { get; set; }
        public string NoReleased { get; set; }
        public string Notaslin { get; set; }
        public string IENumPalet { get; set; }
        public string ILNumLote { get; set; }
        public string ILFechaLote { get; set; }
        public string DtIndDC { get; set; }
        public decimal DtPorcentaje { get; set; }
        public decimal DtImporte { get; set; }
        public string DtTipo { get; set; }
        public string DescTipoImp { get; set; }
        public string Fraccion { get; set; }
        public string wwho { get; set; }
        public DateTime? wwhen { get; set; }
    }

    public class InvoiceAmountDTO
    {
        public int? lyamountid { get; set; }
        public int? lyheaderid { get; set; }
        public string TpMonto { get; set; }
        public decimal Monto { get; set; }
        public decimal TotNeto { get; set; }
        public decimal TotBruto { get; set; }
        public decimal TotImpR { get; set; }
        public decimal TotImpT { get; set; }
        public decimal TotImp { get; set; }
        public decimal TotCargDesc { get; set; }
        public decimal Importe { get; set; }
        public string ImpLetra { get; set; }
        public string ObjectImp { get; set; }
        public string TCOtros { get; set; }
        public decimal BaseImpT { get; set; }
        public string TipImpR { get; set; }
        public decimal MonImpR { get; set; }
        public string TipImpT { get; set; }
        public string TipFactT { get; set; }
        public decimal PorImpT { get; set; }
        public decimal PorImpR { get; set; }
        public decimal MonImpT { get; set; }
        public string Campo1 { get; set; }
        public string wwho { get; set; }
        public DateTime? wwhen { get; set; }
    }

    public class TaxConfigDTO
    {
        public string taxx { get; set; }
        public decimal maxvalue { get; set; }
        public string factor { get; set; }
    }

    public class SelectValueDTO
    {
        public string value { get; set; }
        public string description { get; set; }
        public string code { get; set; }
    }

    public class POCostDTO
    {
        public decimal RELPRC { get; set; }
        public string PRCPO { get; set; }
    }

    public class POCostWithPartNoDTO
    {
        public string partno { get; set; }
        public string pritnb { get; set; }
        public decimal RELPRC { get; set; }
        public string PRCPO { get; set; }
    }

    public class PackingListEnrichedDTO
    {
        public long packingid { get; set; }
        public long referencesid { get; set; }
        public string customer { get; set; }
        public DateTime? shipmentdate { get; set; }
        public int? bultos { get; set; }
        public string customerpn { get; set; }
        public string partnumber { get; set; }
        public string description { get; set; }
        public decimal qty { get; set; }
        public string containertype { get; set; }
        public decimal cqty { get; set; }
        public decimal weight { get; set; }
        public string pedimento { get; set; }
        public decimal costo { get; set; }
        public string um { get; set; }
        public string company { get; set; }
        public string destine { get; set; }
        public string fraccion { get; set; }
        public string poNumber { get; set; }
        public decimal poPrice { get; set; }
    }
}
