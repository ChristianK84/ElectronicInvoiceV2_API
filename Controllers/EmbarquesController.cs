using ElectronicInvoiceV2_API.Helpers;
using ElectronicInvoiceV2_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicInvoiceV2_API.Controllers
{
    [Route("api/Embarques")]
    [Authorize]
    [ApiController]
    public class EmbarquesController : ControllerBase
    {

        [HttpGet]
        [Route("getReferenceList")]
        public ActionResult getReferenceList(string statusInicial, string statusFinal = "")
        {
            List<StatusPacking> statusPacking = EmbarquesHelper.getReferenceList(statusInicial, statusFinal);

            return Ok(statusPacking);
        }

        [HttpGet]
        [Route("getPackingList")]
        public ActionResult getPackingList(int ReferenceID, string Status)
        {
            List<PackingList> packingList = EmbarquesHelper.getPackingList(ReferenceID, Status);

            return Ok(packingList);
        }

        [HttpGet]
        [Route("getPackingListByID")]
        public ActionResult getPackingListByID(int PackingID)
        {
            PackingList packingList = EmbarquesHelper.getPackingListByID(PackingID);

            return Ok(packingList);
        }

        [HttpPost]
        [Route("updatePackingList")]
        public ActionResult updatePackingList(PackingList packingList)
        {
            bool result = EmbarquesHelper.updatePackingList(packingList);

            return Ok(result);
        }

        [HttpGet]
        [Route("deletePackingList")]
        public ActionResult deletePackingList(int PackingID)
        {
            bool result = EmbarquesHelper.deletePackingList(PackingID);

            return Ok(result);
        }

        [HttpGet]
        [Route("getCompanies")]
        public ActionResult getCompanies()
        {
            List<Company> companies = EmbarquesHelper.getCompanies();

            return Ok(companies);
        }

        [HttpGet]
        [Route("getPartNumberDestine")]
        public ActionResult getPartNumberDestine(int CompanyID)
        {
            List<PartNumberDestine> partNumberDestines = EmbarquesHelper.getPartNumberDestine(CompanyID);

            return Ok(partNumberDestines);
        }

        [HttpPost]
        [Route("AddUpdatePartNumberDestine")]
        public ActionResult<PartNumberDestine> AddUpdatePartNumberDestine([FromBody] PartNumberDestine model)
        {

            bool result = false;

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (model.pndestineid == 0)
            {
                result = EmbarquesHelper.AgregarPartNumberDestine(model);
            }
            else
            {
                result = EmbarquesHelper.ActualizarPartNumberDestine(model);
            }

            return Ok(true);
        }

        [HttpGet]
        [Route("enablePartNumberDestine")]
        public ActionResult enablePartNumberDestine(int partNumberDestineID)
        {
            bool result = false;

            result = EmbarquesHelper.enablePartNumberDestine(partNumberDestineID);

            return Ok(result);
        }

        [HttpGet]
        [Route("disablePartNumberDestine")]
        public ActionResult disablePartNumberDestine(int partNumberDestineID)
        {
            bool result = false;

            result = EmbarquesHelper.disablePartNumberDestine(partNumberDestineID);

            return Ok(result);
        }

        [HttpGet]
        [Route("getPackingListCostUM")]
        public ActionResult getPackingListCostUM(string partNumber)
        {
            PartNumberUM partNumberUM = new PartNumberUM();

            partNumberUM = EmbarquesHelper.getPackingListCostUM(partNumber);

            return Ok(partNumberUM);
        }

        [HttpGet]
        [Route("updatePackingListCostUM")]
        public ActionResult updatePackingListCostUM(string partNumber, double costo, string um, string descripcion)
        {
            bool result = false;

            result = EmbarquesHelper.updatePackingListCostUM(partNumber, costo, um, descripcion);

            return Ok(result);
        }

    }
}
