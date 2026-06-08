using ElectronicInvoiceV2_API.Models;
using Microsoft.AspNetCore.Hosting.Server;
using System;
using System.Data;
using System.IO.Compression;
using System.Reflection.Metadata;
using System.Text.RegularExpressions;
using System.Xml;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ElectronicInvoiceV2_API.Helpers
{
    public class FinancesHelper
    {

        //Obtener Lista de Clientes
        public static List<CustomerInvoice> getListCustomerInvoice(out bool success, out string message)
        {
            List<CustomerInvoice> customerInvoices = new List<CustomerInvoice>();

            try
            {
                string qListCustomers = @"SELECT clientID,cttype,rfc,client,tipocliente,iva1,iva2,company,regfiscal 
                                  FROM customerinvoice 
                                  WHERE cttype = 'C' 
                                  ORDER BY client ASC";

                customerInvoices = DataAccess.FromQueryListOf<CustomerInvoice>(qListCustomers, "Finances");

                if (customerInvoices.Count == 0)
                {
                    success = false;
                    message = "No se encontraron clientes.";
                    return new List<CustomerInvoice>();
                }

                success = true;
                message = "Clientes obtenidos correctamente.";
                return customerInvoices;
            }
            catch (Exception ex)
            {
                success = false;
                message = $"Error al obtener clientes: {ex.Message}";
                return new List<CustomerInvoice>();
            }
        }


        public static ComplementoDTO uploadZIPFile(IFormFile archivo, out bool success, out string message)
        {
            //bool success = false;
            ComplementoDTO complementoDTO = new ComplementoDTO();

            try
            {
                // 1. Guardar el archivo ZIP 

                //Obtener ruta base 
                string rootPath = Directory.GetCurrentDirectory();

                var fechaActual = DateTime.Now.ToString("yyyy-MM-dd");
                var directorioCargas = Path.Combine(rootPath, "Documentos", "ZIP", fechaActual);

                Directory.CreateDirectory(directorioCargas);

                //Archivo_{DateTime.Now:HHmmss}_{}
                var fileName = Path.GetFileNameWithoutExtension(archivo.FileName) + ".zip";
                var fullPath = Path.Combine(directorioCargas, fileName);

                //Guardar el archivo
                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    archivo.CopyTo(stream);
                }


                //2. Descomprimir el archivo ZIP 

                string folderPath = AuxiliarHelper.unzipFile(fullPath, out success, out message);

                if (string.IsNullOrEmpty(folderPath))
                {
                    success = false;
                    message = "El folder del archivo ZIP no existe.";
                    return complementoDTO;
                }

                //3. Leer los archivos XML y crear lista de Facturas
                 complementoDTO = ProcesarFacturas(folderPath, out success, out message);
                //List<Factura> facturas = MapearFacturaDesdeXml(folderPath, out success, out message, ref complementoDTO);


                //resultadoProcesamiento = ProcesarArchivos(folderPath, out success, out message);


                //success = true;
                //message = "Archivo guardado correctamente";
                return complementoDTO;
            }
            catch (Exception ex)
            {
                success = false;
                message = "Error al guardar el archivo";
                return complementoDTO;
            }

        }


        public static ComplementoDTO ProcesarFacturas(string folderPath, out bool success, out string message)
        {

            ComplementoDTO complemento = new ComplementoDTO();
            List<Factura> facturas = new List<Factura>();
            success = false;
            message = "Error general al procesar el XML";

            try
            {

                if (!string.IsNullOrEmpty(folderPath) && Directory.Exists(folderPath))
                {

                    var archivosXml = Directory.GetFiles(folderPath, "*.xml", SearchOption.AllDirectories);

                    string nextFolio = string.Empty;

                    foreach (var archivo in archivosXml)
                    {
                        var factura = new Factura();
                        var xmlDoc = new XmlDocument();


                        try
                        {
                            using (var reader = XmlReader.Create(archivo))
                            {
                                xmlDoc.Load(reader);
                            }


                            var nsManager = GetNamespaceManager(xmlDoc);

                            // ===== COMPROBANTE =====
                            var comprobanteNode = xmlDoc.SelectSingleNode("//cfdi:Comprobante", nsManager);
                            if (comprobanteNode != null)
                            {
                                var attr = comprobanteNode.Attributes;
                                factura.Serie = attr?["Serie"]?.Value ?? "";
                                factura.Folio = attr?["Folio"]?.Value ?? "";
                                factura.Fecha = attr?["Fecha"]?.Value ?? DateTime.Now.ToString("s");
                                factura.FormaPago = attr?["FormaPago"]?.Value ?? "";
                                factura.CondicionesDePago = attr?["CondicionesDePago"]?.Value ?? "";
                                factura.SubTotal = decimal.TryParse(attr?["SubTotal"]?.Value, out var subTotal) ? subTotal : 0;
                                factura.Descuento = decimal.TryParse(attr?["Descuento"]?.Value, out var descuento) ? descuento : 0;
                                factura.TotalFactura = decimal.TryParse(attr?["Total"]?.Value, out var totalFactura) ? totalFactura : 0;
                                factura.Moneda = attr?["Moneda"]?.Value ?? "";
                                factura.TipoCambio = attr?["TipoCambio"]?.Value ?? "";
                                factura.TipoComprobante = attr?["TipoDeComprobante"]?.Value ?? "";
                                factura.Exportacion = attr?["Exportacion"]?.Value ?? "";
                                factura.MetodoPago = attr?["MetodoPago"]?.Value ?? "";
                                factura.LugarExpedicion = attr?["LugarExpedicion"]?.Value ?? "";
                                factura.Confirmacion = attr?["Confirmacion"]?.Value ?? "";
                                factura.Version = attr?["Version"]?.Value ?? "";
                            }

                            /*Validaciones*/
                            decimal total = factura.TotalFactura;
                            if (!long.TryParse(factura.Folio, out var folioNumerico))
                            {
                                continue;
                                //success = false;
                                //message = "El folio no es un número válido";
                                //return new List<Factura>();
                            }
                            factura = GetAmounPaymentInvoice(folioNumerico,factura);

                            // Saltar si no hay diferencia
                            if (factura.ImporteSaldoAnterior == 0) continue;
                            //if (factura.SaldoInsoluto == 0) continue;

                            // Formatear tipo de comprobante para version 3.2
                            if (factura.Version == "3.2" && factura.TipoComprobante?.ToLower() == "ingreso")
                            {
                                factura.TipoComprobante = "I";
                            }


                            // ===== EMISOR =====
                            var emisorNode = xmlDoc.SelectSingleNode("//cfdi:Emisor", nsManager);
                            if (emisorNode != null)
                            {
                                factura.Emisor = new Emisor
                                {
                                    Rfc = emisorNode?.Attributes?["Rfc"]?.Value ?? "",
                                    Nombre = emisorNode?.Attributes?["Nombre"]?.Value ?? "",
                                    RegimenFiscal = emisorNode?.Attributes?["RegimenFiscal"]?.Value ?? ""
                                };


                            }
                            else
                            {
                                factura.Emisor = new Emisor(); // evita null
                            }


                            // ===== RECEPTOR =====
                            var receptorNode = xmlDoc.SelectSingleNode("//cfdi:Receptor", nsManager);

                            if (receptorNode != null)
                            {
                                factura.Receptor = new Receptor
                                {
                                    Rfc = receptorNode?.Attributes?["Rfc"]?.Value ?? "",
                                    Nombre = receptorNode?.Attributes?["Nombre"]?.Value ?? "",
                                    UsoCFDI = receptorNode?.Attributes?["UsoCFDI"]?.Value ?? "",
                                    DomicilioFiscalReceptor = receptorNode?.Attributes?["DomicilioFiscalReceptor"]?.Value ?? "",
                                    RegimenFiscalReceptor = receptorNode?.Attributes?["RegimenFiscalReceptor"]?.Value ?? ""
                                };
                            }
                            else
                            {
                                factura.Receptor = new Receptor();
                            }


                            // Lógica especial para serie DP
                            if (factura.Serie?.ToUpper() == "DP")
                            {
                                var rfcEmisor = factura.Emisor.Rfc;
                                var nombreEmisor = factura.Emisor.Nombre;

                                factura.Emisor.Rfc = factura.Receptor.Rfc;
                                factura.Emisor.Nombre = factura.Receptor.Nombre;

                                factura.Receptor.Rfc = rfcEmisor;
                                factura.Receptor.Nombre = nombreEmisor;
                            }

                            // ====== DATOS FISCALES ======= //                

                            if (complemento.DatosFiscales == null && (factura.Emisor != null && factura.Receptor != null))
                            {
                                complemento.DatosFiscales = new DatosFiscales
                                {
                                    Serie = factura.Serie,
                                    LugarExpedicion = factura.LugarExpedicion,
                                    RfcEmisor = factura.Emisor?.Rfc,
                                    RegimenFiscal = factura.Emisor?.RegimenFiscal,
                                    NombreEmisor = factura.Emisor?.Nombre,
                                    RfcReceptor = factura.Receptor?.Rfc,
                                    NombreReceptor = factura.Receptor?.Nombre,
                                    MontoTotal = factura.TotalFactura
                                };
                            }


                            // ===== UUID desde Timbre Fiscal Digital (en complemento) =====
                            var uuidNode = xmlDoc.SelectSingleNode("//cfdi:Complemento//tfd:TimbreFiscalDigital", nsManager);
                            factura.Uuid = uuidNode?.Attributes?["UUID"]?.Value ?? "";

                            if (!string.IsNullOrEmpty(factura.Uuid))
                            {
                                AuxiliarHelper.RegistrarUuidEnBaseDatos(factura.Folio, factura.Uuid);
                            }


                            // ===== CONCEPTOS =====
                            var conceptosNodes = xmlDoc.SelectNodes("//cfdi:Concepto", nsManager);
                            if (conceptosNodes != null)
                            {
                                foreach (XmlNode conceptoNode in conceptosNodes)
                                {
                                    var concepto = new Concepto
                                    {
                                        ClaveProdServ = conceptoNode.Attributes?["ClaveProdServ"]?.Value ?? "",
                                        NoIdentificacion = conceptoNode.Attributes?["NoIdentificacion"]?.Value ?? "",
                                        Cantidad = decimal.TryParse(conceptoNode.Attributes?["Cantidad"]?.Value, out var cantidad) ? cantidad : 0,
                                        ClaveUnidad = conceptoNode.Attributes?["ClaveUnidad"]?.Value ?? "",
                                        Unidad = conceptoNode.Attributes?["Unidad"]?.Value ?? "",
                                        Descripcion = conceptoNode.Attributes?["Descripcion"]?.Value ?? "",
                                        ValorUnitario = decimal.TryParse(conceptoNode.Attributes?["ValorUnitario"]?.Value, out var vu) ? vu : 0,
                                        Importe = decimal.TryParse(conceptoNode.Attributes?["Importe"]?.Value, out var imp) ? imp : 0,
                                        Descuento = decimal.TryParse(conceptoNode.Attributes?["Descuento"]?.Value, out var desc) ? desc : 0,
                                        ObjetoImp = conceptoNode.Attributes?["ObjetoImp"]?.Value ?? "",
                                    };

                                    // ===== IMPUESTOS POR CONCEPTO =====
                                    var impuestosNode = conceptoNode.SelectSingleNode("cfdi:Impuestos", nsManager);
                                    if (impuestosNode != null)
                                    {
                                        var traslados = impuestosNode.SelectNodes("cfdi:Traslados/cfdi:Traslado", nsManager);
                                        if (traslados != null)
                                        {
                                            foreach (XmlNode t in traslados)
                                            {
                                                concepto.Traslados.Add(new ImpuestoTrasladado
                                                {
                                                    Base = decimal.TryParse(t.Attributes?["Base"]?.Value, out var b) ? b : 0,
                                                    Impuesto = t.Attributes?["Impuesto"]?.Value ?? "",
                                                    TipoFactor = t.Attributes?["TipoFactor"]?.Value ?? "",
                                                    TasaOCuota = decimal.TryParse(t.Attributes?["TasaOCuota"]?.Value, out var tasa) ? tasa : 0,
                                                    Importe = decimal.TryParse(t.Attributes?["Importe"]?.Value, out var impT) ? impT : 0
                                                });
                                            }

                                        }

                                        var retenciones = impuestosNode.SelectNodes("cfdi:Retenciones/cfdi:Retencion", nsManager);
                                        if (retenciones != null)
                                        {
                                            foreach (XmlNode r in retenciones)
                                            {
                                                concepto.Retenciones.Add(new ImpuestoRetenido
                                                {
                                                    Base = decimal.TryParse(r.Attributes?["Base"]?.Value, out var b) ? b : 0,
                                                    Impuesto = r.Attributes?["Impuesto"]?.Value ?? "",
                                                    TipoFactor = r.Attributes?["TipoFactor"]?.Value ?? "",
                                                    TasaOCuota = decimal.TryParse(r.Attributes?["TasaOCuota"]?.Value, out var tasa) ? tasa : 0,
                                                    Importe = decimal.TryParse(r.Attributes?["Importe"]?.Value, out var impR) ? impR : 0
                                                });
                                            }
                                        }

                                    }

                                    factura.Conceptos.Add(concepto);
                                }
                            }

                            // ===== TOTALES DE IMPUESTOS GLOBALES =====
                            var impuestosGlobalesNode = xmlDoc.SelectSingleNode("//cfdi:Impuestos", nsManager);
                            if (impuestosGlobalesNode != null)
                            {
                                factura.TotalImpuestosTrasladados = decimal.TryParse(impuestosGlobalesNode.Attributes?["TotalImpuestosTrasladados"]?.Value, out var tras) ? tras : 0;
                                factura.TotalImpuestosRetenidos = decimal.TryParse(impuestosGlobalesNode.Attributes?["TotalImpuestosRetenidos"]?.Value, out var ret) ? ret : 0;
                            }

                            // ===== IMPORTE NETO =====
                            //factura.ImporteNeto = factura.SaldoInsoluto; // Aquí puedes restar pagos si tienes lógica de pagos separada

                            // ===== Otras Comprobaciones ====== // 

                            // Obtener la compañía emisora registrada
                            FiscalCompany fiscalCompany = getListFiscalCompanyByName(factura.Emisor.Rfc);

                            // Obtener info de cliente por RFC receptor
                            CustomerInvoice custInvoice = GetListCustomerByRfc(factura.Receptor.Rfc, "C");

                            if (custInvoice == null)
                            {
                                message = "Datos faltantes, ERFC, Nombre, Calle, Municipio. Favor de darlos de alta en Cliente.";
                                success = false;
                                return complemento;
                            }
                            else
                            {

                                LayoutHeader lyheader = getHeadersByFolio(0);
                                nextFolio = generateNextFolioCP(fiscalCompany.nomenclatura.Trim());

                                if (string.IsNullOrEmpty(nextFolio))
                                {
                                    message = "No se genero el folio favor de verificar datos del emisor!";
                                    success = false;
                                    return complemento;
                                }


                            }



                            // ===== Agregar Factura =====//
                            facturas.Add(factura);

                        }
                        catch (XmlException xmlEx)
                        {
                            message = $"Error en el archivo {Path.GetFileName(archivo)}: {xmlEx.Message}";
                            success = false;
                            continue;
                        }
                        catch (Exception ex)
                        {
                            message = $"Error inesperado en {Path.GetFileName(archivo)}: {ex.Message}";
                            success = false;
                            continue;
                        }

                        //Total por pagar 
                        complemento.MontoTotalPagado += factura.ImporteSaldoAnterior;
                    }

                    //Validar si tiene facturas 

                    if (facturas.Count == 0)
                    {
                        success = false;
                        message = "Todas las facturas se encuentran pagadas o con saldo 0.";
                        return complemento;
                    }




                    complemento.Serie = "P";
                    complemento.Folio = int.Parse(nextFolio);
                    complemento.Fecha = DateTime.Now;
                    complemento.Complemento = "PAGOS";
                    complemento.LugarExpedicion = complemento.DatosFiscales.LugarExpedicion;
                    complemento.RFCEmisor = complemento.DatosFiscales.RfcEmisor;
                    complemento.RegimenFiscal = int.Parse(complemento.DatosFiscales.RegimenFiscal);
                    complemento.NombreEmisor = complemento.DatosFiscales.NombreEmisor;
                    complemento.RFCReceptor = complemento.DatosFiscales.RfcReceptor;
                    complemento.NombreReceptor = complemento.DatosFiscales.NombreReceptor;

                    complemento.DocumentosRelacionados = facturas;


                    // Obtener info de cliente por RFC receptor
                    CustomerInvoice customerInvoice = GetListCustomerByRfc(complemento.RFCReceptor, "C");
                    complemento.CustomerInvoice = customerInvoice;



                    success = true;
                    message = "Factura mapeada correctamente";
                    return complemento;
                }
                else
                {
                    success = false;
                    message = "El directorio de las facturas no existe.";
                    return complemento;
                }

            }
            catch (Exception ex)
            {
                success = false;
                message = $"Error al mapear la factura: {ex.Message}";
                return complemento;
            }
        }


        private static XmlNamespaceManager GetNamespaceManager(XmlDocument xmlDoc)
        {
            var nsManager = new XmlNamespaceManager(xmlDoc.NameTable);
            nsManager.AddNamespace("cfdi", "http://www.sat.gob.mx/cfd/4");
            nsManager.AddNamespace("tfd", "http://www.sat.gob.mx/TimbreFiscalDigital");
            return nsManager;
        }


        public static Factura GetAmounPaymentInvoice(long folio,Factura factura)
        {

            try
            {

                string qPayment = $"select top 1 * from paymentctrl where folio = {folio} order by ctrlid desc";

                PaymentControl paymentControl = DataAccess.FromQueryObject<PaymentControl>(qPayment, "Finances");

                if (paymentControl != null) 
                {
                    factura.Parcialidad = paymentControl.partialnumber;
                    factura.ImporteSaldoAnterior = paymentControl.finbalance;
                    factura.ImportePagado = paymentControl.finbalance;
                    factura.SaldoInsoluto = factura.ImporteSaldoAnterior - factura.ImportePagado;
                }

                return factura;
            }
            catch (Exception ex)
            {
                return factura;
            }
        }

        

        public static FiscalCompany getListFiscalCompanyByName(string emisorRFC)
        {
            FiscalCompany fiscalCompany = new FiscalCompany();

            try
            {
                string qFiscalCompany = $@"SELECT caddressID,nomenclatura,comname,rfc,calle,numeroint,numeroext,colonia,localidad,municipio,
                estado,cp,pais,csdemisor,csdsat,impuesto1,impuesto2,impuesto3,iva1,iva2,iva3,clase1,clase2,clase3,nocuenta1,nocuenta2,
                cuentades1,cuentades2,ctacliente,ctaingreso,modopago,noperiodos,moneda,tipocambio,noaprobacion,añoaprobacion,regimenfiscal,company,
                case 
                	when rtrim(acountnumber)='' then 'No identificada' 
                	when acountnumber is null then 'No identificada' 
                	else acountnumber 
                end  as acountnumber,
                wwho,wwhen 
                FROM fiscalcompany WHERE  UPPER(rfc)='{emisorRFC}'";

                fiscalCompany = DataAccess.FromQueryObject<FiscalCompany>(qFiscalCompany, "Finances");

                return fiscalCompany;
            }
            catch (Exception e)
            {
                return new FiscalCompany();
            }

        }

        public static CustomerInvoice GetListCustomerByRfc(string receptorRFC, string tipo = "C")
        {
            CustomerInvoice customerInvoices = new CustomerInvoice();

            try
            {
                string qCustomerInvoices = $@"SELECT TOP 1 * FROM customerinvoice where upper(rfc)='{receptorRFC}' and cttype='C' ORDER BY clientID DESC";

                customerInvoices = DataAccess.FromQueryObject<CustomerInvoice>(qCustomerInvoices, "Finances");

                return customerInvoices;
            }
            catch (Exception ex)
            {
                return new CustomerInvoice();
            }


        }

        public static LayoutHeader getHeadersByFolio(int folio = 0)
        {
            LayoutHeader layoutHeader = new LayoutHeader();

            try
            {
                string qLayoutHeader = $@"SELECT * FROM lyheader where folio = {folio}";

                layoutHeader = DataAccess.FromQueryObject<LayoutHeader>(qLayoutHeader, "Finances");

                if (layoutHeader != null)
                {
                    layoutHeader.LstDetails = getListDetailByHeaderID(layoutHeader.lyheaderid);
                    layoutHeader.LstAmount = getListAmountByHeaderId(layoutHeader.lyheaderid);
                    return layoutHeader;
                }
                else
                {
                    return new LayoutHeader();
                }


            }
            catch (Exception ex)
            {
                return new LayoutHeader();
            }
        }

        public static string generateNextFolioCP(string nomenclatura)
        {

            try
            {
                string tableName = nomenclatura.ToUpper() == "ADAC" ? "cpnumberadac" : (nomenclatura.ToUpper() == "SPA" ? "cpnumberspa" : "cpnumbersdm");

                string qNextFolio = $"SELECT CASE WHEN COALESCE(MAX(cpfolio),'')='' THEN 0 ELSE MAX(cpfolio) END AS folio FROM {tableName} WHERE UPPER(company)='{nomenclatura.ToUpper()}'";

                DataTable dtNextFolio = DataAccess.FromQueryDatatable(qNextFolio, "Finances");



                string folio = dtNextFolio.Rows.Count > 0 ? dtNextFolio.Rows[0]["folio"].ToString() : "";

                if (int.TryParse(folio, out int folioSiguiente))
                {
                    return (folioSiguiente + 1).ToString();
                }
                else
                {
                    return "";
                }
                
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        public static List<LayoutDetails> getListDetailByHeaderID(int layoutheaderID)
        {
            List<LayoutDetails> layoutDetails = new List<LayoutDetails>();

            try
            {

                string qLayoutDetails = $"SELECT lydtlsid,lyheaderid,Numlin,ClaveProdServ,ClaveUnidad,EAN,CodigoArt,CodArtPro,Cant,Descc,DescuentoArt,UM,PrecMX,PrecBruto,ImporMX,Pedimen,NumCPred, ImporBruto,ImporNeto,PPClaveProdServ,PPCodArtPro,PPCant,PPUM,PDesc,PPrecMX,PPImporMX,PPedimen,DescTipoImpT,CategImpT,BaseImpT,TipoFactorT,PorImpTT,ImporImpT,DescTipoImpR,CategImpR,BaseImpR,TipoFactorR,PorImpR,ImporImpR,NivOrdComp,LinOrdComp,Notaslin,IENumPalet,ILNumLote,ILFechaLote,DtIndDC,DtPorcentaje,DescTipoImp,PorImp,ImporImp,fraccion,wwho,wwhen,ObjetoImp,NoReleased,NotasImp FROM lydetails WHERE lyheaderid = {layoutheaderID}";

                layoutDetails = DataAccess.FromQueryListOf<LayoutDetails>(qLayoutDetails, "Finances");

                return layoutDetails;
            }
            catch (Exception ex)
            {
                return layoutDetails;
            }

        }

        public static List<LayoutAmounts> getListAmountByHeaderId(int layoutheaderID)
        {
            List<LayoutAmounts> layoutAmounts = new List<LayoutAmounts>();

            try
            {

                string qLayoutAmounts = $"SELECT * FROM  lyamount where lyheaderid = {layoutheaderID}";

                layoutAmounts = DataAccess.FromQueryListOf<LayoutAmounts>(qLayoutAmounts, "Finances");

                return layoutAmounts;
            }
            catch (Exception ex)
            {
                return layoutAmounts;
            }

        }

        public static void enviarComplementoDTO(ComplementoDTO complemento,UserLoginDTO user, out bool success, out string message)
        {

            //Variables para manejo de errores
            success = false;
            message = "";
            User u = user.user;

            try
            {

                //1. Obtener Fiscal Company
                FiscalCompany fiscalCompany = getListFiscalCompanyByName(complemento.RFCEmisor);

                if (fiscalCompany != null)
                {
                    //Validar que no exista el folio del complemento
                    string existeComplemento = ExistComplementNumber(complemento.Folio.ToString(), fiscalCompany.nomenclatura);

                    if (!string.IsNullOrEmpty(existeComplemento))
                    {
                        success = false;
                        message = $"El complemento de pago con folio {complemento.Folio} ya existe!";
                        return;
                    }

                    //2. Obtener los datos del FTP
                    FTPCompany ftpCompany = getFTPUser(fiscalCompany.nomenclatura);

                    if (ftpCompany == null)
                    {
                        success = false;
                        message = $"La configuracion para el FTP no existe.";
                        return;
                    }

                    //Nombre del archivo final TXT
                    string filename = $"PAY{complemento.Fecha:ddMMyyyyHHmmss}.txt";
                    //3. Obtener ruta base 
                    string rootPath = Directory.GetCurrentDirectory();
                    string directory = Path.Combine(rootPath, "Documentos", "CFDI", $"{complemento.Fecha:yyyyMM}");
                    string filePath = Path.Combine(directory, filename);

                    //Crear directorio si no existe 
                    if (!Directory.Exists(directory))
                        Directory.CreateDirectory(directory);

                    //4. CalcularMonto en MXN si complemento es en DLLS
                    if (complemento.Pago != null && complemento.Pago.Moneda == "USD")
                    {
                        complemento.MontoTotalPagadoMXN = Math.Round(complemento.Pago.TipoCambio * complemento.Pago.DocumentosRelacionados.Sum(f => f.ImporteSaldoAnterior), 2);
                    }
                    else
                    {
                        complemento.MontoTotalPagadoMXN = complemento.Pago.DocumentosRelacionados.Sum(f => f.ImporteSaldoAnterior);
                    }

                    //4.5 Obtener la informacion del Cliente



                    //5. Validar si RFC del receptor es extranjero en las facturas 

                    foreach (var factura in complemento.Pago.DocumentosRelacionados)
                    {
                        Regex regex = new Regex(@"^X[AE]XX[0-9A-Z]{3}[0-9]{6}$");
                        bool esExtranjero = regex.IsMatch(factura.Receptor.Rfc.Trim().ToUpper() ?? "");

                        if (esExtranjero)
                        {
                            // Validar donde se usa RDomFiscal = LugarExpedicion
                            //factura.Receptor.DomicilioFiscalReceptor = complemento.LugarExpedicion;
                            complemento.CustomerInvoice.cp = complemento.LugarExpedicion;
                        }


                    }

                    //Obtener nomenclatura de la empresa , se usara despues 
                    string nomenclatura = fiscalCompany.nomenclatura.Trim().ToUpper();

                    // 6. Validar si folio de CP existe 
                    string cpNumberTable = nomenclatura == "ADAC" ? "cpnumberadac" : (nomenclatura == "SPA" ? "cpnumberspa" : "cpnumbersdm");
                    string qCpNumber = $"SELECT * FROM {cpNumberTable} WHERE cpfolio = {complemento.Folio}";
                    CPNumber cpNumber = DataAccess.FromQueryObject<CPNumber>(qCpNumber, "Finances");

                    if(cpNumber == null)
                    {
                        // CORRECCION: Se agrega wwhen (datetime NOT NULL sin DEFAULT)
                        string qInsertCPNumber = $"INSERT INTO {cpNumberTable}(cpfolio,company,wwho,wwhen) VALUES ({complemento.Folio},'{nomenclatura}','SISTEMAS',GETDATE())";
                        DataAccess.FromQueryDatatable(qInsertCPNumber, "Finances");
                    }

                    // 7. Insertar el plyHeader (Encabezado del CP)
                    string tableNameHearder = nomenclatura == "SPA" ? "plyheaderspa" : (nomenclatura == "SDM" ? "plyheadersdm" : "plyheaderadac");

                    int nextID = AuxiliarHelper.GetNextID(tableNameHearder);

                    // CORRECCION: Se agregan CAMPO0, CAMPO1, CAMPO2 como '' (columnas NOT NULL sin DEFAULT)
                    string qInsertPlyHeader = $@"INSERT INTO {tableNameHearder} (CFD, Version, EfectoCFD, Serie, Folio, Fecha, Complemento, LugarExp, ERFC, RegFiscal, ENombre, ECalle, ENoext,EColon, EEdo, Epais, ECP, RRFC, RNombre, RCalle, RNoext, RColon, RLoc, RMunic, REdo, Rpais, RCP, NumLin,CmPgVersion, wwho, wwhen, RDomFiscal, RRegFiscal, CAMPO0, CAMPO1, CAMPO2, CmPgMontoTotalPagos)  
                      OUTPUT INSERTED.payheaderid VALUES (
                      '840', '4.0', 'P', 'P', '{complemento.Folio}', '{complemento.Fecha}', '{complemento.Complemento}', '{complemento.LugarExpedicion}', '{complemento.RFCEmisor}', '{complemento.RegimenFiscal}', '{complemento.NombreEmisor}', '{fiscalCompany.calle}', '{fiscalCompany.numeroext}', '{fiscalCompany.colonia}', '{fiscalCompany.estado}', '{fiscalCompany.pais}', '{fiscalCompany.cp}', '{complemento.RFCReceptor}', '{complemento.NombreReceptor}', '{complemento.CustomerInvoice.calle}', '{complemento.CustomerInvoice.numeroext}', '{complemento.CustomerInvoice.colonia}', '{complemento.CustomerInvoice.localidad}', '{complemento.CustomerInvoice.municipio}', '{complemento.CustomerInvoice.estado}', '{complemento.CustomerInvoice.pais}', '{complemento.CustomerInvoice.cp}', '1','2.0', 'SISTEMAS', GETDATE(),'{complemento.CustomerInvoice.cp}', '{complemento.RegimenFiscal}', '', '', '', {complemento.MontoTotalPagado})";


                    // CORRECCION: Descomentado para ejecutar INSERT y capturar payheaderid real
                    DataTable dtPlyHeader = DataAccess.FromQueryDatatable(qInsertPlyHeader, "Finances");
                    int plyHeaderID = dtPlyHeader.Rows.Count > 0 ? int.Parse(dtPlyHeader.Rows[0][0].ToString()) : 0;
                    // NOTA: qInsertPlyDetails se construye DESPUES de obtener plyHeaderID
                    // para que el string interpolado capture el valor real (no 0)

                    var pago = complemento.Pago;

                    string tablePlyDetails = nomenclatura == "ADAC" ? "plydetailsadac" : (nomenclatura == "SPA" ? "plydetailsspa" : "plydetailssdm");

                    // CORRECCION: CmPgMontoTotalPagos usaba 0.00 hardcodeado, ahora usa el valor real
                    string qInsertPlyDetails = $@"INSERT INTO {tablePlyDetails} (payheaderid,CmPgPago,CmPgFechaPago,CmPgFormaDePago,CmPgDivisOp,CmPgTC,CmPgMonto,CmPgNumOperacion,CmPgERfcCtaOrd,CmPgBancoOrdExt,CmPgCtaOrd,CmPgERfcCtaBen,CmPgCtaBen,wwho,wwhen,CTRFC,CTRegFiscal,CTDomFiscal,CmPgMontoTotalPagos) OUTPUT INSERTED.paydetailid VALUES ({plyHeaderID},{1},'{pago.FechaPago:yyyy-MM-dd HH:mm:ss}','{pago.FormaPago}','{pago.Moneda}','{pago.TipoCambio}',{pago.Monto},'{pago.NumeroOperacion}','{pago.EmisorRFCCtaOrdenante}','{pago.BancoOrdenanteExterior}','{pago.CuentaOrdenante}','{pago.EmisorRFCCtaBeneficiaria}','{pago.CuentaBeneficiaria}','SISTEMAS','{DateTime.Now:yyyy-MM-dd HH:mm:ss}','','','',{complemento.MontoTotalPagado})";

                    // CORRECCION: Descomentado para insertar registro en plydetails
                    DataTable dtInsertPlyDetails = DataAccess.FromQueryDatatable(qInsertPlyDetails, "Finances");

                    // 8. Validaciones en facturas 

                    // CORRECCION: Nombre real de tabla es plydetailrel+sufijo (sin 's' extra en el prefijo)
                    string tablePlyDetailsRel = nomenclatura == "ADAC" ? "plydetailreladac" : (nomenclatura == "SPA" ? "plydetailrelspa" : "plydetailrelsdm");

                    foreach (var factura in complemento.Pago.DocumentosRelacionados)
                    {

                        //Si factura en USD pero complemento en MXN
                        if (complemento.Pago.Moneda == "MXN" && factura.Moneda == "USD")
                        {
                            factura.equivalenciaDR = 0;

                            if (factura.forzarMXN)
                            {
                                factura.TipoCambio = "1";
                            }
                        }
                        else if(complemento.Pago.Moneda == "USD" && factura.Moneda == "USD")
                        {
                            factura.equivalenciaDR = 1;
                        }

                        // 9. Registrar Facturas relacionadas plydetailsrel
                        

                        string qInsertPlyDetailsRel = $@"INSERT INTO {tablePlyDetailsRel} (payheaderid,CmPgDctoRel,CmPgIdDoc,CmPgSerieP,CmPgFolioP,CmPgDivisOpDR,CmPgTCDR,CmPgMetPagoDR,CmPgNumParcialidad,CmPgImpSaldoAnt,CmPgImpPagado,CmPgImpSaldoInsoluto,wwho,wwhen,cmPgPago,CmPgEquivalenciaDR,CmPgObjetoImpDR) OUTPUT INSERTED.payrelid VALUES ({plyHeaderID},{factura.lineaRel},'{factura.Uuid}','{factura.Serie}','{factura.Folio}','{factura.Moneda}','{factura.TipoCambio}','{factura.MetodoPago}','{factura.Parcialidad}',{factura.ImporteSaldoAnterior},{factura.ImportePagado},{factura.SaldoInsoluto},'SISTEMAS','{DateTime.Now:yyyy-MM-dd HH:mm:ss}','{1}',{factura.equivalenciaDR},'{factura.Conceptos[0].ObjetoImp}')";

                        // CORRECCION: Descomentado para insertar facturas relacionadas
                        DataTable dtFactura = DataAccess.FromQueryDatatable(qInsertPlyDetailsRel, "Finances");


                        // 9.1 Registrar en paymentctrl

                        // CORRECCION: factura.Folio es string?, se parsea a long para columna bigint
                        long folioNum = long.TryParse(factura.Folio, out var fn) ? fn : 0;
                        // CORRECCION: factura.Fecha es string?, se parsea a DateTime para formato SQL
                        DateTime fechaPago = DateTime.TryParse(factura.Fecha, out var fp) ? fp : DateTime.Now;

                        string qInsertPaymentCtrl = $@"INSERT INTO paymentctrl (folio,partialnumber,datepayment,inibalance,payment,finbalance,companyname,customer,wwho,wwhen) VALUES ({folioNum},{factura.Parcialidad + 1},'{fechaPago:yyyy-MM-dd HH:mm:ss}',{factura.ImporteSaldoAnterior},{factura.ImportePagado},{factura.SaldoInsoluto},'{fiscalCompany.comname}','{complemento.CustomerInvoice.client}','SISTEMAS','{DateTime.Now:yyyy-MM-dd HH:mm:ss}')";

                        // CORRECCION: Descomentado para registrar pago en paymentctrl
                        DataAccess.FromQueryDatatable(qInsertPaymentCtrl, "Finances");

                    }


                    // 10. Crear y grabar archivo TXT 

                    string txtFilePath = "";
                    bool isFileWritten = AuxiliarHelper.WriteFileTxtPagos(complemento, fiscalCompany, filePath);

                    if (isFileWritten)
                    {
                        //Enviar el correo
                        string plantillaCorreo = MailHelper.GeneratePaymentComplementEmailBody(u, complemento.Serie + complemento.Folio, complemento.MontoTotalPagado.ToString(), complemento.Pago.Moneda, filename);

                        byte[] fileBytes = File.ReadAllBytes(filePath);

                        string base64ContentString = Convert.ToBase64String(fileBytes);

                        var emailRequest = new EmailRequestModel
                        {
                            FromMail = "einvoice@strattec.com",
                            FromName = "Electronic Invoice",
                            To = u.userEmail,
                            Cc = "christian.ramos@strattec.com",
                            Subject = $"Complemento de Pago {complemento.Serie + " " + complemento.Folio}",
                            Body = plantillaCorreo,
                            IsHtml = true,
                            Attachments = new List<EmailAttachment>
                            {
                                new EmailAttachment
                                {
                                    FileName = filename,
                                    ContentType = "text/plain",
                                    ContentBase64 = base64ContentString
                                }
                            }
                        };

                        EmailResponse emailResponse = MailHelper.SendEmailV2(emailRequest);

                        // *** SFTP Upload ***
                        // Pendiente activar cuando se confirme la configuracion del servidor SFTP (SERES/e-Mexico).
                        // El archivo TXT generado se sube al servidor configurado en la tabla ftpcompany de la BD.
                        // Al activar: comentar o eliminar el envio por correo de arriba si el flujo cambia a solo SFTP.
                        //
                        // string sftpResult = AuxiliarHelper.UploadSFTPFile(
                        //     ftpCompany.ftp,
                        //     ftpCompany.port,
                        //     ftpCompany.ftpuser,
                        //     ftpCompany.ftppassword,
                        //     filePath);
                        //
                        // if (!string.IsNullOrEmpty(sftpResult))
                        // {
                        //     success = false;
                        //     message = $"El archivo TXT fue generado pero ocurrio un error al subirlo por SFTP: {sftpResult}";
                        //     return;
                        // }
                        //
                        // success = true;
                        // message = "Complemento de pago enviado exitosamente por SFTP.";

                        success = true;
                        message = "Complemento de pago generado y enviado por correo exitosamente.";
                    }




                }

            }
            catch (Exception ex) 
            {
                success = false;
                message = $"Ocurrio un error al generar el complemento de pago : {ex.Message}";
                return;
            }

        }

        public static string ExistComplementNumber(string folio, string nomenclatura)
        {

            string tableName = string.Empty;
            nomenclatura = nomenclatura.Trim().ToUpper();
            string cpnum = string.Empty;

            try
            {

                tableName = nomenclatura == "ADAC" ? "cpnumberadac" : (nomenclatura == "SPA" ? "cpnumberspa" : "cpnumbersdm");

                string qCPNum = $"SELECT cpfolio FROM {tableName} WHERE cpfolio = {folio}";

                DataTable dtCPNum = DataAccess.FromQueryDatatable(qCPNum, "Finances");

                return dtCPNum.Rows.Count > 0 ? dtCPNum.Rows[0]["cpfolio"].ToString() : "";
            }
            catch (Exception ex)
            {

            }

            return cpnum;
        }

        private static FTPCompany getFTPUser(string compañia)
        {

            try
            {
                string qFTPCompany = $"SELECT * FROM ftpcompany where company = '{compañia.Trim()}' and activerow = 'E'";
                FTPCompany ftpCompany = DataAccess.FromQueryObject<FTPCompany>(qFTPCompany, "Finances");

                if (ftpCompany == null) {

                    ftpCompany = new FTPCompany();
                }

                return ftpCompany;
            }
            catch (Exception ex) 
            {
                return new FTPCompany();
            }

        }


        public static CustomerInfo getCustomerInfo(string rfc)
        {
            try
            {
                string qCustomerInfo = $"SELECT * FROM custinfo WHERE rfc = '{rfc}'";
                CustomerInfo customerInfo = DataAccess.FromQueryObject<CustomerInfo>(qCustomerInfo, "Finances");

                if (customerInfo == null) {
                    return new CustomerInfo();
                }

                return customerInfo;
            }
            catch (Exception ex) 
            {
                return new CustomerInfo();
            }
        }

        #region GENERAR ARCHIVO

        public static List<SelectValueDTO> getInvoiceTypes(out bool success, out string message)
        {
            try
            {
                string sql = @"SELECT tipo as value, descripcion as description FROM invoicetype ORDER BY descripcion";
                var data = DataAccess.FromQueryListOf<SelectValueDTO>(sql, "Finances");
                success = true;
                message = "Tipos de factura obtenidos correctamente.";
                return data;
            }
            catch (Exception ex)
            {
                success = false;
                message = $"Error al obtener tipos de factura: {ex.Message}";
                return new List<SelectValueDTO>();
            }
        }

        public static List<SelectValueDTO> getPaymentMethods(out bool success, out string message)
        {
            try
            {
                string sql = @"SELECT metpago as value, metpago as description FROM paymentmethod ORDER BY metpago";
                var data = DataAccess.FromQueryListOf<SelectValueDTO>(sql, "Finances");
                success = true;
                message = "Metodos de pago obtenidos correctamente.";
                return data;
            }
            catch (Exception ex)
            {
                success = false;
                message = $"Error al obtener metodos de pago: {ex.Message}";
                return new List<SelectValueDTO>();
            }
        }

        public static List<SelectValueDTO> getFormaPago(out bool success, out string message)
        {
            try
            {
                string sql = @"SELECT formapago as value, descripcion as description FROM formapago ORDER BY descripcion";
                var data = DataAccess.FromQueryListOf<SelectValueDTO>(sql, "Finances");
                success = true;
                message = "Formas de pago obtenidas correctamente.";
                return data;
            }
            catch (Exception ex)
            {
                success = false;
                message = $"Error al obtener formas de pago: {ex.Message}";
                return new List<SelectValueDTO>();
            }
        }

        public static List<SelectValueDTO> getServProducts(out bool success, out string message)
        {
            try
            {
                string sql = @"SELECT serprodkey as value, description FROM servicesproduct ORDER BY description";
                var data = DataAccess.FromQueryListOf<SelectValueDTO>(sql, "Finances");
                success = true;
                message = "Productos/Servicios obtenidos correctamente.";
                return data;
            }
            catch (Exception ex)
            {
                success = false;
                message = $"Error al obtener productos/servicios: {ex.Message}";
                return new List<SelectValueDTO>();
            }
        }

        public static List<SelectValueDTO> getUsoCfdi(out bool success, out string message)
        {
            try
            {
                string sql = @"SELECT usocfdi as value, description FROM taxreceipts ORDER BY description";
                var data = DataAccess.FromQueryListOf<SelectValueDTO>(sql, "Finances");
                success = true;
                message = "Uso CFDI obtenido correctamente.";
                return data;
            }
            catch (Exception ex)
            {
                success = false;
                message = $"Error al obtener uso CFDI: {ex.Message}";
                return new List<SelectValueDTO>();
            }
        }

        public static List<SelectValueDTO> getUM(out bool success, out string message)
        {
            try
            {
                string sql = @"SELECT unitkey as value, name as description FROM unitofmeasure ORDER BY name";
                var data = DataAccess.FromQueryListOf<SelectValueDTO>(sql, "Finances");
                success = true;
                message = "Unidades de medida obtenidas correctamente.";
                return data;
            }
            catch (Exception ex)
            {
                success = false;
                message = $"Error al obtener unidades de medida: {ex.Message}";
                return new List<SelectValueDTO>();
            }
        }

        public static FiscalCompany getFiscalCompany(string company, out bool success, out string message)
        {
            try
            {
                string sql = $"SELECT caddressID,nomenclatura,comname,rfc,calle,numeroint,numeroext,colonia,localidad,municipio,estado,cp,pais,csdemisor,csdsat,impuesto1,impuesto2,impuesto3,iva1,iva2,iva3,clase1,clase2,clase3,nocuenta1,nocuenta2,cuentades1,cuentades2,ctaCliente,ctaIngreso,modoPago,noperiodos,moneda,tipocambio,noaprobacion,añoaprobacion,regimenfiscal,company,case when rtrim(acountnumber)='' then 'No identificada' when acountnumber is null then 'No identificada' else acountnumber end as acountnumber FROM fiscalcompany WHERE company = '{company}'";
                var data = DataAccess.FromQueryObject<FiscalCompany>(sql, "Finances");
                success = data != null;
                message = data != null ? "Compania fiscal obtenida correctamente." : "No se encontro la compania fiscal.";
                return data ?? new FiscalCompany();
            }
            catch (Exception ex)
            {
                success = false;
                message = $"Error al obtener compania fiscal: {ex.Message}";
                return new FiscalCompany();
            }
        }

        public static TaxConfigDTO getTax(string taxName, out bool success, out string message)
        {
            try
            {
                string sql = $"SELECT taxx, maxvalue, factor FROM tax WHERE taxx = '{taxName}'";
                var data = DataAccess.FromQueryObject<TaxConfigDTO>(sql, "Finances");
                success = data != null;
                message = data != null ? "Impuesto obtenido correctamente." : "No se encontro el impuesto.";
                return data ?? new TaxConfigDTO();
            }
            catch (Exception ex)
            {
                success = false;
                message = $"Error al obtener impuesto: {ex.Message}";
                return new TaxConfigDTO();
            }
        }

        public static List<CustomerInvoice> getClients(out bool success, out string message)
        {
            try
            {
                string sql = @"SELECT clientID,cttype,rfc,gln,codigo,client,calle,numeroint,numeroext,colonia,localidad,municipio,estado,cp,pais,glncomprador,contacto,noproveedor,tipocliente,tipoimporte,iva1,iva2,company,destine,adenda,wwho,wwhen,usr,refid,regfiscal FROM customerinvoice WHERE cttype = 'C' ORDER BY client ASC";
                var data = DataAccess.FromQueryListOf<CustomerInvoice>(sql, "Finances");
                success = data.Count > 0;
                message = data.Count > 0 ? "Clientes obtenidos correctamente." : "No se encontraron clientes.";
                return data;
            }
            catch (Exception ex)
            {
                success = false;
                message = $"Error al obtener clientes: {ex.Message}";
                return new List<CustomerInvoice>();
            }
        }

        public static List<PackingList> getPackingListToInvoice(out bool success, out string message)
        {
            try
            {
                string sql = @"SELECT DISTINCT referencesid, customer, destine, CONVERT(CHAR(10), fecha, 126) AS fecha FROM packinglist WHERE referencesid IN (SELECT referencesid FROM statuspacking WHERE statusinitial = 'F' AND statusfinal = '') ORDER BY referencesid";
                var data = DataAccess.FromQueryListOf<PackingList>(sql, "Finances");
                success = data.Count > 0;
                message = data.Count > 0 ? "Packing lists obtenidas correctamente." : "No hay packing lists pendientes.";
                return data;
            }
            catch (Exception ex)
            {
                success = false;
                message = $"Error al obtener packing lists: {ex.Message}";
                return new List<PackingList>();
            }
        }

        public static List<PackingList> getPackingListDetails(long referencesid, out bool success, out string message)
        {
            try
            {
                string sql = $"SELECT packingid,referencesid,customer,shipmentdate,bultos,customerpn,partnumber,description,qty,containertype,cqty,weight,pedimento,costo,um,company,destine,usr,wwho,wwhen,fecha,fraccion FROM packinglist WHERE referencesid = {referencesid}";
                var data = DataAccess.FromQueryListOf<PackingList>(sql, "Finances");
                success = data.Count > 0;
                message = data.Count > 0 ? "Detalle de packing list obtenido correctamente." : "No se encontro detalle.";
                return data;
            }
            catch (Exception ex)
            {
                success = false;
                message = $"Error al obtener detalle de packing list: {ex.Message}";
                return new List<PackingList>();
            }
        }

        public static List<PackingListEnrichedDTO> getPackingListDetailsEnriched(long referencesid, out bool success, out string message)
        {
            success = false;
            message = string.Empty;

            try
            {
                string sql = $"SELECT packingid,referencesid,customer,shipmentdate,bultos,customerpn,partnumber,description,qty,containertype,cqty,weight,pedimento,costo,um,company,destine,fraccion FROM packinglist WHERE referencesid = {referencesid}";
                var items = DataAccess.FromQueryListOf<PackingList>(sql, "Finances");

                if (items.Count == 0)
                {
                    message = "No se encontro detalle.";
                    return new List<PackingListEnrichedDTO>();
                }

                var partNumbers = items.Select(p => (p.partnumber ?? "").Trim())
                                       .Where(p => !string.IsNullOrEmpty(p))
                                       .Distinct()
                                       .ToList();

                var poDict = new Dictionary<string, (decimal price, string po)>();

                if (partNumbers.Count > 0)
                {
                    string inClause = string.Join("','", partNumbers);

                    try
                    {
                        string sqlAS400 = $"SELECT partno, RELPRC, SUBSTR(TRIM(COMNT),1,8) AS PRCPO FROM futdtalib.SCPPRICE WHERE partno IN ('{inClause}') AND edate >= CURRENT DATE";
                        var poData = DataAccess.FromQueryListOfAS400<POCostWithPartNoDTO>(sqlAS400, "AS400");
                        if (poData != null)
                        {
                            foreach (var po in poData)
                            {
                                if (po != null && po.RELPRC > 0)
                                {
                                    var key = (po.partno ?? "").Trim();
                                    if (!poDict.ContainsKey(key))
                                        poDict[key] = (po.RELPRC, po.PRCPO ?? "");
                                }
                            }
                        }
                    }
                    catch { }

                    var missing = partNumbers.Where(p => !poDict.ContainsKey(p)).ToList();
                    if (missing.Count > 0)
                    {
                        try
                        {
                            string missingClause = string.Join("','", missing);
                            string sqlFallback = $"SELECT pritnb, PREXPP AS RELPRC, qhrpo# AS PRCPO FROM hlyfil.mprcfl INNER JOIN hlyfil.MREQHD ON pritnb = qhitnb WHERE pritnb IN ('{missingClause}')";
                            var fallback = DataAccess.FromQueryListOfAS400<POCostWithPartNoDTO>(sqlFallback, "AS400");
                            if (fallback != null)
                            {
                                foreach (var po in fallback)
                                {
                                    if (po != null && po.RELPRC > 0)
                                    {
                                        var key = (po.pritnb ?? "").Trim();
                                        if (!poDict.ContainsKey(key))
                                            poDict[key] = (po.RELPRC, po.PRCPO ?? "");
                                    }
                                }
                            }
                        }
                        catch { }
                    }
                }

                var result = items.Select(item =>
                {
                    var key = (item.partnumber ?? "").Trim();
                    var dto = new PackingListEnrichedDTO
                    {
                        packingid = item.packingid,
                        referencesid = item.referencesid,
                        customer = item.customer,
                        shipmentdate = item.shipmentdate,
                        bultos = item.bultos,
                        customerpn = item.customerpn,
                        partnumber = item.partnumber,
                        description = item.description,
                        qty = item.qty,
                        containertype = item.containertype,
                        cqty = item.cqty,
                        weight = item.weight,
                        pedimento = item.pedimento,
                        costo = item.costo,
                        um = item.um,
                        company = item.company,
                        destine = item.destine,
                        fraccion = item.fraccion
                    };

                    if (poDict.TryGetValue(key, out var po))
                    {
                        dto.costo = po.price;
                        dto.poPrice = po.price;
                        dto.poNumber = po.po;
                    }

                    return dto;
                }).ToList();

                success = true;
                message = $"{result.Count} lineas cargadas.";
                return result;
            }
            catch (Exception ex)
            {
                success = false;
                message = $"Error al obtener detalle enriquecido: {ex.Message}";
                return new List<PackingListEnrichedDTO>();
            }
        }

        public static List<SelectValueDTO> getRelationTypes(out bool success, out string message)
        {
            try
            {
                string sql = @"SELECT reltype as value, description FROM relationtype ORDER BY reltype";
                var data = DataAccess.FromQueryListOf<SelectValueDTO>(sql, "Finances");
                success = data.Count > 0;
                message = data.Count > 0 ? "Tipos de relacion obtenidos correctamente." : "No se encontraron tipos de relacion.";
                return data;
            }
            catch (Exception ex)
            {
                success = false;
                message = $"Error al obtener tipos de relacion: {ex.Message}";
                return new List<SelectValueDTO>();
            }
        }

        public static List<FiscalCompany> getFiscalCompanies(out bool success, out string message)
        {
            try
            {
                string sql = @"SELECT caddressID,nomenclatura,comname,rfc,calle,numeroint,numeroext,colonia,localidad,municipio,estado,cp,pais,csdemisor,csdsat,impuesto1,impuesto2,impuesto3,iva1,iva2,iva3,clase1,clase2,clase3,nocuenta1,nocuenta2,cuentades1,cuentades2,ctaCliente,ctaIngreso,modoPago,noperiodos,moneda,tipocambio,noaprobacion,añoaprobacion,regimenfiscal,company,case when rtrim(acountnumber)='' then 'No identificada' when acountnumber is null then 'No identificada' else acountnumber end as acountnumber FROM fiscalcompany ORDER BY nomenclatura";
                var data = DataAccess.FromQueryListOf<FiscalCompany>(sql, "Finances");
                success = data.Count > 0;
                message = data.Count > 0 ? "Companias fiscales obtenidas correctamente." : "No se encontraron companias fiscales.";
                return data;
            }
            catch (Exception ex)
            {
                success = false;
                message = $"Error al obtener companias fiscales: {ex.Message}";
                return new List<FiscalCompany>();
            }
        }

        public static CustomerInvoice getCustomerInvoiceByType(string customer, string cttype, string company, out bool success, out string message)
        {
            try
            {
                string sql = $"SELECT clientID,cttype,rfc,gln,codigo,client,calle,numeroint,numeroext,colonia,localidad,municipio,estado,cp,pais,glncomprador,contacto,noproveedor,tipocliente,tipoimporte,iva1,iva2,company,destine,adenda,wwho,wwhen,usr,refid,regfiscal FROM customerinvoice WHERE UPPER(client) LIKE '%{customer.ToUpper()}%' AND UPPER(cttype) = '{cttype.ToUpper().Trim()}' AND UPPER(company) = '{company.Trim().ToUpper()}'";
                var data = DataAccess.FromQueryObject<CustomerInvoice>(sql, "Finances");
                success = data != null;
                message = data != null ? "Cliente obtenido correctamente." : "No se encontro el cliente.";
                return data ?? new CustomerInvoice();
            }
            catch (Exception ex)
            {
                success = false;
                message = $"Error al obtener cliente por tipo: {ex.Message}";
                return new CustomerInvoice();
            }
        }

        public static CustomerInvoice getCustomerInvoiceByDestine(string customer, string destine, string cttype, out bool success, out string message)
        {
            try
            {
                string sql = $"SELECT clientID,cttype,rfc,gln,codigo,client,calle,numeroint,numeroext,colonia,localidad,municipio,estado,cp,pais,glncomprador,contacto,noproveedor,tipocliente,tipoimporte,iva1,iva2,company,destine,adenda,wwho,wwhen,usr,refid,regfiscal FROM customerinvoice WHERE UPPER(client) LIKE '%{customer.ToUpper()}%' AND UPPER(cttype) = '{cttype.ToUpper().Trim()}' ";
                //AND UPPER(destine) = '{destine.Trim().ToUpper()}'
                var data = DataAccess.FromQueryObject<CustomerInvoice>(sql, "Finances");
                success = data != null;
                message = data != null ? "Tienda obtenida correctamente." : "No se encontro la tienda.";
                return data ?? new CustomerInvoice();
            }
            catch (Exception ex)
            {
                success = false;
                message = $"Error al obtener tienda por destino: {ex.Message}";
                return new CustomerInvoice();
            }
        }

        public static POCostDTO getCostPOByPartNumber(string partnumber, out bool success, out string message)
        {
            try
            {
                // AS400 - query principal
                string sql = $"SELECT RELPRC, SUBSTR(TRIM(COMNT),1,8) AS PRCPO FROM futdtalib.SCPPRICE WHERE partno = '{partnumber.Trim()}' AND edate >= CURRENT DATE FETCH FIRST 1 ROW ONLY";
                var data = DataAccess.FromQueryObjectAS400<POCostDTO>(sql, "AS400");

                if (data == null || data.RELPRC == 0)
                {
                    // Fallback AS400 query
                    string sqlFallback = $"SELECT PREXPP AS RELPRC, qhrpo# AS PRCPO FROM hlyfil.mprcfl INNER JOIN hlyfil.MREQHD ON pritnb = qhitnb WHERE pritnb = '{partnumber.Trim()}' FETCH FIRST 1 ROW ONLY";
                    data = DataAccess.FromQueryObjectAS400<POCostDTO>(sqlFallback, "AS400");
                }

                success = data != null && data.RELPRC > 0;
                message = success ? "PO obtenida correctamente." : "No se encontro PO para el partnumber.";
                return data ?? new POCostDTO();
            }
            catch (Exception ex)
            {
                success = false;
                message = $"Error al obtener PO por partnumber: {ex.Message}";
                return new POCostDTO();
            }
        }

        public static void generateInvoice(InvoiceDTO invoice, out bool success, out string message)
        {
            success = false;
            message = string.Empty;

            try
            {
                if (invoice == null || invoice.Header == null)
                {
                    message = "No hay informacion que enviar.";
                    return;
                }

                var header = invoice.Header;
                var items = invoice.Items ?? new List<InvoiceDetailDTO>();
                var amount = invoice.Amount ?? new InvoiceAmountDTO();
                var user = invoice.User;

                if (string.IsNullOrEmpty(header.ERFC))
                {
                    message = "RFC emisor requerido.";
                    return;
                }
                if (string.IsNullOrEmpty(header.RRFC))
                {
                    message = "RFC receptor requerido.";
                    return;
                }
                if (string.IsNullOrEmpty(header.MetPago))
                {
                    message = "Metodo de pago requerido.";
                    return;
                }
                if (string.IsNullOrEmpty(header.DivisOp) || header.DivisOp == "Select Money")
                {
                    message = "Divisa requerida.";
                    return;
                }
                if (string.IsNullOrEmpty(header.RUsoCfdi))
                {
                    message = "Uso CFDI requerido.";
                    return;
                }
                if (string.IsNullOrEmpty(header.RegFiscal))
                {
                    message = "Regimen fiscal requerido.";
                    return;
                }
                if (header.TC <= 0)
                {
                    message = "El tipo de cambio debe ser mayor que cero.";
                    return;
                }
                if (items.Count == 0)
                {
                    message = "No hay lineas de detalle.";
                    return;
                }

                var company = header.ERFC;
                var fiscalCompany = getFiscalCompany(header.Company ?? company, out bool fcSuccess, out string fcMessage);

                string username = user?.user?.userName ?? "SYSTEM";

                // TODO: Descomentar cuando se active la escritura en prod
                /*
                // 1. Generar folio
                string qFolio = $"INSERT INTO invoicenumber (company, wwho, wwhen) OUTPUT INSERTED.Folio VALUES ('{fiscalCompany.nomenclatura ?? "SDM"}', '{username}', GETDATE())";
                long folio = DataAccess.FromQueryObject<long>(qFolio, "Finances");

                // 2. Insertar lyheader
                header.Folio = folio;
                header.wwho = username;
                header.wwhen = DateTime.Now;

                string qHeader = $@"INSERT INTO lyheader (
                    referencesid,Version,TipoCliente,DtTipo,EfectoCFD,Serie,Folio,Fecha,FormaPago,CondPago,
                    DivisOp,TC,NoRecep,FecNoRecep,OrdComp,FecOrdComp,NoDocInt,NoRem,Pago,MetPago,
                    LugarExp,NoCta,Notas,NotasImp,NotasEmp,ImpLetra,Campo0,Campo1,Campo2,
                    ERFC,ENombre,RegFiscal,ECalle,ENoext,EColon,EMunic,ELoc,ERef,EEdo,Epais,ECP,Eemail,
                    RRFC,RNombre,RDomFiscal,RRegFiscal,RResFiscal,RNumRegTrib,RUsoCfdi,
                    RCalle,RNoext,RColon,RLoc,RRef,RMunic,REdo,Rpais,RCP,RGLN,
                    PrNoProv,PrGLN,RmNombre,RmGLN,RmCalle,RmMunic,RmEdo,Rmpais,RmCP,
                    NumPeriodos,TpNoSP,NoSP,Cont,NombreCon,EmailCont,Invflagtype,NAIVA,Exento,Exportacion,wwho,wwhen
                ) VALUES (...);
                DataAccess.FromQueryDatatable(qHeader, "Finances");

                // Get the inserted lyheaderid
                string qGetHeaderId = $"SELECT TOP 1 lyheaderid FROM lyheader WHERE Folio = {folio} AND ERFC = '{header.ERFC}' ORDER BY lyheaderid DESC";
                var dtHeaderId = DataAccess.FromQueryDatatable(qGetHeaderId, "Finances");
                int lyheaderid = dtHeaderId.Rows.Count > 0 ? Convert.ToInt32(dtHeaderId.Rows[0]["lyheaderid"]) : 0;

                // 3. Insertar lydetails
                int numlin = 1;
                foreach (var item in items)
                {
                    string qDetail = $@"INSERT INTO lydetails (...) VALUES (...)";
                    DataAccess.FromQueryDatatable(qDetail, "Finances");
                    numlin++;
                }

                // 4. Insertar lyamount
                string qAmount = $@"INSERT INTO lyamount (...) VALUES (...)";
                DataAccess.FromQueryDatatable(qAmount, "Finances");

                // 5. Actualizar statuspacking (F -> T)
                if (header.referencesid.HasValue)
                {
                    string qStatus = $@"UPDATE statuspacking SET statusfinal = 'T', wwho = '{username}', wwhen = GETDATE() WHERE referencesid = {header.referencesid.Value} AND statusfinal = 'F'";
                    DataAccess.FromQueryDatatable(qStatus, "Finances");

                    string qStatusNew = $@"INSERT INTO statuspacking (referencesid, statusinitial, statusfinal, wwho, wwhen) VALUES ({header.referencesid.Value}, 'T', 'T', '{username}', GETDATE())";
                    DataAccess.FromQueryDatatable(qStatusNew, "Finances");
                }

                // 6. Generar archivo TXT
                string directory = ...
                File.WriteAllLines(filePath, lines);

                // 7. SFTP Upload
                var ftp = getFTPUser(...);
                ...
                */

                success = true;
                message = "Validacion OK. Escritura deshabilitada en prod. Datos listos para enviar.";
            }
            catch (Exception ex)
            {
                success = false;
                message = $"Error al generar factura: {ex.Message}";
            }
        }

        #endregion


    }
}
