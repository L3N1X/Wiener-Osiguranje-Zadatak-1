using WienerInsurance.Application.Services;
using WienerInsurance.Infrastructure.Database;
using WienerInsurance.Infrastructure.Database.Commands;
using WienerInsurance.Infrastructure.Database.Queries;
using WienerInsurance.UI;

var builder = WebApplication.CreateBuilder(args);

var cs = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new ArgumentNullException("Connection string missing");

builder.Services.AddScoped<IDbConnectionFactory>(_ => new SqlConnectionFactory(cs));
builder.Services.AddScoped<PartnerQueries>();
builder.Services.AddScoped<PartnerCommands>();
builder.Services.AddScoped<PolicyCommands>();

builder.Services.AddScoped<IPartnerService, PartnerService>();
builder.Services.AddScoped<IPolicyService, PolicyService>();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
