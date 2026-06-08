namespace ElectronicInvoiceV2_API.Models
{
    public class PackingList
    {
        public long packingid { get; set; }
        public long referencesid { get; set; }
        public string? customer { get; set; }
        public DateTime shipmentdate { get; set; }
        public int bultos { get; set; }
        public string? customerpn { get; set; }
        public string? partnumber { get; set; }
        public string? description { get; set; }
        public decimal qty { get; set; }
        public string? containertype { get; set; }
        public decimal cqty { get; set; }
        public decimal weight { get; set; }
        public string? pedimento { get; set; }
        public decimal costo { get; set; }
        public string? um { get; set; }
        public string? company { get; set; }
        public string? destine { get; set; }
        public string? usr { get; set; }
        public string? wwho { get; set; }
        public DateTime wwhen { get; set; }
        public DateTime fecha { get; set; }
        public string? fraccion { get; set; }

    }


    public class StatusPacking
    {
        public int statusid { get; set; }
        public long referencesid { get; set; }
        public string statusinitial { get; set; }
        public string statusfinal { get; set; }
        public string wwho { get; set; }
        public DateTime wwhen { get; set; }
    }

}
