using Microsoft.AspNetCore.Mvc;
using VendaERP.Core;
using VendaERP.Core.Security;

var builder = WebApplication.CreateBuilder(args);


// Conexão usada só no seu computador. Ela fica no appsettings.Local.json, que o Git ignora e que não vai
// para o servidor. No servidor a conexão vem da licença de quem abriu o app.
if (builder.Environment.IsDevelopment())
    builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

builder.Services.Configure<DBSettings>(builder.Configuration.GetSection("MongoConnection"));

// Uma conexão por licença. O DBAccess de cada requisição recebe o banco da licença que está na sessão.
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();
builder.Services.AddSingleton<ConexoesPorLicenca>();
builder.Services.AddSingleton<VisualDoParceiro>();
builder.Services.AddScoped(servicos => new DBAccess(LicencaMiddleware.BancoAtual(servicos.GetRequiredService<IHttpContextAccessor>().HttpContext)));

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
// Todo envio que não seja GET precisa do código antifalsificação que os formulários do app carregam,
// menos no modo de exemplo.
builder.Services.AddControllersWithViews(opcoes =>
{
    if (!modoDeExemplo)
    {
        opcoes.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    }
    // Campo de valor aceita "1.234,56".
    opcoes.ModelBinderProviders.Insert(0, new NumeroBrasileiroBinderProvider());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/erro");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// No modo de exemplo a página abre dentro da prévia do VS Code, que os cabeçalhos bloqueariam.
if (!modoDeExemplo)
    app.UseMiddleware<CabecalhosDeSeguranca>();

app.UseHttpsRedirection();
app.UseStaticFiles();

// Precisa ficar antes do UseRouting: é aqui que a requisição ganha a licença, ou vira a tela de aviso.
// Só com DADOS_DE_EXEMPLO=1, em desenvolvimento, o app abre sem licença: nesse modo nada vai ao banco.
if (!modoDeExemplo)
    app.UseMiddleware<LicencaMiddleware>();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "inicio",
    pattern: "",
    defaults: new { controller = "Fornada", action = "Index" });

// A tela de aviso e o pedido de liberação são do modelo.
app.MapControllerRoute(
    name: "licenca",
    pattern: "Licenca/{action}",
    defaults: new { controller = "Licenca" });

await app.RunAsync();
