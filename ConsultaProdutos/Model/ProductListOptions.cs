using ConsultaProdutos.Repository;
using System.Text;

namespace ConsultaProdutos.Model
{
    public class ProductListOptions
    {
        /// <summary>
        /// Cria uma nova instância da classe OpcoesListaProdutos.
        /// </summary>
        public ProductListOptions()
        {
            Filters = new List<ProductFilter>();
            FeatureFilters = new Dictionary<int, string>();
            OptionalFeatureFilters = new List<int>();
            MarketplaceSupplierCategoryList = new List<int>();
        }

        /// <summary>
        /// Dados da busca.
        /// </summary>
        public string Search { get; set; }

        /// <summary>
        /// Ordem em que os produtos devem ser listados.
        /// </summary>
        public ProductSortOrder SortOrder { get; set; }

        /// <summary>
        /// Lista de filtros que devem ser aplicados.
        /// </summary>
        public IList<ProductFilter> Filters { get; set; }

        /// <summary>
        /// Filtros de características.
        /// Este dicionário contém o id das características x valores selecionados no filtro.
        /// </summary>
        public IDictionary<int, string> FeatureFilters { get; set; }

        /// <summary>
        /// Indica se um feature filter é opcional na pesquisa (se o produto não tiver a característica ele será listado, se tiver, será listado apenas se o valor selecionado bater).
        /// </summary>
        public IList<int> OptionalFeatureFilters { get; set; }

        /// <summary>
        /// Filtros de características.
        /// Este dicionário contém o id das características x valores selecionados no filtro.
        /// </summary>
        public IDictionary<string, string> FeatureFiltersOferta { get; set; }

        /// <summary>
        /// Id do produto Selecionado (Oferta - BRCAF)
        /// </summary>
        public int ProductFilterOfertaSelected { get; set; }

        /// <summary>
        /// Id do tipo de característica utilizado para montar o filtro de características.
        /// </summary>
        public int? FeatureFilterType { get; set; }

        /// <summary>
        /// Código da categoria do fornecedor.
        /// </summary>
        public int? MarketplaceSupplierCategoryId { get; set; }

        /// <summary>
        /// Lista com os ids das categorias das lojas do markeptlace.
        /// </summary>
        public IEnumerable<int> MarketplaceSupplierCategoryList { get; set; }

        /// <summary>
        /// Código do fornecedor do marketplace.
        /// </summary>
        public int? MarketplaceSupplierId { get; set; }

        /// <summary>
        /// Flag que indica que houve uma busca.
        /// </summary>
        public bool HasSearchOption { get; set; }

        /// <summary>
        /// Boost para os produtos internos (Próprios produtos).
        /// </summary>
        public bool BoostOwnProducts { get; set; }

        /// <summary>
        /// Id do fabricante / empresa prestadora de serviço.
        /// </summary>
        public int ManufacturerId { get; set; }

        /// <summary>
        /// Ignora a verificação padrão do filtro de preços/pontos.
        /// </summary>
        public bool IgnoreDefaultPriceFilter { get; set; }


        #region Overrides

        /// <summary>
        ///  Retorna a string que representa este objeto.
        /// </summary>
        public override string ToString()
        {
            var text = new StringBuilder();

            text.Append($"[Search:{Search};SortOrder{SortOrder};Filters=[");
            int cnt = 0;
            foreach (var filter in Filters)
            {
                if (cnt > 0) text.Append(";");
                text.Append(filter.ToString());
            }
            text.Append("]]");

            return text.ToString();
        }

        #endregion
    }

    public enum ProductSortOrder
    {

        /// <summary>
        /// Padrão.
        /// </summary>
        Default,

        /// <summary>
        /// Menor para o maior preço.
        /// </summary>
        PriceLowToHigh,

        /// <summary>
        /// Maior para o menor preço.
        /// </summary>
        PriceHighToLow,

        // Ordem Alfabetica.
        NameAZ,

        /// <summary>
        /// Orderm Alfabetica decrescente.
        /// </summary>
        NameZA,

        /// <summary>
        /// Menor para o maior Estrela.
        /// </summary>
        StarLowToHigh,

        /// <summary>
        /// Maior para o menor Estrela.
        /// </summary>
        StarHighToLow,

        /// <summary>
        /// Ordena através do volume de vendas dos produtos.
        /// </summary>
        MostSold,

        /// <summary>
        /// Maior desconto.
        /// </summary>
        MaiorDesconto,

    }

    public class SelectListGroup
    {
        //
        // Summary:
        //     Gets or sets a value that indicates whether this System.Web.Mvc.SelectListGroup
        //     is disabled.
        public bool Disabled { get; set; }

        //
        // Summary:
        //     Represents the value of the optgroup's label.
        public string Name { get; set; }

        public SelectListGroup()
        {
        }
    }

    public class SelectListItem
    {
        //
        // Summary:
        //     Gets or sets a value that indicates whether this System.Web.Mvc.SelectListItem
        //     is disabled.
        public bool Disabled { get; set; }

        //
        // Summary:
        //     Represents the optgroup HTML element this item is wrapped into. In a select list,
        //     multiple groups with the same name are supported. They are compared with reference
        //     equality.
        public SelectListGroup Group { get; set; }

        //
        // Summary:
        //     Gets or sets a value that indicates whether this System.Web.Mvc.SelectListItem
        //     is selected.
        //
        // Returns:
        //     true if the item is selected; otherwise, false.
        public bool Selected { get; set; }

        //
        // Summary:
        //     Gets or sets the text of the selected item.
        //
        // Returns:
        //     The text.
        public string Text { get; set; }

        //
        // Summary:
        //     Gets or sets the value of the selected item.
        //
        // Returns:
        //     The value.
        public string Value { get; set; }

        //
        // Summary:
        //     Initializes a new instance of the System.Web.Mvc.SelectListItem class.
        public SelectListItem()
        {
        }
    }
}
