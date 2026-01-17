using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using FirebaseAdmin.Auth;
using Microsoft.AspNetCore.Authorization;
using Presentation.Configurations.Authorization.AuthorizationHandlers;
using Presentation.Configurations.Extensions;
using Presentation.Helpers;
using Core.Interfaces.Services;
using DataAccessLayer.Services;
using DataAccessLayer;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMemoryCache();

builder.Services.AddSwaggerExplorer();
builder.Services.AddControllers() .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });;

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ParkFinderMasterContext>(options =>
    options.UseSqlServer(connectionString)
           .EnableSensitiveDataLogging() // Enables detailed logging
           .LogTo(Console.WriteLine, LogLevel.Information));


builder.Services.AddIdentityHandlerAndStores();
builder.Services.AddAuth(builder);

FirebaseApp.Create(new AppOptions()
{
    Credential = GoogleCredential.FromFile("Configurations/FirebaseKey/serviceAccountKey.json")
});
builder.Services.AddSingleton(FirebaseAuth.DefaultInstance);
builder.Services.AddScopeInjection();
builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);
builder.Services.AddSingleton<IAuthorizationHandler, RoleAuthorizationHandler>();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.ApplyMigrations();

}
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/images"))
    {
        await next.Invoke(); 
    }
    else
    {
        await next.Invoke();
    }
});
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();  // Ensure routing comes before auth middleware



app.UseCors(policy => policy
    .AllowAnyOrigin()
    .AllowAnyMethod()
    .AllowAnyHeader());



// Map controllers after setting up authentication and authorization
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.UseStaticFiles();

await app.RunAsync();
