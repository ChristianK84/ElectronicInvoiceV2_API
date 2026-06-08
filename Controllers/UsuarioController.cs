using ElectronicInvoiceV2_API.Helpers;
using ElectronicInvoiceV2_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Novell.Directory.Ldap;
using System.DirectoryServices.AccountManagement;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ElectronicInvoiceV2_API.Controllers
{
    [Route("api/Usuario")]
    [AllowAnonymous]
    [ApiController]
    [EnableCors("AllowAngularApp")]
    public class UsuarioController : ControllerBase
    {

        private readonly AuthCredentials _authSettings;


        public UsuarioController(IOptions<AuthCredentials> authSettings)
        {
            _authSettings = authSettings.Value;
        }

        [HttpPost]
        [Route("Login")]
        public async Task<ActionResult> Login(string Username, string Password, string Context)
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password) || string.IsNullOrEmpty(Context))
                return BadRequest("Todos los campos son requeridos");

            try
            {
                string userDN = ConstructUserDN(Username, Context);

                using (var connection = new LdapConnection())
                {
                    
                    await Task.Run(() => connection.ConnectAsync(_authSettings.Host, _authSettings.Port));

                    if (!connection.Connected)
                        return StatusCode(503, "No se pudo conectar al servidor LDAP");


                    try
                    {
                        
                        await Task.Run(() => connection.BindAsync(userDN, Password));
                        return Ok(new { Token = GenerateUserToken(Username) });
                    }
                    catch (LdapException lex)
                    {
                        return Ok(new { Token = "" });
                    }

                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error inesperado: {ex.Message}");
            }
        }


        [HttpPost]
        [Route("LoginAD")]
        public ActionResult LoginAD([FromBody] LoginRequest request)
        {

            //Si el usuario esta autorizado en useraccess
            if (UserHelper.isAuthorized(request.Username))
            {

                UserLoginDTO userDTO = new UserLoginDTO();

                //Obtener usuario mediante Active Directory
                try
                {
                    using (var context = new PrincipalContext(ContextType.Domain, "strattec.com", request.Username, request.Password))
                    {
                        if (context.ValidateCredentials(request.Username, request.Password, ContextOptions.Negotiate))
                        {
                            using (var searcher = new PrincipalSearcher(new UserPrincipal(context)))
                            {
                                UserPrincipal user = UserPrincipal.FindByIdentity(context, request.Username);
                                if (user != null)
                                {
                                    System.DirectoryServices.DirectoryEntry de = user.GetUnderlyingObject() as System.DirectoryServices.DirectoryEntry;

                                    User u = new User
                                    {
                                        userName = de.Properties["samAccountName"].Value.ToString().ToUpper(),
                                        userFirstname = de.Properties["givenName"].Value.ToString(),
                                        userLastname = de.Properties["sn"].Value.ToString(),
                                        userEmail = de.Properties["userPrincipalName"].Value.ToString(),
                                        title = de.Properties["title"].Value.ToString()

                                    };

                                    UserLoginDTO userLoginDTO = new UserLoginDTO()
                                    {
                                        token = GenerateUserToken(request.Username),
                                        user = u
                                    };

                                    return Ok(userLoginDTO);
                                }
                            }
                        }
                    }

                    return NotFound();
                }
                catch (Exception ex)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
                }
            }
            else
            {
                return StatusCode(StatusCodes.Status500InternalServerError,"Usuario no autorizado");
            }

        }

        private string GenerateUserToken(string username)
        {
            Guid guid = Guid.NewGuid();
            string token = guid.ToString("N").ToUpper();

            string qUpdateToken = $"UPDATE useraccesstoken SET token = '{token}', wwhen = GETDATE() WHERE login = '{username}'";
            DataAccess.FromQueryDatatable(qUpdateToken, "Finances");

            return token;
        }


        private string ConstructUserDN(string username, string context)
        {
            var ou = context switch
            {
                "JUAREZ" => "JUAREZ",
                "MILW" => "MILW",
                "ELPASO" => "MILW",
                "LEON" => "LEON",
                _ => "MILW"
            };

            return $"CN={username},OU={ou},O=SSC";
        }

        public class LoginRequest
        {
            public string Username { get; set; }
            public string Password { get; set; }
        }
    }
}
