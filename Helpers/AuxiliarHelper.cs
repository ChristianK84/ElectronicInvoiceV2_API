using ElectronicInvoiceV2_API.Models;
using Microsoft.AspNetCore.Hosting.Server;
using Renci.SshNet;
using System;
using System.Data;
using System.IO.Compression;
using System.Text;
using System.Xml;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ElectronicInvoiceV2_API.Helpers
{
    public class AuxiliarHelper
    {

        public static string unzipFile(string pathFile, out bool success, out string message)
        {


            try
            {
                //Si no existe
                if (!File.Exists(pathFile))
                {
                    success = false;
                    message = "El archivo ZIP no existe";
                    return "";
                }


                string extractPath = Path.Combine(Path.GetDirectoryName(pathFile), Path.GetFileNameWithoutExtension(pathFile));

                if (Directory.Exists(extractPath))
                    Directory.Delete(extractPath, true);

                Directory.CreateDirectory(extractPath);

                ZipFile.ExtractToDirectory(pathFile, extractPath);

                //Extracción completada
                success = true;
                message = "Extracción completada con exito";

                return extractPath;
            }
            catch (InvalidDataException ex)
            {
                //
                success = false;
                message = "El archivo no es un ZIP válido o está corrupto";
                return "";
            }
            catch (UnauthorizedAccessException ex)
            {
                //
                success = false;
                message = "No tienes permisos para extraer en esta ubicación";
                return "";
            }
            catch (IOException ex) when (ex.Message.Contains("ya existe"))
            {
                //
                success = false;
                message = "La carpeta de destino ya existe";
                return "";
            }
            catch (Exception ex)
            {
                //"
                success = false;
                message = "Error inesperado : " + ex.Message;
                return "";
            }


        }

        public static bool ValidarComprobante(ComprobanteInfo comprobante, out string message)
        {
            //List<ComprobanteInfo> comprobantesExistentes
            message = string.Empty;

            // 1. Validar factura no duplicada
            //if (comprobantesExistentes.Any(c => c.Folio == comprobante.Folio))
            //{
            //    message = $"La factura {comprobante.Folio} ya existe en la lista";
            //    return false;
            //}

            // 2. Validar importe neto
            if (comprobante.ImporteNeto <= 0)
            {
                message = $"La factura {comprobante.Folio} está pagada en su totalidad";
                return false;
            }

            // 3. Validar datos mínimos
            if (string.IsNullOrEmpty(comprobante.Folio) || comprobante.TotalFactura <= 0)
            {
                message = $"La factura {comprobante.Folio} no tiene los datos requeridos";
                return false;
            }

            return true;
        }

        public static bool ValidarCoincidenciaCliente(DatosFiscales datosFiscales, string rfcClienteSeleccionado, out string message)
        {
            message = string.Empty;

            if (string.IsNullOrEmpty(rfcClienteSeleccionado) ||
                datosFiscales.RfcEmisor.Equals(rfcClienteSeleccionado, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            message = "Los datos fiscales no coinciden con el cliente seleccionado";
            return false;
        }

        public static void CalcularTotales(ResultadoProcesamiento resultado)
        {
            resultado.TotalImporteNeto = resultado.Comprobantes.Sum(c => c.ImporteNeto);
            resultado.TotalFacturas = resultado.Comprobantes.Sum(c => c.TotalFactura);

            // Aplicar truncamiento a 4 decimales
            resultado.TotalImporteNeto = TruncateDecimal(resultado.TotalImporteNeto);
            resultado.TotalFacturas = TruncateDecimal(resultado.TotalFacturas);
        }

        public static decimal TruncateDecimal(decimal value, int decimalPlaces = 4)
        {
            decimal factor = (decimal)Math.Pow(10, decimalPlaces);
            return Math.Truncate(value * factor) / factor;
        }

        public static void RegistrarUuidEnBaseDatos(string folio, string uuid)
        {

            try
            {
                //Localizar CFDI
                string qCFDI = $"SELECT cfdiid,invoicenumber,uuid,wwho,wwhen FROM cfdi WHERE invoicenumber = {folio}";
                CFDI cfdi = DataAccess.FromQueryObject<CFDI>(qCFDI, "Finances");

                if (cfdi == null)
                {
                    //Insertar CFDI 
                    string qInsertCFDI = $"INSERT INTO cfdi (invoicenumber,uuid,wwho,wwhen) VALUES ({long.Parse(folio)},'{uuid}','Test',GETDATE())";
                    DataAccess.FromQueryDatatable(qInsertCFDI, "Finances");
                }

            }
            catch (Exception ex)
            {

            }

        }

        /// <summary>
        /// Sube un archivo local a un servidor SFTP.
        /// Retorna string vacio si fue exitoso, o el mensaje de error en caso contrario.
        /// Compatible con el flujo del sistema original (SSC/MPrince -> SERES/e-Mexico).
        /// </summary>
        public static string UploadSFTPFile(string host, int port, string username, string password, string localFilePath)
        {
            try
            {
                using (var client = new SftpClient(host, port, username, password))
                {
                    client.Connect();
                    using (var fileStream = new FileStream(localFilePath, FileMode.Open, FileAccess.Read))
                    {
                        client.BufferSize = 4 * 1024;
                        client.UploadFile(fileStream, Path.GetFileName(localFilePath));
                    }
                    client.Disconnect();
                    return string.Empty; // vacio = exito
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public static int GetNextID(string table)
        {
            try
            {
                
                int val = 0;
                string qNextID = $"SELECT CASE COALESCE(MAX(payheaderid),0)  WHEN 0  THEN 0+1 ELSE MAX(payheaderid) + 1 end as maxid from {table}";

                DataTable dtNextID = DataAccess.FromQueryDatatable(qNextID, "Finances");

                if(dtNextID.Rows.Count > 0)
                    val = int.Parse(dtNextID.Rows[0]["maxid"].ToString());

                return val;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public static bool WriteFileTxtPagos(ComplementoDTO complemento, FiscalCompany fiscalCompany, string outpathfile)
        {

            try
            {
                using (StreamWriter sw = new StreamWriter(outpathfile, false, Encoding.GetEncoding(1252)))
                {
                    // Escritura datos estáticos y Header general
                    sw.WriteLine("CFD\t840");
                    sw.WriteLine("Version\t4.0");
                    sw.WriteLine("EfectoCFD\tP");
                    sw.WriteLine($"Serie\t{complemento.Serie ?? ""}");
                    sw.WriteLine($"Folio\t{complemento.Folio}");
                    sw.WriteLine($"Fecha\t{(complemento.Fecha.HasValue ? complemento.Fecha.Value.ToString("yyyy-MM-ddTHH:mm:ss") : "")}");
                    sw.WriteLine($"Complemento\t{complemento.Complemento ?? ""}");
                    sw.WriteLine($"LugarExp\t{complemento.LugarExpedicion ?? ""}");

                    // Datos Emisor (FiscalCompany)
                    sw.WriteLine($"ERFC\t{fiscalCompany?.rfc ?? ""}");
                    sw.WriteLine($"RegFiscal\t{fiscalCompany?.regimenfiscal ?? ""}");
                    sw.WriteLine($"ENombre\t{fiscalCompany?.comname ?? ""}");
                    sw.WriteLine($"ECalle\t{fiscalCompany?.calle ?? ""}");
                    sw.WriteLine($"ENoext\t{fiscalCompany?.numeroext ?? ""}");
                    sw.WriteLine($"EColon\t{fiscalCompany?.colonia ?? ""}");
                    sw.WriteLine($"EEdo\t{fiscalCompany?.estado ?? ""}");
                    sw.WriteLine($"Epais\t{fiscalCompany?.pais ?? ""}");
                    sw.WriteLine($"ECP\t{fiscalCompany?.cp ?? ""}");

                    // Datos Receptor (CustomerInvoice dentro de Complemento)
                    var receptor = complemento.CustomerInvoice;
                    sw.WriteLine($"RRFC\t{receptor?.rfc ?? ""}");
                    sw.WriteLine($"RNombre\t{receptor?.client ?? ""}");
                    sw.WriteLine($"RDomFiscal\t{receptor?.cp ?? ""}");  // Atención: mismo cp para Domicilio Fiscal
                    sw.WriteLine($"RRegFiscal\t{receptor?.regfiscal ?? ""}");
                    sw.WriteLine($"RCalle\t{receptor?.calle ?? ""}");
                    sw.WriteLine($"RLoc\t{receptor?.localidad ?? ""}");
                    sw.WriteLine($"RMunic\t{receptor?.municipio ?? ""}");
                    sw.WriteLine($"REdo\t{receptor?.estado ?? ""}");
                    sw.WriteLine($"Rpais\t{receptor?.pais ?? ""}");
                    sw.WriteLine($"RCP\t{receptor?.cp ?? ""}");

                    // Campos estáticos
                    sw.WriteLine("NumLin\t1");
                    sw.WriteLine("CmPgVersion\t2.0");

                    // Monto total pagado
                    sw.WriteLine($"CmPgMontoTotalPagos\t{complemento.MontoTotalPagado}");

                    // Datos del Pago
                    if (complemento.Pago != null)
                    {
                        var pago = complemento.Pago;
                        sw.WriteLine("CmPgPago\t1"); // Valor fijo o dinámico según contexto
                        sw.WriteLine($"CmPgFechaPago\t{(pago.FechaPago.HasValue ? pago.FechaPago.Value.ToString("yyyy-MM-ddTHH:mm:ss") : "")}");
                        sw.WriteLine($"CmPgFormaDePago\t{pago.FormaPago ?? ""}");
                        sw.WriteLine($"CmPgDivisOp\t{pago.Moneda ?? ""}");
                        var cmPgTc = complemento.Pago.Moneda == "USD" ? "1" : complemento.Pago.TipoCambio.ToString();
                        sw.WriteLine($"CmPgTC\t{cmPgTc}");
                        sw.WriteLine($"CmPgMonto\t{pago.Monto}");
                        sw.WriteLine($"CmPgNumOperacion\t{pago.NumeroOperacion ?? ""}");
                        sw.WriteLine($"CmPgERfcCtaOrd\t{pago.EmisorRFCCtaOrdenante ?? ""}");
                        sw.WriteLine($"CmPgBancoOrdExt\t{pago.BancoOrdenanteExterior ?? ""}");
                        sw.WriteLine($"CmPgCtaOrd\t{pago.CuentaOrdenante ?? ""}");
                        sw.WriteLine($"CmPgERfcCtaBen\t{pago.EmisorRFCCtaBeneficiaria ?? ""}");
                        sw.WriteLine($"CmPgCtaBen\t{pago.CuentaBeneficiaria ?? ""}");

                        // Documentos relacionados
                        if (pago.DocumentosRelacionados != null)
                        {
                            foreach (var factura in pago.DocumentosRelacionados)
                            {
                                sw.WriteLine($"CmPgDctoRel\t{pago.DocumentosRelacionados.IndexOf(factura) + 1}");
                                sw.WriteLine($"CmPgIdDoc\t{factura.Uuid ?? ""}");
                                sw.WriteLine($"CmPgSerieP\t{factura.Serie ?? ""}");
                                sw.WriteLine($"CmPgFolioP\t{factura.Folio ?? ""}");
                                sw.WriteLine($"CmPgDivisOpDR\t{factura.Moneda ?? ""}");
                                sw.WriteLine($"CmPgEquivalenciaDR\t{factura.equivalenciaDR}");
                                sw.WriteLine($"CmPgNumParcialidad\t{factura.Parcialidad}");
                                sw.WriteLine($"CmPgImpSaldoAnt\t{factura.ImporteSaldoAnterior}");
                                sw.WriteLine($"CmPgImpPagado\t{factura.ImportePagado}");
                                sw.WriteLine($"CmPgImpSaldoInsoluto\t{factura.SaldoInsoluto.ToString("0.00")}");
                                var objetoImp = factura.Conceptos?.Count > 0 ? factura.Conceptos[0].ObjetoImp ?? "" : "";
                                sw.WriteLine($"CmPgObjetoImpDR\t{objetoImp}");

                                // ImpuestosDR: solo cuando ObjetoImpDR = "02" (sujeto a impuesto)
                                // La tasa se toma directamente del XML de la factura original (no hardcodeada)
                                if (objetoImp == "02" && factura.Conceptos != null && factura.Conceptos.Count > 0)
                                {
                                    // Proporcion del pago respecto al total de la factura
                                    decimal ratio = factura.TotalFactura > 0
                                        ? factura.ImportePagado / factura.TotalFactura
                                        : 0m;

                                    // ---- Traslados (IVA, IEPS) ----
                                    var trasladosAgrupados = factura.Conceptos
                                        .SelectMany(c => c.Traslados)
                                        .GroupBy(t => new { t.Impuesto, t.TipoFactor, t.TasaOCuota });

                                    foreach (var grupo in trasladosAgrupados)
                                    {
                                        decimal baseTotal = grupo.Sum(t => t.Base);
                                        decimal baseDR    = Math.Round(baseTotal * ratio, 6);
                                        decimal importeDR = Math.Round(baseDR * grupo.Key.TasaOCuota, 6);

                                        sw.WriteLine($"CmPgDescTipoImpDR\t{grupo.Key.Impuesto}");
                                        sw.WriteLine($"CmPgBaseImpDR\t{baseDR:0.000000}");
                                        sw.WriteLine($"CmPgCategImpDR\tT");
                                        sw.WriteLine($"CmPgTipoFactorDR\t{grupo.Key.TipoFactor}");
                                        sw.WriteLine($"CmPgPorImpDR\t{grupo.Key.TasaOCuota:0.000000}");
                                        sw.WriteLine($"CmPgImporImpDR\t{importeDR:0.000000}");
                                    }

                                    // ---- Retenciones (ISR, IVA retenido) ----
                                    var retencionesAgrupadas = factura.Conceptos
                                        .SelectMany(c => c.Retenciones)
                                        .GroupBy(r => new { r.Impuesto, r.TipoFactor, r.TasaOCuota });

                                    foreach (var grupo in retencionesAgrupadas)
                                    {
                                        decimal baseTotal = grupo.Sum(r => r.Base);
                                        decimal baseDR    = Math.Round(baseTotal * ratio, 6);
                                        decimal importeDR = Math.Round(baseDR * grupo.Key.TasaOCuota, 6);

                                        sw.WriteLine($"CmPgDescTipoImpR\t{grupo.Key.Impuesto}");
                                        sw.WriteLine($"CmPgBaseRetDR\t{baseDR:0.000000}");
                                        sw.WriteLine($"CmPgCategImpR\tR");
                                        sw.WriteLine($"CmPgTipoFactorR\t{grupo.Key.TipoFactor}");
                                        sw.WriteLine($"CmPgPorImpR\t{grupo.Key.TasaOCuota:0.000000}");
                                        sw.WriteLine($"CmPgImporImpR\t{importeDR:0.000000}");
                                    }
                                }
                            }

                            // ImpuestosP: totales de impuestos a nivel pago
                            // Solo se escriben si al menos un documento tiene ObjetoImpDR = "02"
                            // Si el pago es en MXN y las facturas en USD, se convierte usando el TC del pago
                            var docsConImpuesto = pago.DocumentosRelacionados
                                .Where(f => (f.Conceptos?.Count > 0 ? f.Conceptos[0].ObjetoImp ?? "" : "") == "02")
                                .ToList();

                            if (docsConImpuesto.Any())
                            {
                                decimal tcPago = pago.TipoCambio > 0 ? pago.TipoCambio : 1m;

                                // Agrupa todos los traslados de todos los documentos por (Impuesto, TipoFactor, TasaOCuota)
                                var trasladosTotalesP = docsConImpuesto
                                    .SelectMany(f =>
                                    {
                                        decimal ratio = f.TotalFactura > 0 ? f.ImportePagado / f.TotalFactura : 0m;
                                        // Conversion a MXN si el pago es MXN y la factura es USD
                                        decimal conv = (pago.Moneda == "MXN" && f.Moneda == "USD") ? tcPago : 1m;

                                        return f.Conceptos
                                            .SelectMany(c => c.Traslados)
                                            .GroupBy(t => new { t.Impuesto, t.TipoFactor, t.TasaOCuota })
                                            .Select(g => new
                                            {
                                                g.Key.Impuesto,
                                                g.Key.TipoFactor,
                                                g.Key.TasaOCuota,
                                                BaseConv   = Math.Round(g.Sum(t => t.Base) * ratio * conv, 6),
                                                ImporteConv = Math.Round(Math.Round(g.Sum(t => t.Base) * ratio, 6) * g.Key.TasaOCuota * conv, 6)
                                            });
                                    })
                                    .GroupBy(t => new { t.Impuesto, t.TipoFactor, t.TasaOCuota })
                                    .Select(g => new
                                    {
                                        g.Key.Impuesto,
                                        g.Key.TipoFactor,
                                        g.Key.TasaOCuota,
                                        BaseT  = Math.Round(g.Sum(x => x.BaseConv), 2),
                                        MontoT = Math.Round(g.Sum(x => x.ImporteConv), 2)
                                    });

                                foreach (var grupo in trasladosTotalesP)
                                {
                                    sw.WriteLine($"CmPgTipImpT\t{grupo.Impuesto}");
                                    sw.WriteLine($"CmPgBaseImpT\t{grupo.BaseT:0.00}");
                                    sw.WriteLine($"CmPgTipFactT\t{grupo.TipoFactor}");
                                    sw.WriteLine($"CmPgPorImpT\t{grupo.TasaOCuota:0.000000}");
                                    sw.WriteLine($"CmPgMonImpT\t{grupo.MontoT:0.00}");
                                }

                                // Retenciones totales a nivel pago
                                var retencionesTotalesP = docsConImpuesto
                                    .SelectMany(f =>
                                    {
                                        decimal ratio = f.TotalFactura > 0 ? f.ImportePagado / f.TotalFactura : 0m;
                                        decimal conv = (pago.Moneda == "MXN" && f.Moneda == "USD") ? tcPago : 1m;

                                        return f.Conceptos
                                            .SelectMany(c => c.Retenciones)
                                            .GroupBy(r => new { r.Impuesto, r.TipoFactor, r.TasaOCuota })
                                            .Select(g => new
                                            {
                                                g.Key.Impuesto,
                                                g.Key.TipoFactor,
                                                g.Key.TasaOCuota,
                                                BaseConv    = Math.Round(g.Sum(r => r.Base) * ratio * conv, 6),
                                                ImporteConv = Math.Round(Math.Round(g.Sum(r => r.Base) * ratio, 6) * g.Key.TasaOCuota * conv, 6)
                                            });
                                    })
                                    .GroupBy(r => new { r.Impuesto, r.TipoFactor, r.TasaOCuota })
                                    .Select(g => new
                                    {
                                        g.Key.Impuesto,
                                        g.Key.TipoFactor,
                                        g.Key.TasaOCuota,
                                        BaseT  = Math.Round(g.Sum(x => x.BaseConv), 2),
                                        MontoT = Math.Round(g.Sum(x => x.ImporteConv), 2)
                                    });

                                foreach (var grupo in retencionesTotalesP)
                                {
                                    sw.WriteLine($"CmPgTipImpR\t{grupo.Impuesto}");
                                    sw.WriteLine($"CmPgBaseImpR\t{grupo.BaseT:0.00}");
                                    sw.WriteLine($"CmPgTipFactR\t{grupo.TipoFactor}");
                                    sw.WriteLine($"CmPgPorImpR\t{grupo.TasaOCuota:0.000000}");
                                    sw.WriteLine($"CmPgMonImpR\t{grupo.MontoT:0.00}");
                                }
                            }
                        }
                    }

                    sw.Flush();
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

    }
}
