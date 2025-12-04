using ConsultaProdutos.Externsions;
using ConsultaProdutos.Helper;
using ConsultaProdutos.Model;
using ConsultaProdutos.Repository;
using ConsultaProdutos.Routes;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddElasticsearch(builder.Configuration);
builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Seed dos produtos
using (var scope = app.Services.CreateScope())
{
    var repository = scope.ServiceProvider.GetRequiredService<IProdutoRepository>();
    await SeedProduto.SeedAsync(repository);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

ProductRoutes.MapProductRoutes(app);

app.Run();


