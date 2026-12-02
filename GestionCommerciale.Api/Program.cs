using GestionCommerciale.Core.Repositories;
using GestionCommerciale.Core.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "GestionCommerciale API", Version = "v1" });
});

// Injection Singleton — même List<T> partagée entre toutes les requêtes
builder.Services.AddSingleton<IProduitRepository, ProduitRepositoryImplement>();
builder.Services.AddSingleton<IClientRepository, ClientRepositoryImplement>();
builder.Services.AddSingleton<IFournisseurRepository, FournisseurRepositoryImplement>();
builder.Services.AddSingleton<IVenteRepository, VenteRepositoryImplement>();
builder.Services.AddSingleton<IFactureRepository, FactureRepositoryImplement>();

builder.Services.AddSingleton<IProduitService, ProduitServiceImplement>();
builder.Services.AddSingleton<IClientService, ClientServiceImplement>();
builder.Services.AddSingleton<IFournisseurService, FournisseurServiceImplement>();
builder.Services.AddSingleton<IVenteService, VenteServiceImplement>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "GestionCommerciale API v1"));

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
