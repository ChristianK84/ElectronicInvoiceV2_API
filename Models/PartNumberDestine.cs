namespace ElectronicInvoiceV2_API.Models
{
    public class PartNumberDestine
    {
        public int pndestineid { get; set; }
        public string? asdmpartnumber { get; set; }
        public string? customer { get; set; }
        public string? customerpn { get; set; }
        public string? description { get; set; }
        public decimal? stdpack { get; set; }
        public decimal? weightpc { get; set; }
        public string? containerbox { get; set; }
        public string? container { get; set; }
        public decimal? weightcontainer { get; set; }
        public decimal? cwpcs { get; set; }
        public int? cboxeslayer { get; set; }
        public int? lyerperpallet { get; set; }
        public int? boxeperpallet { get; set; }
        public string? palletdimension { get; set; }
        public int? palletweight { get; set; }
        public int? stac { get; set; }
        public string? company { get; set; }
        public string? wwho { get; set; }
        public DateTime? wwhen { get; set; }
        public string? destine { get; set; }
        public string? usr { get; set; }
        public string? rstat { get; set; }
    }

    public class Company
    {
        public int company { get; set; }
        public string? nomenclatura { get; set; }
        public string? comname { get; set; }
        public string? rfc {  get; set; }
    }


    public class PartNumberUM 
    {
        public decimal costo { get; set; }
        public string? um { get; set; }
    }

}
