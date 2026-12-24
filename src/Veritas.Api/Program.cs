using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Veritas.Api;
using Veritas.Api.Health;
using Veritas.Infrastructure.Persistence;



var builder = WebApplication.CreateBuilder(args);


//Dependency injection:Services
builder.Services.AddApiDIServices(builder.Configuration); //paramitise
// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
//Dependency injection : WebHuillder
builder.WebHost.AddApiDiwebHost();

//Health Checks
builder.Services.AddHealthChecks().AddCheck<DatabaseHealth>("veritas-sql");

var app = builder.Build();








// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
    
         
}
else
{
    app.UseHttpsRedirection();
}
app.MapHealthChecks("/health");
app.MapControllers();
//Apply migrations on startup
await app.ApplyMigrationsAsync();

//Seed Dev Data
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<VeritasDbContext>();
    await DevDataSeeder.SeedAsync(db);
}

app.Run();


