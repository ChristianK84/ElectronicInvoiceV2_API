using ElectronicInvoiceV2_API.Models;
using System.Data;
using System.Reflection;

namespace ElectronicInvoiceV2_API.Helpers
{
    public class EmbarquesHelper
    {

        public static List<StatusPacking> getReferenceList(string statusInicial, string statusFinal)
        {
            List<StatusPacking> statusList = new List<StatusPacking>();
            try
            {
                if (!string.IsNullOrEmpty(statusInicial))
                {
                    string qStatusList = $"SELECT * FROM statuspacking WHERE statusinitial='{statusInicial.Trim()}' and statusfinal='{statusFinal.Trim()}'";
                    // En prod Cambiar Finances por el Connection string que apunte a la BD correcta
                    statusList = DataAccess.FromQueryListOf<StatusPacking>(qStatusList, "Finances");


                }
            }
            catch (Exception e)
            {

                statusList = new List<StatusPacking>();
            }

            return statusList;
        }

        public static List<PackingList> getPackingList(int ReferenceID, string Status)
        {
            List<PackingList> packingList = new List<PackingList>(); 
            try
            {
                if (ReferenceID > 0 && !string.IsNullOrEmpty(Status)) 
                {
                    string qPackingList = $"SELECT * FROM packinglist WHERE referencesid in (SELECT referencesid FROM statuspacking WHERE statusinitial = '{Status.Trim()}' AND statusfinal = '') and referencesid = {ReferenceID}";
                    // En prod Cambiar Finances por el Connection string que apunte a la BD correcta
                    packingList = DataAccess.FromQueryListOf<PackingList>(qPackingList, "Finances");


                }
            }
            catch (Exception e) {

                packingList = new List<PackingList>();
            }

            return packingList;
        }


        public static PackingList getPackingListByID(int PackingID)
        {
            PackingList packingList = new PackingList();

            try
            {
                if (PackingID > 0)
                {
                    string qPackingList = $"SELECT * FROM packinglist WHERE packingid = {PackingID}";

                    // En prod Cambiar Finances por el Connection string que apunte a la BD correcta
                    packingList = DataAccess.FromQueryObject<PackingList>(qPackingList, "Finances");

                }
            }
            catch (Exception e)
            {

                packingList = new PackingList();
            }

            return packingList;
        }


        public static bool updatePackingList(PackingList packingList)
        {
            bool result = false;

            try
            {
                if (packingList != null)
                {
                    string qUpdatePackingList = $"UPDATE packinglist SET bultos = {packingList.bultos}, customerpn = '{packingList.customerpn}', partnumber = '{packingList.partnumber}', description = '{packingList.description}', qty = {packingList.qty}, containertype = '{packingList.containertype}', cqty = {packingList.cqty}, weight = {packingList.weight}  WHERE packingid = {packingList.packingid}";

                    // En prod Cambiar Finances por el Connection string que apunte a la BD correcta
                    DataAccess.FromQueryDatatable(qUpdatePackingList, "Finances");
                    result = true;
                }
            }
            catch (Exception e)
            {

                result = false;
            }

            return result;
        }


        public static bool deletePackingList(int PackingID)
        {
            bool result = false;

            try
            {
                if (PackingID > 0)
                {
                    string qDeletePackingList = $"DELETE FROM packinglist WHERE packingid = {PackingID}";

                    DataAccess.FromQueryDatatable(qDeletePackingList, "Finances");
                    result = true;
                }

            }
            catch (Exception e)
            {

                result = false;
            }

            return result;
        }


        public static List<Company> getCompanies()
        {
            List<Company> companiesList = new List<Company>();
            try
            {
                string qCompaniesList = "SELECT DISTINCT us.company, ISNULL(fc.nomenclatura,'UNK') AS nomenclatura, ISNULL(fc.comname,'UNKNOWN') AS comname, ISNULL(fc.rfc,'XAXX010101000') AS rfc FROM userstockroom us LEFT JOIN fiscalcompany fc ON us.company = fc.company ";

                companiesList = DataAccess.FromQueryListOf<Company>(qCompaniesList, "Finances");

            }
            catch (Exception e)
            {

                companiesList = new List<Company>();
            }

            return companiesList;
        }


        public static List<PartNumberDestine> getPartNumberDestine(int CompanyID)
        {
            List<PartNumberDestine> partNumberDestines = new List<PartNumberDestine>();
            try
            {
                string qPartNumberDestineList = $"SELECT * FROM partnumberdestine WHERE company = {CompanyID}";

                partNumberDestines = DataAccess.FromQueryListOf<PartNumberDestine>(qPartNumberDestineList, "Finances");

            }
            catch (Exception e)
            {

                partNumberDestines = new List<PartNumberDestine>();
            }

            return partNumberDestines;
        }

