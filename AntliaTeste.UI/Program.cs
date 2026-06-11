using AntliaTeste.UI.Components;
using AntliaTeste.Domain.Interface;
using AntliaTeste.Infrastructure.Repository;
using AntliaTeste.Business.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

string connectionString = "Server=.\\SQLEXPRESS;Database=MovimentosManuais;User Id=candidato;Password=candidato123;TrustServerCertificate=True;";
//string connectionString = "Server=NOTEVWSBCN3\\SQLEXPRESS01;Database=MovimentosManuais;Integrated Security=True;TrustServerCertificate=True;";

builder.Services.AddScoped<IMovimentoManualRepository>(provider => new MovimentoManualRepository(connectionString));
builder.Services.AddScoped<MovimentoManualService>();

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
