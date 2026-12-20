using VendaERP.Core;

var builder = WebApplication.CreateBuilder(args);


builder.Services.Configure<DBSettings>(builder.Configuration.GetSection("MongoConnection"));

builder.Services.AddSingleton<DBAccess>();

// A prévia do VS Code não manda cookie: só no modo de exemplo, em desenvolvimento,
// os envios ficam sem a proteção antifalsificação.
var modoDeExemplo = builder.Environment.IsDevelopment() && builder.Configuration["DADOS_DE_EXEMPLO"] == "1";

// No modo de exemplo tudo fica na memória e o DBAccess nem chega a ser criado.
if (modoDeExemplo)
{
    builder.Services.AddSingleton<App.Models.IFornadaDados, App.Models.DadosDeExemplo>();
}
else
{
    builder.Services.AddScoped<App.Models.IFornadaDados, App.Models.DadosDoErp>();
}

// Add services to the container.
builder.Services.AddControllersWithViews(opcoes =>
{
    if (!modoDeExemplo)
    {
        opcoes.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute());
    }
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/erro");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "inicio",
    pattern: "",
    defaults: new { controller = "Fornada", action = "Index" });

app.Run();
