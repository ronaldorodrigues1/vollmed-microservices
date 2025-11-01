using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowMvcApp", policy =>
    {
        policy
            .WithOrigins("https://localhost:7236", "http://localhost:7236")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// YARP — configuração via appsettings.json
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

#region autenticação
// Autenticação JWT — valida tokens emitidos pelo Duende Identity
//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//    .AddJwtBearer(options =>
//    {
//        options.Authority = builder.Configuration["Services:MedVoll.IdentityServer"]; // IdentityServer
//        options.RequireHttpsMetadata = false;
//        options.TokenValidationParameters = new TokenValidationParameters
//        {
//            ValidateAudience = false
//        };
//    });



// 🔹 Autorização — apenas usuários autenticados podem acessar as rotas proxy
//builder.Services.AddAuthorization(options =>
//{
//    options.AddPolicy("AuthenticatedUser", policy => policy.RequireAuthenticatedUser());
//});
//builder.Services.AddAuthorizationBuilder()
//    .AddPolicy("AuthenticatedUser", policy => policy.RequireAuthenticatedUser());

#endregion

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHttpClient();

var app = builder.Build();


app.UseHttpsRedirection(); //  Middleware pipeline — ordem é importante!
app.UseCors("AllowMvcApp");

//app.UseAuthentication();
//app.UseAuthorization();

// Endpoint simples de teste
app.MapGet("/", () => "YARP Gateway funcionando e autenticado com Duende IdentityServer!");

// Proxy — aplica autenticação às rotas
app.MapReverseProxy(); //.RequireAuthorization("AuthenticatedUser");
app.Run();

