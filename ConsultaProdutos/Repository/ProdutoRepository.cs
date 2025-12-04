using ConsultaProdutos.Model;
using Nest;
using System.Net;

namespace ConsultaProdutos.Repository
{
    public interface IProdutoRepository
    {
        //crud
        Task<IEnumerable<ProductDocument>> GetAllAsync();
        Task<ProductDocument> GetByIdAsync(string id);
        Task<IEnumerable<ProductDocument>> GetByNameAsync(string name);
        Task CreateAsync(ProductDocument produto);
        Task UpdateAsync(ProductDocument produto);
        Task DeleteAsync(string id);
        Task<IEnumerable<ProductDocument>> SearchTerm(string query);
        Task DeleteAll();
    }
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly IElasticClient _elasticClient;
        public ProdutoRepository(IElasticClient elasticClient)
        {
            _elasticClient = elasticClient;
        }

        public async Task<IEnumerable<ProductDocument>> GetAllAsync()
        {
            var response = await _elasticClient.SearchAsync<ProductDocument>(s => s
                .Query(q => q
                    .MatchAll()
                )
                .Size(1000) // Limitar a 1000 resultados
            );
            if (!response.IsValid)
            {
                throw new Exception($"Erro ao buscar produtos: {response.OriginalException.Message}");
            }
            return response.Documents;
        }

        //use funcs
        public Task<IEnumerable<ProductDocument>> SearchTerm(string term)
        {
            var funcs = new List<Func<QueryContainerDescriptor<ProductDocument>, QueryContainer>>();
            if (!string.IsNullOrEmpty(term))
            {
                // primeiro por nome, descricao e categoria  
                funcs.AddRange(new Func<QueryContainerDescriptor<ProductDocument>, QueryContainer>[]
                {
                   q => q.Match(m => m.Field(f => f.Name).Query(term).Boost(5.0).Fuzziness(Fuzziness.EditDistance(2))),  
                   q => q.MatchPhrase(m => m.Field(f => f.Name).Query(term).Boost(2.0)),
                   q => q.Prefix(m => m.Field(f => f.Description).Value(term).Boost(4.0)),  
                   q => q.Prefix(m => m.Field(f => f.CategoriesText).Value(term).Boost(3.0)),  
                   q => q.Match(m => m.Field(f => f.Tags).Query(term).Boost(0.0)),  
                   //q => q.Wildcard(w => w.Field(f => f.Categoria).Value($"*{term.ToLower()}*"))
                   
                }); 
            }

            var response = _elasticClient.SearchAsync<ProductDocument>(s => s
                 //.MinScore(!string.IsNullOrEmpty(term) ? 0.1 : 0)
                 .Query(q => q
                     .Bool(b => b
                         .Should(funcs)
                         .MinimumShouldMatch(1)
                     )
                 )
                 //.MatchAll()
                 .Size(100) // Limitar a 100 resultados  
             );
            if (response.Result.ApiCall.HttpStatusCode != 200)
            {
                return Task.FromResult(Enumerable.Empty<ProductDocument>());
            }
            return Task.FromResult(response.Result.Documents.AsEnumerable());
        }

        public async Task<ProductDocument> GetByIdAsync(string id)
        {
            var response = await _elasticClient.GetAsync<ProductDocument>(id);
            if (response.ApiCall.HttpStatusCode != 200)
            {
                return null;
            }
            return response.Source;
        }

        public async Task<IEnumerable<ProductDocument>> GetByNameAsync(string name)
        {
            var response = await _elasticClient.SearchAsync<ProductDocument>(s => s
                .Query(q => q
                    .Match(m => m
                        .Field(f => f.Name)
                        .Query(name)
                    )
                )
                .Size(100) // Limitar a 100 resultados
            );
            if (!response.IsValid)
            {
                throw new Exception($"Erro ao buscar produtos por nome: {response.OriginalException.Message}");
            }
            return response.Documents;
        }

        public async Task CreateAsync(ProductDocument produto)
        {
            var response = await _elasticClient.IndexDocumentAsync(produto);
            if (!response.IsValid)
            {
                //throw new Exception($"Erro ao criar produto: {response.OriginalException.Message}");
            }
        }

        public async Task UpdateAsync(ProductDocument produto)
        {
            var response = await _elasticClient.UpdateAsync<ProductDocument>(produto.Id, u => u.Doc(produto));
            if (!response.IsValid)
            {
                throw new Exception($"Erro ao atualizar produto: {response.OriginalException.Message}");
            }
        }

        public async Task DeleteAsync(string id)
        {
            var response = await _elasticClient.DeleteAsync<ProductDocument>(id);
            if (!response.IsValid)
            {
                throw new Exception($"Erro ao deletar produto: {response.OriginalException.Message}");
            }
        }

        public async Task DeleteAll()
        {
            var response = await _elasticClient.SearchAsync<ProductDocument>(s => s
                .Query(q => q
                    .MatchAll()
                )
                .Size(1000) // Limitar a 1000 resultados
            );

            //delete all Produto
            await _elasticClient.DeleteManyAsync<ProductDocument>(response.Documents);
        }
    }
}
