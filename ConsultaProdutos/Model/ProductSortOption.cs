namespace ConsultaProdutos.Model
{
    public class ProductSortOption : Enumeration
    {
        private sealed class DefaultSortOption : ProductSortOption
        {
            public DefaultSortOption()
                : base(0, "Default")
            {
            }
        }

        private sealed class NameAZSortOption : ProductSortOption
        {
            public NameAZSortOption()
                : base(1, "Name A-Z")
            {
            }
        }

        private sealed class NameZASortOption : ProductSortOption
        {
            public NameZASortOption()
                : base(2, "Name Z-A")
            {
            }
        }

        private sealed class PriceLowToHighSortOption : ProductSortOption
        {
            public PriceLowToHighSortOption()
                : base(3, "Price low to high")
            {
            }
        }

        private sealed class PriceHighToLowSortOption : ProductSortOption
        {
            public PriceHighToLowSortOption()
                : base(4, "Price hi to low")
            {
            }
        }

        private sealed class PointLowToHighSortOption : ProductSortOption
        {
            public PointLowToHighSortOption()
                : base(5, "Point Low to High")
            {
            }
        }

        private sealed class PointHighToLowSortOption : ProductSortOption
        {
            public PointHighToLowSortOption()
                : base(6, "Point High to Low")
            {
            }
        }

        //
        // Summary:
        //     Avaliação - Menor para Maior.
        private sealed class StarRatingLowToHighSortOption : ProductSortOption
        {
            public StarRatingLowToHighSortOption()
                : base(7, "Star rating Low to High")
            {
            }
        }

        //
        // Summary:
        //     Avaliação - Menor para Maior
        private sealed class StarRatingHighToLowSortOption : ProductSortOption
        {
            public StarRatingHighToLowSortOption()
                : base(8, "Star rating Low to High")
            {
            }
        }

        //
        // Summary:
        //     Ordenação por produtos mais vendidos.
        private sealed class MostSoldSortOption : ProductSortOption
        {
            public MostSoldSortOption()
                : base(9, "Most sold products")
            {
            }
        }

        //
        // Summary:
        //     Ordenação por maior desconto.
        private sealed class BiggestPercentageDiscountSortOption : ProductSortOption
        {
            public BiggestPercentageDiscountSortOption()
                : base(10, "Biggest  percentage discount")
            {
            }
        }

        //
        // Summary:
        //     Ordenação por produtos mais visualizados.
        private sealed class MostViewedSortOption : ProductSortOption
        {
            public MostViewedSortOption()
                : base(11, "Most viewed products")
            {
            }
        }

        //
        // Summary:
        //     Ordenação por id crescente
        private sealed class IdAscSortOption : ProductSortOption
        {
            public IdAscSortOption()
                : base(12, "Id Asc")
            {
            }
        }

        //
        // Summary:
        //     Opção de ordenação padrão.
        public static readonly ProductSortOption Default = new DefaultSortOption();

        //
        // Summary:
        //     Ordenação por nome crescente
        public static readonly ProductSortOption NameAz = new NameAZSortOption();

        //
        // Summary:
        //     Ordenação por nome descrescente.
        public static readonly ProductSortOption NameZa = new NameZASortOption();

        //
        // Summary:
        //     Ordenação por preço crescente.
        public static readonly ProductSortOption PriceLowToHigh = new PriceLowToHighSortOption();

        //
        // Summary:
        //     Ordenação por preço descrescente.
        public static readonly ProductSortOption PriceHighToLow = new PriceHighToLowSortOption();

        //
        // Summary:
        //     Ordenação por pontos crescente.
        public static readonly ProductSortOption PointLowToHigh = new PointLowToHighSortOption();

        //
        // Summary:
        //     Ordenação por pontos decrescente.
        public static readonly ProductSortOption PointHighToLow = new PointHighToLowSortOption();

        //
        // Summary:
        //     Ordenação através das estrelas de avaliação crescente.
        public static readonly ProductSortOption StarRatingLowToHigh = new StarRatingLowToHighSortOption();

        //
        // Summary:
        //     Ordenação através das estrelas de avaliação descrescente.
        public static readonly ProductSortOption StarRatingHighToLow = new StarRatingLowToHighSortOption();

        //
        // Summary:
        //     Ordenação através da quantidade de venda de um produto.
        public static readonly ProductSortOption MostSold = new MostSoldSortOption();

        //
        // Summary:
        //     Ordenação através do valor de desconto do produto.
        public static readonly ProductSortOption BiggestPercentageDiscount = new BiggestPercentageDiscountSortOption();

        //
        // Summary:
        //     Ordenação através da quantidade de visualização de um produto.
        public static readonly ProductSortOption MostViewed = new MostViewedSortOption();

        //
        // Summary:
        //     Ordenação por id crescente
        public static readonly ProductSortOption IdAsc = new IdAscSortOption();

        //
        // Summary:
        //     Método construtor
        //
        // Parameters:
        //   id:
        //
        //   name:
        public ProductSortOption(int id, string name)
            : base(id, name)
        {
        }

        //
        // Summary:
        //     Retorna todos os tipos de ordenação de produtos.
        public IEnumerable<ProductSortOption> GetAll()
        {
            return Enumeration.GetAll<ProductSortOption>();
        }
    }
}
