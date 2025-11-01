using MedVoll.Web.Filters;
using MedVoll.Web.Interfaces;
using MedVoll.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Extensions.DependencyInjection.Extensions;



var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<ExceptionHandlerFilter>();
});

var uri = new Uri(builder.Configuration["MedVoll.GatewayYarp.Url"]!);
HttpClient httpClient = new HttpClient()
{
    BaseAddress = uri
};

builder.Services.AddScoped<ExceptionHandlerFilter>();
builder.Services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddHttpClient<IMedVollApiService, MedVollApiService>();
builder.Services.AddSingleton(typeof(HttpClient), httpClient);
builder.Services.AddRazorPages();

//builder.Services.AddAuthentication(options =>
//{
//    options.DefaultScheme = "Cookies";
//    options.DefaultChallengeScheme = "oidc";
//})
//.AddCookie("Cookies", c =>
//{
//    c.ExpireTimeSpan = TimeSpan.FromMinutes(10);
//    c.Events = new CookieAuthenticationEvents
//    {
//        OnRedirectToAccessDenied = (context) =>
//        {
//            context.HttpContext.Response.Redirect(builder.Configuration["MedVoll.IdentityServer"] + "/Account/AccessDenied");
//            return Task.CompletedTask;
//        }
//    };
//})
//.AddOpenIdConnect("oidc", options =>
//{
//    options.Authority = builder.Configuration["MedVoll.IdentityServer"]; // https://localhost:5001

//    options.ClientId = "medvoll.web";
//    options.ClientSecret = builder.Configuration["Client:Secret"];
//    options.ResponseType = "code";
//    options.RequireHttpsMetadata = false;
  
//    options.Scope.Clear();
//    options.Scope.Add("medvoll.api");
//    options.Scope.Add("offline_access");

//    options.SaveTokens = true;
//    options.GetClaimsFromUserInfoEndpoint = true;

//    // Em dev, não valide o issuer (pois pode variar por certificado)
//    options.TokenValidationParameters.ValidateIssuer = false;

//    options.Events = new Microsoft.AspNetCore.Authentication.OpenIdConnect.OpenIdConnectEvents
//    {
//        OnRedirectToIdentityProvider = context =>
//        {
//            Console.WriteLine($"Redirecionando para: {context.ProtocolMessage.IssuerAddress}");
//            return Task.CompletedTask;
//        },
//        OnAuthorizationCodeReceived = context =>
//        {
//            Console.WriteLine("Authorization code recebido.");
//            return Task.CompletedTask;
//        },
//        OnTokenResponseReceived = context =>
//        {
//            Console.WriteLine("Token response recebido.");
//            return Task.CompletedTask;
//        },
//        OnRemoteFailure = context =>
//        {
//            Console.WriteLine($"Falha OIDC: {context.Failure?.Message}");
//            context.Response.Redirect("/");
//            context.HandleResponse();
//            return Task.CompletedTask;
//        }
//    };
//});



builder.Services.AddControllersWithViews();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/erro/500");
    app.UseStatusCodePagesWithReExecute("/erro/{0}");
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

//app.UseAuthentication(); // deve ser declarado antes do authorization
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages().RequireAuthorization();

app.Run();
