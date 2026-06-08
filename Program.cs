using ElectronicInvoiceV2_API.Models;
using ElectronicInvoiceV2_API.Middleware;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using ElectronicInvoiceV2_API.Helpers;


var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

DataAccess.Initialize(configuration);

builder.Services.Configure<AuthCredentials>(builder.Configuration.GetSection("AuthCredentials"));

// Inicializar settings
MailHelper.Initialize(builder.Configuration);
//builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("Smtp"));

// Configurar autenticación personalizada:
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "TokenScheme";
    options.DefaultChallengeScheme = "TokenScheme";
})
.AddScheme<AuthenticationSchemeOptions, TokenAuthenticationMiddleware>("TokenScheme", options => { });




// Add services to the container.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp",
        policy => policy
            .SetIsOriginAllowed(origin => true)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials());
});
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}



app.UseHttpsRedirection();

app.UseCors("AllowAngularApp");

app.UseAuthentication();

app.UseAuthorization();


app.MapControllers();
app.Run();