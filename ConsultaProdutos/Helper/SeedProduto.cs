using ConsultaProdutos.Model;
using ConsultaProdutos.Repository;
using System.Text.Json;

namespace ConsultaProdutos.Helper
{
    public static class SeedProduto
    {
        public static async Task SeedAsync(IProdutoRepository repository)
        {
            string jsonContent = await File.ReadAllTextAsync("./Helper/products.json");

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            List<ProductDocument> produtos = JsonSerializer.Deserialize<List<ProductDocument>>(jsonContent, options);

            //var produtos = new List<ProductDocument>
            //{
            //    new ProductDocument
            //    {
            //        IdSegment = 0,
            //        CampaignId = "CAMP2024",
            //        ProductId = 30994,
            //        Name = "Calça Handbook Pantacourt Feminina - Tam: M",
            //        ParentName = "Calça Handbook Pantacourt Feminina",
            //        Sku = "G15-1216-006-03",
            //        FinalProductId = 0,
            //        FullDescription = "<b>Nome: </b>Calça Handbook Pantacourt Feminina<br><b>Gênero:</b> Feminino<br><b>Dimensões Aproximadas: </b>Modelo Veste P -Cintura: 60 cm,  Comprimento: 84 cm<br><br><b>Garantia do Fabricante: </b>Contra defeito de fabricação<br><b>Origem:</b> Nacional",
            //        MainCatalogueId = 4653,
            //        MainCatalogueName = "Calças e Roupas.",
            //        Score = 6858,
            //        ScoreBefore = 0,
            //        Price = 0,
            //        SellPriceBefore = 0,
            //        SellPriceBoleto = 0,
            //        SellPricePix = 0,
            //        CessionValue = 0,
            //        CessionShipmentValue = 0,
            //        MarketplaceProductId = 5468531,
            //        MarketplaceSupplierProductId = 5441529,
            //        MarketplaceSupplierId = 10,
            //        MarketplaceSupplierName = "Netshoes",
            //        MarketplaceSupplierImageUrl = "https://s3.amazonaws.com/satelital-resources/categories/19954.png",
            //        CategoriesText = "Calças Roupas ",
            //        Available = true,
                    
            //        ImageUrl = "https://static.netshoes.com.br/produtos/06/G15-1216-006/G15-1216-006_zoom1.jpg",
            //        Pictures = new List<string>
            //        {
            //            "https://static.netshoes.com.br/produtos/06/G15-1216-006/G15-1216-006_zoom1.jpg"
            //        },
            //        IndexDate = DateTime.Parse("2025-11-28T22:28:26.9352584-03:00"),
            //        StarRating = 0,
            //        StarRatingFloat = 0,
            //        Ratings = 0,
            //        ManufacturerId = 0,
            //        ManufacturerName = "Handbook",
            //        ProductType = "M",
            //        TypeLogistic = 0,
            //        HideShippingTime = false,
            //        BoxDamaged = false,
            //        StockQuantity = 1,
            //        NotShowPrice = false,
            //        IsPromotion = false,
            //        IsFeatured = false,
            //        IsCalculated = false,
            //        CalculatedMin = 0,
            //        CalculatedMinimumValue = 0,
            //        TipoCaracteristicaId = 0,
            //        ShowProductVariable = false,
            //        NotShowServiceFields = false,
            //        ServicoExibirTermo = false,
            //        MultiplusConversionFactor = 0,
            //        PointConversionFactor = 0,
            //        PointProductFactor = 0,
            //        IsProductPersonization = false,
            //        ProductPersonizationLen = 0,
            //        ProductPersonizationDecimal = 0,
            //        RemoveQuestionsAnswers = false,
            //        HasInterstateTax = false,
            //        CalculaPontosParceiro = false,
            //        OrderLimitQtyByDay = 0,
            //        OrderLimitByPeriodQty = 0,
            //        OrderLimitByPeriodDays = 0,
            //        IsAnnualPeriod = false,
            //        MarketplaceBeforeSellPrice = 0,
            //        MarketplaceOriginalSellPrice = 78.94,
            //        MarketplaceOriginalSellPriceBankSlip = 0,
            //        MarketplaceOriginalSellPricePix = 0,
            //        MarketplaceProductTypeId = 0,
            //        SoldQuantity = 0,
            //        ViewsQuantity = 0,
            //        ExibirPrecoApenasUsuarioLogado = false,
            //        PercentageDiscount = 0,
            //        Categories = new List<ProductCategory>(),
            //        MarketplaceCategories = new List<ProductCategory>
            //        {
            //            new ProductCategory { Id = 6967, Name = "Roupas", SegmentId = 0, Position = 0, ExternalId = "3737" },
            //            new ProductCategory { Id = 7092, Name = "Calças", SegmentId = 0, Position = 0, ExternalId = "40" }
            //        },
            //        FornecedorAreaAtuacaoBuyBox = new List<ProductFornecedorAreaAtuacao>(),
            //        Features = new List<ProductFeature>
            //        {
            //            new ProductFeature { FeatureId = 627526908, FeatureName = "Cor", Value = "Preto", TypeId = 0, EnableSelectOption = false, FeatureOder = 0, ValueOrder = 0, ValueType = ProductFeatureValueType.Text },
            //            new ProductFeature { FeatureId = 627526907, FeatureName = "Dimensões Aproximadas", Value = "Modelo Veste P -Cintura: 60 cm,  Comprimento: 84 cm", TypeId = 0, EnableSelectOption = false, FeatureOder = 0, ValueOrder = 0, ValueType = ProductFeatureValueType.Text },
            //            new ProductFeature { FeatureId = 627526906, FeatureName = "Garantia do Fabricante", Value = "Contra defeito de fabricação", TypeId = 0, EnableSelectOption = false, FeatureOder = 0, ValueOrder = 0, ValueType = ProductFeatureValueType.Text },
            //            new ProductFeature { FeatureId = 627526909, FeatureName = "Tamanho", Value = "M", TypeId = 0, EnableSelectOption = false, FeatureOder = 0, ValueOrder = 0, ValueType = ProductFeatureValueType.Text }
            //        },
            //        ProductOption = "M",
            //        ProductOptionType = "O",
            //        ProductOptionTypeDescription = "Tamanho",
            //        GroupProductId = 5468527,
            //        RelatedProducts = new List<ProductDocument>
            //        {
            //            new ProductDocument
            //            {
            //                IdSegment = 0,
            //                CampaignId = "CAMP2024",
            //                ProductId = 30994,
            //                Name = "Calça Handbook Pantacourt Feminina - Tam: M",
            //                Sku = "G15-1216-006-03",
            //                FinalProductId = 0,
            //                FullDescription = "<b>Nome: </b>Calça Handbook Pantacourt Feminina<br><b>Gênero:</b> Feminino<br><b>Dimensões Aproximadas: </b>Modelo Veste P -Cintura: 60 cm,  Comprimento: 84 cm<br><br><b>Garantia do Fabricante: </b>Contra defeito de fabricação<br><b>Origem:</b> Nacional",
            //                MainCatalogueId = 4653,
            //                MainCatalogueName = "Havanna.",
            //                Score = 6858,
            //                ScoreBefore = 0,
            //                Price = 78.94,
            //                SellPriceBefore = 0,
            //                SellPriceBoleto = 0,
            //                SellPricePix = 0,
            //                CessionValue = 0,
            //                CessionShipmentValue = 0,
            //                MarketplaceProductId = 5468531,
            //                MarketplaceSupplierProductId = 5441529,
            //                MarketplaceSupplierId = 10,
            //                MarketplaceSupplierName = "Netshoes",
            //                MarketplaceSupplierImageUrl = "https://s3.amazonaws.com/satelital-resources/categories/19954.png",
            //                CategoriesText = "Calças Roupas ",
            //                Available = true,
            //                StatusId = 1,
            //                Enabled = true,
            //                ImageUrl = "https://static.netshoes.com.br/produtos/06/G15-1216-006/G15-1216-006_zoom1.jpg",
            //                IndexDate = DateTime.MinValue,
            //                StarRating = 0,
            //                StarRatingFloat = 0,
            //                Ratings = 0,
            //                ManufacturerId = 0,
            //                ManufacturerName = "Handbook",
            //                ProductType = "M",
            //                TypeLogistic = 0,
            //                HideShippingTime = false,
            //                BoxDamaged = false,
            //                StockQuantity = 1,
            //                NotShowPrice = false,
            //                IsPromotion = false,
            //                IsFeatured = false,
            //                IsCalculated = false,
            //                CalculatedMin = 0,
            //                CalculatedMinimumValue = 0,
            //                TipoCaracteristicaId = 0,
            //                ShowProductVariable = false,
            //                NotShowServiceFields = false,
            //                ServicoExibirTermo = false,
            //                MultiplusConversionFactor = 0,
            //                PointConversionFactor = 0,
            //                PointProductFactor = 0,
            //                IsProductPersonization = false,
            //                ProductPersonizationLen = 0,
            //                ProductPersonizationDecimal = 0,
            //                RemoveQuestionsAnswers = false,
            //                HasInterstateTax = false,
            //                CalculaPontosParceiro = false,
            //                OrderLimitQtyByDay = 0,
            //                OrderLimitByPeriodQty = 0,
            //                OrderLimitByPeriodDays = 0,
            //                IsAnnualPeriod = false,
            //                MarketplaceBeforeSellPrice = 0,
            //                MarketplaceOriginalSellPrice = 78.94,
            //                MarketplaceOriginalSellPriceBankSlip = 0,
            //                MarketplaceOriginalSellPricePix = 0,
            //                MarketplaceProductTypeId = 0,
            //                SoldQuantity = 0,
            //                ViewsQuantity = 0,
            //                ExibirPrecoApenasUsuarioLogado = false,
            //                PercentageDiscount = 0,
            //                Categories = new List<ProductCategory>(),
            //                MarketplaceCategories = new List<ProductCategory>(),
            //                FornecedorAreaAtuacaoBuyBox = new List<ProductFornecedorAreaAtuacao>(),
            //                Features = new List<ProductFeature>
            //                {
            //                    new ProductFeature { FeatureId = 627526908, FeatureName = "Cor", Value = "Preto", TypeId = 0, EnableSelectOption = false, FeatureOder = 0, ValueOrder = 0, ValueType = ProductFeatureValueType.Text },
            //                    new ProductFeature { FeatureId = 627526907, FeatureName = "Dimensões Aproximadas", Value = "Modelo Veste P -Cintura: 60 cm,  Comprimento: 84 cm", TypeId = 0, EnableSelectOption = false, FeatureOder = 0, ValueOrder = 0, ValueType = ProductFeatureValueType.Text },
            //                    new ProductFeature { FeatureId = 627526906, FeatureName = "Garantia do Fabricante", Value = "Contra defeito de fabricação", TypeId = 0, EnableSelectOption = false, FeatureOder = 0, ValueOrder = 0, ValueType = ProductFeatureValueType.Text },
            //                    new ProductFeature { FeatureId = 627526909, FeatureName = "Tamanho", Value = "M", TypeId = 0, EnableSelectOption = false, FeatureOder = 0, ValueOrder = 0, ValueType = ProductFeatureValueType.Text }
            //                },
            //                ProductOption = "M",
            //                ProductOptionType = "O",
            //                ProductOptionTypeDescription = "Tamanho",
            //                GroupProductId = 5468527,
            //                RelatedProducts = new List<ProductDocument>(),
            //                Brand = "Handbook",
            //                Ean = "7899993341602",
            //                BuyBoxOptions = new List<BuyBoxOption>(),
            //                Documentos = new List<Documento>(),
            //                Cda = new List<Cda>(),
            //                BankSlipPaymentOptions = new List<BankSlipPaymentOption>(),
            //                IsOnlyComboProduct = false,
            //                TamanhoTipoId = 0,
            //                TamanhoValor = 0,
            //                QuantidadeItensEmbalagem = 0,
            //                ProgressivePriceVariation = new List<ProgressivePriceVariation>(),
            //                SupplierId = 0,
            //                Metadata = new List<ProductMetadata>
            //                {
            //                    new ProductMetadata { Key = "CodigoProdutoAvo", Value = "G15-1216", Visible = false },
            //                    new ProductMetadata { Key = "CodigoProdutoPai", Value = "G15-1216-006", Visible = false },
            //                    new ProductMetadata { Key = "CodigoProduto", Value = "G15-1216-006-03", Visible = false },
            //                    new ProductMetadata { Key = "CodigoTipoProduto", Value = "40", Visible = false },
            //                    new ProductMetadata { Key = "DescricaoTipoProduto", Value = "Calças", Visible = false },
            //                    new ProductMetadata { Key = "Cor", Value = "Preto", Visible = false },
            //                    new ProductMetadata { Key = "Tamanho", Value = "M", Visible = false },
            //                    new ProductMetadata { Key = "CodigoMarca", Value = "2762338", Visible = false },
            //                    new ProductMetadata { Key = "DescricaoMarca", Value = "Handbook                                          ", Visible = false }
            //                },
            //                MarcaId = 0,
            //                IndustriaId = 0,
            //                CustomService = false,
            //                QtdCustomService = 0,
            //                ServicoPorPeriodo = false,
            //                RequerMaioridade = false,
            //                ProductRestriction = new List<ProductRestriction>(),
            //                IsCustomizable = false,
            //                Iva = 0,
            //                QuantidadeExibicaoEstoqueRestante = 0,
            //                ExibirEstoqueRestanteMarketplace = false,
            //                QuantidadeEstoque = 0,
            //                MarketplaceCashbacks = new List<MarketplaceCashback>(),
            //                IsBudget = false
            //            }
            //        },
            //        Brand = "Handbook",
            //        Ean = "7899993341602",
            //        BuyBoxOptions = new List<BuyBoxOption>(),
            //        Documentos = new List<Documento>(),
            //        VisibleOnSearch = true,
            //        Cda = new List<Cda>(),
            //        BankSlipPaymentOptions = new List<BankSlipPaymentOption>(),
            //        IsOnlyComboProduct = false,
            //        TamanhoTipoId = 0,
            //        TamanhoValor = 0,
            //        QuantidadeItensEmbalagem = 0,
            //        ProgressivePriceVariation = new List<ProgressivePriceVariation>(),
            //        SupplierId = 0,
            //        Metadata = new List<ProductMetadata>
            //        {
            //            new ProductMetadata { Key = "CodigoProdutoAvo", Value = "G15-1216", Visible = false },
            //            new ProductMetadata { Key = "CodigoProdutoPai", Value = "G15-1216-006", Visible = false },
            //            new ProductMetadata { Key = "CodigoProduto", Value = "G15-1216-006-03", Visible = false },
            //            new ProductMetadata { Key = "CodigoTipoProduto", Value = "40", Visible = false },
            //            new ProductMetadata { Key = "DescricaoTipoProduto", Value = "Calças", Visible = false },
            //            new ProductMetadata { Key = "Cor", Value = "Preto", Visible = false },
            //            new ProductMetadata { Key = "Tamanho", Value = "M", Visible = false },
            //            new ProductMetadata { Key = "CodigoMarca", Value = "2762338", Visible = false },
            //            new ProductMetadata { Key = "DescricaoMarca", Value = "Handbook                                          ", Visible = false }
            //        },
            //        MarcaId = 0,
            //        IndustriaId = 0,
            //        CustomService = false,
            //        QtdCustomService = 0,
            //        ServicoPorPeriodo = false,
            //        RequerMaioridade = false,
            //        ProductRestriction = new List<ProductRestriction>(),
            //        IsCustomizable = false,
            //        Iva = 0,
            //        QuantidadeExibicaoEstoqueRestante = 0,
            //        ExibirEstoqueRestanteMarketplace = false,
            //        QuantidadeEstoque = 0,
            //        MarketplaceCashbacks = new List<MarketplaceCashback>(),
            //        IsBudget = false
            //    }
            //};

            foreach (var produto in produtos)
            {
                if (string.IsNullOrWhiteSpace(produto.Name))
                    produto.Name = "Produto sem nome";

                // Garante que todos os RelatedProducts também tenham Name preenchido
                if (produto.RelatedProducts != null)
                {
                    foreach (var rel in produto.RelatedProducts)
                    {
                        if (string.IsNullOrWhiteSpace(rel.Name))
                            rel.Name = "Produto relacionado sem nome";
                    }
                }

                produto.StatusId = 1;
                produto.Enabled = true;
                produto.VisibleOnSearch = true;
                produto.Available = true;

                await repository.CreateAsync(produto);
            }
        }
    }
}
