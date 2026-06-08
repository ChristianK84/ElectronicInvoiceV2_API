using ElectronicInvoiceV2_API.Helpers;
using ElectronicInvoiceV2_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ElectronicInvoiceV2_API.Controllers
{
    [Route("api/Finances")]
    [Authorize]
    [ApiController]
    public class FinancesController : ControllerBase
    {

        #region COMPLEMENTO DE PAGO

        [HttpGet]
        [Route("getListCustomerInvoice")]
        public ActionResult getListCustomerInvoice()
        {
            bool success;
            string message = string.Empty;

            List<CustomerInvoice> customers = FinancesHelper.getListCustomerInvoice(out success, out message);

            return Ok(new {success = success, data = customers, message = message });
        }

        //Pendiente 
        [HttpPost]
        [Route("validarFactura")]
        public ActionResult validarFactura(int clienteID, int MonedaID, string numeroFactura)
        {

            return Ok();
        }


        [HttpPost]
        [Route("uploadZIPFile")]
        public ActionResult uploadZIPFile([FromForm] IFormFile archivo)
        {

            bool success = false;
            string message = "No se adjuntó ningún archivo";

            if (archivo == null || archivo.Length == 0)
            {
                return Ok(new {success = success, data = "", message = message });
            }

            ComplementoDTO complementoDTO = FinancesHelper.uploadZIPFile(archivo, out success, out message);

            return Ok(new { success = success, data = complementoDTO, message = message });
        }



        [HttpPost]
        [Route("enviarComplementoDTO")]
        public ActionResult enviarComplementoDTO([FromBody] JsonElement data)
        {

            // Extraer los objetos del JsonElement
            var complementoJson = data.GetProperty("complemento").GetRawText();
            var userJson = data.GetProperty("user").GetRawText();

            // Deserializar a tus clases
            var complemento = JsonSerializer.Deserialize<ComplementoDTO>(complementoJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            var user = JsonSerializer.Deserialize<UserLoginDTO>(userJson);

            bool success = false;
            string message = "Ocurrio un error al enviar el complemento";

            //Aqui va la logica para procesar el complementoDTO
            FinancesHelper.enviarComplementoDTO(complemento,user, out success, out message);

            return Ok(new { success = success, data = "", message = message });
        }

        #endregion

        #region GENERAR ARCHIVO

        [HttpGet]
        [Route("getInvoiceTypes")]
        public ActionResult getInvoiceTypes()
        {
            var data = FinancesHelper.getInvoiceTypes(out bool success, out string message);
            return Ok(new { success, data, message });
        }

        [HttpGet]
        [Route("getPaymentMethods")]
        public ActionResult getPaymentMethods()
        {
            var data = FinancesHelper.getPaymentMethods(out bool success, out string message);
            return Ok(new { success, data, message });
        }

        [HttpGet]
        [Route("getFormaPago")]
        public ActionResult getFormaPago()
        {
            var data = FinancesHelper.getFormaPago(out bool success, out string message);
            return Ok(new { success, data, message });
        }

        [HttpGet]
        [Route("getServProducts")]
        public ActionResult getServProducts()
        {
            var data = FinancesHelper.getServProducts(out bool success, out string message);
            return Ok(new { success, data, message });
        }

        [HttpGet]
        [Route("getUsoCfdi")]
        public ActionResult getUsoCfdi()
        {
            var data = FinancesHelper.getUsoCfdi(out bool success, out string message);
            return Ok(new { success, data, message });
        }

        [HttpGet]
        [Route("getUM")]
        public ActionResult getUM()
        {
            var data = FinancesHelper.getUM(out bool success, out string message);
            return Ok(new { success, data, message });
        }

        [HttpGet]
        [Route("getFiscalCompany")]
        public ActionResult getFiscalCompany(string company)
        {
            var data = FinancesHelper.getFiscalCompany(company, out bool success, out string message);
            return Ok(new { success, data, message });
        }

        [HttpGet]
        [Route("getTax")]
        public ActionResult getTax(string taxName)
        {
            var data = FinancesHelper.getTax(taxName, out bool success, out string message);
            return Ok(new { success, data, message });
        }

        [HttpGet]
        [Route("getClients")]
        public ActionResult getClients()
        {
            var data = FinancesHelper.getClients(out bool success, out string message);
            return Ok(new { success, data, message });
        }

        [HttpGet]
        [Route("getPackingListToInvoice")]
        public ActionResult getPackingListToInvoice()
        {
            var data = FinancesHelper.getPackingListToInvoice(out bool success, out string message);
            return Ok(new { success, data, message });
        }

        [HttpGet]
        [Route("getPackingListDetails")]
        public ActionResult getPackingListDetails(long referencesid)
        {
            var data = FinancesHelper.getPackingListDetails(referencesid, out bool success, out string message);
            return Ok(new { success, data, message });
        }

        [HttpGet]
        [Route("getFiscalCompanies")]
        public ActionResult getFiscalCompanies()
        {
            var data = FinancesHelper.getFiscalCompanies(out bool success, out string message);
            return Ok(new { success, data, message });
        }

        [HttpGet]
        [Route("getCustomerInvoiceByType")]
        public ActionResult getCustomerInvoiceByType(string customer, string type, string company)
        {
            var data = FinancesHelper.getCustomerInvoiceByType(customer, type, company, out bool success, out string message);
            return Ok(new { success, data, message });
        }

        [HttpGet]
        [Route("getCustomerInvoiceByDestine")]
        public ActionResult getCustomerInvoiceByDestine(string customer, string destine, string type)
        {
            var data = FinancesHelper.getCustomerInvoiceByDestine(customer, destine, type, out bool success, out string message);
            return Ok(new { success, data, message });
        }

        [HttpGet]
        [Route("getCostPOByPartNumber")]
        public ActionResult getCostPOByPartNumber(string partNumber)
        {
            var data = FinancesHelper.getCostPOByPartNumber(partNumber, out bool success, out string message);
            return Ok(new { success, data, message });
        }

        [HttpGet]
        [Route("getPackingListDetailsEnriched")]
        public ActionResult getPackingListDetailsEnriched(long referencesid)
        {
            var data = FinancesHelper.getPackingListDetailsEnriched(referencesid, out bool success, out string message);
            return Ok(new { success, data, message });
        }

        [HttpGet]
        [Route("getRelationTypes")]
        public ActionResult getRelationTypes()
        {
            var data = FinancesHelper.getRelationTypes(out bool success, out string message);
            return Ok(new { success, data, message });
        }

        [HttpPost]
        [Route("generateInvoice")]
        public ActionResult generateInvoice([FromBody] JsonElement data)
        {
            var invoiceJson = data.GetProperty("invoice").GetRawText();

            var invoice = JsonSerializer.Deserialize<InvoiceDTO>(invoiceJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (data.TryGetProperty("user", out var userProp))
            {
                var userJson = userProp.GetRawText();
                invoice.User = JsonSerializer.Deserialize<UserLoginDTO>(userJson);
            }

            FinancesHelper.generateInvoice(invoice, out bool success, out string message);

            return Ok(new { success, data = "", message });
        }

        #endregion


    }
}
