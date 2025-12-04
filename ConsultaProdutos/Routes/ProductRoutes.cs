using ConsultaProdutos.Model;
using ConsultaProdutos.Repository;

namespace ConsultaProdutos.Routes
{
    public static class ProductRoutes
    {
        public static void MapProductRoutes(WebApplication app)
        {
            app.MapGet("/produtos", async (IProdutoRepository repository) =>
            {
                var produtos = await repository.GetAllAsync();
                return Results.Ok(produtos);
            });
            app.MapGet("/produtos/{id}", async (string id, IProdutoRepository repository) =>
            {
                var produto = await repository.GetByIdAsync(id);
                return produto is not null ? Results.Ok(produto) : Results.NotFound();
            });
            app.MapGet("/produtos/termo/{termo}", async (string termo, IProdutoRepository repository) =>
            {
                //var produtos = await repository.GetByNameAsync(name);
                var produtos = await repository.SearchTerm(termo);
                return Results.Ok(produtos);
            });
            app.MapPost("/produtos", async (ProductDocument produto, IProdutoRepository repository) =>
            {
                await repository.CreateAsync(produto);
                return Results.Created($"/produtos/{produto.Id}", produto);
            });
            app.MapPut("/produtos/{id}", async (string id, ProductDocument produto, IProdutoRepository repository) =>
            {
                var existingProduto = await repository.GetByIdAsync(id.ToString());
                if (existingProduto is null)
                {
                    return Results.NotFound();
                }

                await repository.UpdateAsync(produto);
                return Results.NoContent();
            });
            app.MapDelete("/produtos/{id}", async (string id, IProdutoRepository repository) =>
            {
                var existingProduto = await repository.GetByIdAsync(id);
                if (existingProduto is null)
                {
                    return Results.NotFound();
                }
                await repository.DeleteAsync(id);
                return Results.NoContent();
            });
            //delete all
            app.MapDelete("/produtos", async (IProdutoRepository repository) =>
            {
                await repository.DeleteAll();
                return Results.NoContent();
            });
        }
    }
}
