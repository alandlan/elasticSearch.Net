using ConsultaProdutos.Model;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;
using Nest;
using System;
using System.Net;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsultaProdutos.Repository
{
    public interface IProdutoRepository
    {
        Task<IEnumerable<ProductDocument>> GetAllAsync();
        Task<ProductDocument> GetByIdAsync(string id);
        Task CreateAsync(ProductDocument produto);
        Task UpdateAsync(ProductDocument produto);
        Task DeleteAsync(string id);
        Task<IEnumerable<string>> SearchTerm(string query);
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

        public async Task<ProductDocument> GetByIdAsync(string id)
        {
            var response = await _elasticClient.GetAsync<ProductDocument>(id);
            if (response.ApiCall.HttpStatusCode != 200)
            {
                return null;
            }
            return response.Source;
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

        public async Task<IEnumerable<string>> SearchTerm(string term)
        {
            var options = new ProductListOptions()
            {
                Search = term.ToUpper().Trim(),
                HasSearchOption = true
            };

            // filter list
            var filterList = new List<ISearchFilter>
            {
                new CampaignFilter("CAMP2024", true),
                new PointRageFilter(1, 0)
            };

            string source = "int indexOf = params['_source']['name'].toLowerCase().indexOf('" + options.Search.ToLower() + "'); if( indexOf != 0 ) { return 1 } return 0 ";
            filterList.Add(new SortScriptFilter("number", source, "painless"));

            var parameters = new ProductSearchParameter(
                new PageRequest() { Page = 1, ItemsPerPage = 1000 },
                options.Search,
                filterList,
                ProductSortOption.Default,
                "CAMP2024"
            );

            List<Func<QueryContainerDescriptor<ProductDocument>, QueryContainer>> mustQuery = new List<Func<QueryContainerDescriptor<ProductDocument>, QueryContainer>>
            {
                (QueryContainerDescriptor<ProductDocument> q) => q.Term((TermQueryDescriptor<ProductDocument> t) => t.Field((ProductDocument f) => f.StatusId).Value(1)),
                (QueryContainerDescriptor<ProductDocument> q) => q.Term((TermQueryDescriptor<ProductDocument> t) => t.Field((ProductDocument f) => f.Enabled).Value(true)),
                (QueryContainerDescriptor<ProductDocument> q) => q.Term((TermQueryDescriptor<ProductDocument> t) => t.Field((ProductDocument f) => f.VisibleOnSearch).Value(true))

            };

            var mustQueryToAdd = GetSearchMustFilters(parameters.Filters); 
            mustQuery.AddRange(mustQueryToAdd);

            var queryShould = new List<Func<QueryContainerDescriptor<ProductDocument>, QueryContainer>>();
            if (!string.IsNullOrEmpty(term))
            {
                //queryShould.Add(q => q.Match(m => m.Field(f => f.Name).Query(term).Fuzziness(Fuzziness.Auto)));
                // primeiro por nome, descricao e categoria  
                queryShould.AddRange(new Func<QueryContainerDescriptor<ProductDocument>, QueryContainer>[]
                {
                    q => q.Match(m => m.Field(f => f.Name).Query(term).Boost(5.0).Fuzziness(Fuzziness.EditDistance(1))),
                    q => q.Match(m => m.Field(f => f.Brand).Query(term).Boost(2.0).Fuzziness(Fuzziness.EditDistance(0))),
                    q => q.MatchPhrase(mp => mp.Field(f => f.Name).Query(term).Boost(10.0)),
                    q => q.MatchPhrase(mp => mp.Field("marketplaceCategories.name").Query(term).Boost(10.0)),
                    //q => q.MatchPhrase(mp => mp.Field(f => f.MarketplaceCategories.First().Name).Query(term).Boost(10.0)),
                    q => q.Match(mp => mp.Field("marketplaceCategories.name").Query(term).Boost(2)),
                    //q => q.Match(m => m.Field(f => f.MarketplaceCategories.First().Name).Query(term).Boost(2.0)),
                    q => q.Match(m => m.Field("relatedProducts.name").Query(term).Boost(5.0).Fuzziness(Fuzziness.EditDistance(1))),
                    //q => q.Match(m => m.Field(f => f.RelatedProducts.First().Name).Query(term).Boost(5.0).Fuzziness(Fuzziness.EditDistance(1))),
                    q => q.MatchPhrase(m => m.Field("relatedProducts.name").Query(term).Boost(10.0)),
                    //q => q.MatchPhrase(m => m.Field(f => f.RelatedProducts.First().Name).Query(term).Boost(10.0)),
                    q => q.MatchPhrase(mp => mp.Field(f => f.CategoriesText).Query(term).Boost(6.0)),
                    q => q.Match(m => m.Field(f => f.CategoriesText).Query(term).Boost(1.5)),
                    q => q.Match(m => m.Field("features.featureName").Query(term).Boost(0.0)),
                    //q => q.Match(m => m.Field(f => f.Features.First().FeatureName).Query(term).Boost(0.0)),
                    q => q.Match(m => m.Field("features.value").Query(term).Boost(0.0)),
                    //q => q.Match(m => m.Field(f => f.Features.First().Value).Query(term).Boost(0.0)),
                    q => q.Match(m => m.Field(f => f.Tags).Query(term).Boost(10.0)),
                    q => q.Match(m => m.Field(f => f.MarketplaceSupplierName).Query(term).Boost(0.0)),
                    q => q.MatchPhrase(mp => mp.Field(f => f.Sku).Query(term).Boost(0.0)),
                    q => q.Match(m => m.Field(f => f.Sku).Query(term).Boost(0.0))
                 });
            }

            IEnumerable<ISearchFilter> enumerable2 = parameters.Filters.Where((ISearchFilter f) => f is ProductDocumentPropertyFilter);

            SearchDescriptor<ProductDocument> searchDescriptor = new SearchDescriptor<ProductDocument>()
                //.TypedKeys(true)
                .MatchAll()
                .Explain(true)
                .Profile(true)
                .Size(parameters.PageRequest.ItemsPerPage)
                .Query(q => q.Bool(b => b
                    .Should(queryShould)
                    .Must(mustQuery)
                    .MinimumShouldMatch(new MinimumShouldMatch(1))))
                .Sort(GetSortDescription(parameters.SortOption, parameters.Filters));


            searchDescriptor
                .Aggregations(a => a
                    .Sampler("sample", sa => sa.ShardSize(120)
                        .Aggregations(sw => sw
                            .Terms("brand", t => t
                                .Script(ss => ss.Source("def brand = doc['brand.keyword'].value; if (brand != null && !brand.isEmpty()) {return brand.toUpperCase();} else {return 'N/A';}"))
                                .Exclude("0")
                            )
                            .Terms("productOptionTypeDescription", t => t.Field(new Field("productOptionTypeDescription.keyword"))
                                .Aggregations(aa => aa.Terms("productOption",
                                    tt => tt.Field(new Field("productOption.keyword"))
                                        .Exclude(new List<string> { "Único", "UNICO", "único" })
                                ))
                            )
                            .Terms("starRating", t => t.Field(f => f.StarRating))
                            .Max("max_price", mp => mp.Field(f => f.Price))
                            .Min("min_price", mp => mp.Field(f => f.Price))
                            .Max("max_point", mp => mp.Field(f => f.Score))
                            .Min("min_point", mp => mp.Field(f => f.Score))
                            .Nested("features", n => n
                                .Path(p => p.Features)
                                .Aggregations(b => b
                                    .Terms("featuresNested", t => t.Field(new Field("features.featureName.keyword")).Size(120)
                                        .Aggregations(aa => aa
                                            .Terms("featuresName", tt => tt.Field(new Field("features.value.keyword")).Size(120))

                                        )
                                    )
                                )
                            )
                        )
                    )
                );


            var response = await _elasticClient.SearchAsync<ProductDocument>(searchDescriptor);
            if (response.ApiCall.HttpStatusCode != 200)
            {
                return await Task.FromResult(Enumerable.Empty<string>());
            }

            Console.WriteLine(response.Profile.Shards.FirstOrDefault().Searches.FirstOrDefault().Query.FirstOrDefault().Description);

            List<string> produtos = new List<string>();

            foreach (var document in response.Documents)
            {
                produtos.Add(document.Name);
            }

            return await Task.FromResult(produtos);
        }

        private static Func<SortDescriptor<ProductDocument>, IPromise<IList<ISort>>> GetSortDescription(ProductSortOption option, IEnumerable<ISearchFilter> filters)
        {
            if (filters.Any((ISearchFilter f) => f is SortScriptFilter) && option == ProductSortOption.Default)
            {
                SortScriptFilter filter3 = filters.First((ISearchFilter f) => f is SortScriptFilter) as SortScriptFilter;
                return (SortDescriptor<ProductDocument> s) => s.Script((ScriptSortDescriptor<ProductDocument> x) => x.Type(filter3.Type).Script((ScriptDescriptor t) => t.Source(filter3.Source).Lang(filter3.Lang))).Descending(SortSpecialField.Score).Descending((ProductDocument f) => f.SoldQuantity)
                    .Ascending((ProductDocument f) => f.Score)
                    .Ascending((ProductDocument f) => f.Price)
                    .Descending((ProductDocument f) => f.Available);
            }

            if (option == ProductSortOption.NameAz)
            {
                return (SortDescriptor<ProductDocument> s) => s.Ascending(new Field("name.keyword"));
            }

            if (option == ProductSortOption.NameZa)
            {
                return (SortDescriptor<ProductDocument> s) => s.Descending(new Field("name.keyword"));
            }

            if (option == ProductSortOption.PointLowToHigh)
            {
                return (SortDescriptor<ProductDocument> s) => s.Ascending((ProductDocument f) => f.Score);
            }

            if (option == ProductSortOption.PointHighToLow)
            {
                return (SortDescriptor<ProductDocument> s) => s.Descending((ProductDocument f) => f.Score);
            }

            if (option == ProductSortOption.PriceLowToHigh)
            {
                return (SortDescriptor<ProductDocument> s) => s.Ascending((ProductDocument f) => f.Price);
            }

            if (option == ProductSortOption.PriceHighToLow)
            {
                return (SortDescriptor<ProductDocument> s) => s.Descending((ProductDocument f) => f.Price);
            }

            if (option == ProductSortOption.StarRatingLowToHigh)
            {
                return (SortDescriptor<ProductDocument> s) => s.Ascending((ProductDocument f) => f.StarRating);
            }

            if (option == ProductSortOption.StarRatingHighToLow)
            {
                return (SortDescriptor<ProductDocument> s) => s.Descending((ProductDocument f) => f.StarRating);
            }

            if (option == ProductSortOption.MostSold)
            {
                return (SortDescriptor<ProductDocument> s) => s.Descending((ProductDocument f) => f.SoldQuantity);
            }

            if (option == ProductSortOption.BiggestPercentageDiscount)
            {
                return (SortDescriptor<ProductDocument> s) => s.Descending((ProductDocument f) => f.PercentageDiscount);
            }

            if (option == ProductSortOption.MostViewed)
            {
                return (SortDescriptor<ProductDocument> s) => s.Descending((ProductDocument f) => f.ViewsQuantity);
            }

            if (option == ProductSortOption.IdAsc)
            {
                return (SortDescriptor<ProductDocument> s) => s.Ascending(new Field("id.keyword"));
            }

            return (SortDescriptor<ProductDocument> s) => s.Descending(SortSpecialField.Score).Descending((ProductDocument f) => f.SoldQuantity).Ascending((ProductDocument f) => f.Score)
                .Ascending((ProductDocument f) => f.Price)
                .Descending((ProductDocument f) => f.Available);
        }

        private IEnumerable<Func<QueryContainerDescriptor<ProductDocument>, QueryContainer>> GetSearchMustFilters(IEnumerable<ISearchFilter> filters)
        {
            var mustFilter = new List<Func<QueryContainerDescriptor<ProductDocument>, QueryContainer>>();

            if (filters == null || !filters.Any())
            {
                return mustFilter;
            }

            foreach (var filter in filters)
            {
                if (filter is CampaignFilter)
                {
                    var campaignFilter = filter as CampaignFilter;
                    mustFilter.Add(q => q.Term(m => m.Field("campaignId.keyword").Value(campaignFilter.CampaignId)));

                    if (campaignFilter.OnlyProductWithStock)
                        mustFilter.Add(q => q.Term(t => t.Field(f => f.Available).Value(true)));

                    continue;
                }

                if (filter is PointRageFilter)
                {
                    var pointRangeFilter = filter as PointRageFilter;

                    var max = pointRangeFilter.Max > 0 && pointRangeFilter.Max > pointRangeFilter.Min
                        ? (double?)pointRangeFilter.Max
                        : null;

                    mustFilter.Add(q => q.Range(r => r.Field(f => f.SearchScore)
                    .GreaterThanOrEquals(pointRangeFilter.Min)
                    .LessThanOrEquals(max)));

                    continue;
                }

                if (filter is PropertyFilter<ProductDocument>)
                {
                    var propertyFilter = filter as PropertyFilter<ProductDocument>;

                    mustFilter.Add(q => q
                    .Term(t => t.Field(new Field(propertyFilter.Property)).Value(propertyFilter.Value)));
                }
            }

            return mustFilter;
        }


    }


}
