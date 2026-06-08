using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Options;
using ElectronicInvoiceV2_API.Models;
using System.Text.Json;
using System.Text;

namespace ElectronicInvoiceV2_API.Helpers
{
    
    public static class MailHelper
    {
        private static SmtpSettings _smtpSettings;
        private static bool _isInitialized = false;

        // Método para inicializar desde IConfiguration
        public static void Initialize(IConfiguration configuration)
        {
            _smtpSettings = new SmtpSettings();
            configuration.GetSection("SmtpSettings").Bind(_smtpSettings);
            _isInitialized = true;
        }

        public static bool SendMail(string toEmail, string subject, string body, string attachmentPath, bool isHtml = true)
        {
            try
            {

                if (!_isInitialized || _smtpSettings == null)
                    throw new InvalidOperationException("MailHelper no está inicializado. Llama a Initialize antes de enviar correo.");


                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(_smtpSettings.FromName, _smtpSettings.FromEmail));
                message.To.Add(MailboxAddress.Parse(toEmail));
                message.Subject = subject;
                var builder = new BodyBuilder();

                if (isHtml)
                {
                    builder.HtmlBody = body;
                }
                else
                {
                    builder.TextBody = body;
                }

                // Agregar adjunto si existe y es ruta válida
                if (!string.IsNullOrEmpty(attachmentPath) && File.Exists(attachmentPath))
                {
                    builder.Attachments.Add(attachmentPath);
                }

                message.Body = builder.ToMessageBody();

                using var client = new SmtpClient();

                client.Connect(_smtpSettings.Host, _smtpSettings.Port, SecureSocketOptions.Auto);

                // Si usas autenticación, recuerda llamar client.Authenticate(usuario, contraseña);

                client.Send(message);
                client.Disconnect(true);

                return true;
            }
            catch (Exception ex)
            {   
                return false; // fallo
            }
        }

        public static EmailResponse SendEmailV2(EmailRequestModel request)
        {
            var response = new EmailResponse();

            try
            {
                var url = "http://ssc03ndw000290/IBM_TransferQuery_API/api/emailsend/send-mail";
                var json = JsonSerializer.Serialize(request);

                using var httpClient = new HttpClient();

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Llamada sincrónica bloqueando la tarea asíncrona
                var httpResponse = httpClient.PostAsync(url, content).GetAwaiter().GetResult();

                httpResponse.EnsureSuccessStatusCode();

                var responseContent = httpResponse.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                var emailResult = JsonSerializer.Deserialize<EmailResponse>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (emailResult != null)
                {
                    return emailResult;
                }
                else
                {
                    response.Success = false;
                    response.Message = "Respuesta del servidor no pudo ser deserializada.";
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "Error al enviar correo.";
                response.Error = ex.Message;
                return response;
            }
        }

        public static string GeneratePaymentComplementEmailBody(User user, string folio, string monto,string moneda,string fileName)
        {

            string template = @"
            <!DOCTYPE html>
            <html lang=""es"">
            <head>
              <meta charset=""UTF-8"" />
              <title>Complemento de Pago Generado</title>
            </head>
            <body style=""margin:0; padding:0; background-color:#f5f7fa; font-family:Arial, sans-serif;"">
            
              <!-- Container principal -->
              <table width=""100%"" cellpadding=""0"" cellspacing=""0"" border=""0"" bgcolor=""#f5f7fa"">
                <tr>
                  <td align=""center"" style=""padding: 20px 0;"">
                    
                    <!-- Tabla principal blanca -->
                    <table width=""620"" cellpadding=""0"" cellspacing=""0"" border=""0"" bgcolor=""#ffffff"" style=""border-radius:10px; box-shadow: 0 6px 18px rgba(0,0,0,0.1);"">
                      
                      <!-- Header azul -->
                      <tr>
                        <td bgcolor=""#24518E"" style=""padding: 25px 40px; text-align: center; color: white; font-weight: bold; font-size: 26px; text-transform: uppercase;"">
                          ELECTRONIC INVOICE
                        </td>
                      </tr>
                      
                      <!-- Contenido principal -->
                      <tr>
                        <td style=""padding: 32px 40px; color: #444444; font-size: 16px; line-height: 1.5;"">
                          <p style=""margin:0 0 20px 0;"">Estimado usuario <strong>{{UserName}}</strong> de <strong>Electronic Invoice</strong>,</p>
            
                          <p style=""margin:0 0 20px 0;"">
                            Le informamos que se ha generado correctamente el archivo de complemento de pago con la siguiente información:
                          </p>
            
                          <!-- Caja resaltada azul claro con borde izquierdo azul -->
                          <table width=""100%"" cellpadding=""10"" cellspacing=""0"" border=""0"" bgcolor=""#e9f0fc"" style=""border-left: 6px solid #24518E; border-radius: 3px; margin-   bottom:      28px;"">
                            <tr>
                              <td style=""color: #1f3d7a; font-weight: 600; font-size: 15px;"">
                                <p style=""margin: 5px 0;""><strong style=""color:#E03A37;"">Folio:</strong> {{FolioComplemento}}</p>
                                <p style=""margin: 5px 0;""><strong style=""color:#E03A37;"">Monto:</strong> {{Monto}}</p>
                                <p style=""margin: 5px 0;""><strong style=""color:#E03A37;"">Fecha y hora de generación:</strong> {{DateTime}}</p>
                                <p style=""margin: 5px 0;""><strong style=""color:#E03A37;"">Nombre del archivo:</strong> {{FileName}}</p>
                              </td>
                            </tr>
                          </table>
            
                          <p style=""margin:0;"">Si tiene alguna pregunta o requiere asistencia, por favor contacte al soporte de <strong>Strattec</strong>.</p>
                        </td>
                      </tr>
            
                      <!-- Footer -->
                      <tr>
                        <td bgcolor=""#f0f2f7"" style=""padding: 18px 40px; text-align: center; font-size: 13px; color: #777777; font-style: italic; border-top: 1px solid #dddddd;"">
                          &copy; 2025 <strong>Strattec de México</strong> &reg;. Todos los derechos reservados.
                        </td>
                      </tr>
            
                    </table>
                  </td>
                </tr>
              </table>
            
            </body>
            </html>";

            string formattedDate = DateTime.Now.ToString("yyyy-MM-dd hh:mm tt");
            string htmlBody = template.Replace("{{UserName}}",user.userFirstname + " " + user.userLastname)
                                      .Replace("{{FolioComplemento}}",folio)
                                      .Replace("{{Monto}}", "$" + monto + " " + moneda)
                                      .Replace("{{FileName}}", System.Net.WebUtility.HtmlEncode(fileName))
                                      .Replace("{{DateTime}}", System.Net.WebUtility.HtmlEncode(formattedDate));

            return htmlBody;
        }
    }
}