        public static bool AgregarPartNumberDestine(PartNumberDestine partNumberDestine)
        {
            
            try
            {
                string qAddPartNumberDestine = $@"
                INSERT INTO PartNumberDestine (
                    asdmpartnumber, customer, customerpn, description, stdpack,
                    weightpc, containerbox, container, weightcontainer, cwpcs,
                    cboxeslayer, lyerperpallet, boxeperpallet, palletdimension,
                    palletweight, stac, company, wwho, wwhen, destine, usr, rstat
                ) OUTPUT INSERTED.pndestineid VALUES ('{partNumberDestine.asdmpartnumber}', '{partNumberDestine.customer}', '{partNumberDestine.customerpn}', '{partNumberDestine.description}', {partNumberDestine.stdpack},{partNumberDestine.weightpc}, '{partNumberDestine.containerbox}', '{partNumberDestine.container}', {partNumberDestine.weightcontainer}, {partNumberDestine.cwpcs},{partNumberDestine.cboxeslayer}, {partNumberDestine.lyerperpallet}, {partNumberDestine.boxeperpallet}, '{partNumberDestine.palletdimension}',{partNumberDestine.palletweight}, {partNumberDestine.stac}, '{partNumberDestine.company}', '{partNumberDestine.wwho}', '{DateTime.Now.ToString("yyyy-MM-dd")}', '{partNumberDestine.destine}', '{partNumberDestine.usr}', '{partNumberDestine.rstat}')";

                DataTable dtResult = DataAccess.FromQueryDatatable(qAddPartNumberDestine, "Finances");

                return dtResult.Rows.Count > 0;
            }
            catch (Exception e)
            {
                return false;
            }

        }


        public static bool ActualizarPartNumberDestine(PartNumberDestine partNumberDestine)
        {

            try
            {
                string qUpdatePartNumberDestine = $@"UPDATE PartNumberDestine SET asdmpartnumber = '{partNumberDestine.asdmpartnumber}', customer = '{partNumberDestine.customer}', customerpn = '{partNumberDestine.customerpn}', description = '{partNumberDestine.description}', stdpack = {partNumberDestine.stdpack}, weightpc = {partNumberDestine.weightpc}, containerbox = '{partNumberDestine.containerbox}', container = '{partNumberDestine.container}', weightcontainer = {partNumberDestine.weightcontainer}, cwpcs = {partNumberDestine.cwpcs}, cboxeslayer = {partNumberDestine.cboxeslayer}, lyerperpallet = {partNumberDestine.lyerperpallet}, boxeperpallet = {partNumberDestine.boxeperpallet}, palletdimension = '{partNumberDestine.palletdimension}', palletweight = {partNumberDestine.palletweight}, stac = {partNumberDestine.stac}, company = '{partNumberDestine.company}', wwho = '{partNumberDestine.wwho}', wwhen = '{partNumberDestine.wwhen}', destine = '{partNumberDestine.destine}', usr = '{partNumberDestine.usr}', rstat = '{partNumberDestine.rstat}' WHERE pndestineid = {partNumberDestine.pndestineid}";

                DataAccess.FromQueryDatatable(qUpdatePartNumberDestine, "Finances");

                return true;
            }
            catch (Exception e)
            {
                return false;
            }

        }

        public static bool enablePartNumberDestine(int partNumberDestineID)
        {
            try
            {
                if (partNumberDestineID > 0)
                {

                    string qDisablePartNumberDestine = $"UPDATE partnumberdestine SET rstat='E' WHERE pndestineid = {partNumberDestineID}";

                    DataAccess.FromQueryDatatable(qDisablePartNumberDestine, "Finances");

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public static bool disablePartNumberDestine(int partNumberDestineID)
        {
            try
            {
                if(partNumberDestineID > 0)
                {

                    string qDisablePartNumberDestine = $"UPDATE partnumberdestine SET rstat='D' WHERE pndestineid = {partNumberDestineID}";

                    DataAccess.FromQueryDatatable(qDisablePartNumberDestine, "Finances");

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception e)
            {
                return false;
            }
        }


        public static PartNumberUM getPackingListCostUM(string partNumber) 
        {
            PartNumberUM partNumberUM = new PartNumberUM();

            try
            {
                if (!string.IsNullOrEmpty(partNumber))
                {

                    string qPartNumberUM = $"SELECT COALESCE(relprc,0) AS Costo, ( SELECT ppun35 FROM ault2f3.inp35 WHERE pnum35=IN.partno FETCH FIRST ROW ONLY ) AS UM FROM futdtalib.scpprice IN WHERE partno ='{partNumber}' ORDER BY MNTYY DESC FETCH FIRST ROW ONLY";

                    partNumberUM = DataAccess.FromQueryObjectAS400<PartNumberUM>(qPartNumberUM, "AS400");

                    return partNumberUM;
                }
                else
                {
                    return partNumberUM;
                }
            }
            catch (Exception e)
            {
                return partNumberUM;
            }
        }

        //Pendiente
        public static bool updatePackingListCostUM(string partNumber, double costo,string um, string descripcion)
        {
            bool result = false;

            try
            {
                if (!string.IsNullOrEmpty(partNumber) && costo > 0)
                {

                    string qPartNumberUM = $"SELECT COALESCE(relprc,0) AS Costo, ( SELECT ppun35 FROM ault2f3.inp35 WHERE pnum35=IN.partno FETCH FIRST ROW ONLY ) AS UM FROM futdtalib.scpprice IN WHERE partno ='{partNumber}' ORDER BY MNTYY DESC FETCH FIRST ROW ONLY";

                    //partNumberUM = DataAccess.FromQueryObjectAS400<PartNumberUM>(qPartNumberUM, "AS400");

                    return result;
                }
                else
                {
                    return result;
                }
            }
            catch (Exception e)
            {
                return result;
            }
        }


    }
}
