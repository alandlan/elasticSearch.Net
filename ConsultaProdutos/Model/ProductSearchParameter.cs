using ConsultaProdutos.Repository;

namespace ConsultaProdutos.Model
{
    public sealed class ProductSearchParameter
    {
        //
        // Summary:
        //     Objeto de paginação PRW.Model.Parameters.ProductSearchParameter.PageRequest
        public PageRequest PageRequest { get; private set; }

        //
        // Summary:
        //     Texto de busca.
        public string Term { get; private set; }

        //
        // Summary:
        //     Id da campanha.
        public string CampaignId { get; private set; }

        //
        // Summary:
        //     Filtros de busca.
        public IEnumerable<ISearchFilter> Filters { get; private set; }

        //
        // Summary:
        //     Opção de ordenação.
        public ProductSortOption SortOption { get; private set; }

        //
        // Summary:
        //     Método construtor.
        //
        // Parameters:
        //   pageRequest:
        //     Objeto de paginação da página.
        //
        //   term:
        //     Texto com os termos de busca.
        //
        //   filters:
        //     Lista com os filtros de busca.
        //
        //   sortOption:
        //     Opção de ordenação dos produtos.
        //
        //   campaignId:
        //     Id da campanha.
        public ProductSearchParameter(PageRequest pageRequest, string term, IEnumerable<ISearchFilter> filters, ProductSortOption sortOption, string campaignId = "")
        {
            PageRequest = pageRequest;
            Term = term;
            Filters = filters;
            SortOption = sortOption ?? ProductSortOption.Default;
            CampaignId = campaignId;
        }
    }
}
