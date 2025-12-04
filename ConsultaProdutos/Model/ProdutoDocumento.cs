using System;
using System.Linq;
using System.Collections.Generic;

namespace ConsultaProdutos.Model
{
    public class ProductDocument
    {
        public ProductDocument()
        {
            RelatedProducts = new List<ProductDocument>();
            Features = new List<ProductFeature>();
            Categories = new List<ProductCategory>();
            MarketplaceCategories = new List<ProductCategory>();
            FornecedorAreaAtuacaoBuyBox = new List<ProductFornecedorAreaAtuacao>();
            BuyBoxOptions = new List<BuyBoxOption>();
            Documentos = new List<Documento>();
            Cda = new List<Cda>();
            VisibleOnSearch = true;
            BankSlipPaymentOptions = new List<BankSlipPaymentOption>();
            ProgressivePriceVariation = new List<ProgressivePriceVariation>();
            Metadata = new List<ProductMetadata>();
            ProductRestriction = new List<ProductRestriction>();
            MarketplaceCashbacks = new List<MarketplaceCashback>();
        }
        public string Id => FormatId(CampaignId, ProductId, Sku, MarketplaceSupplierProductId);
        public string CampaignId { get; set; }
        public int ProductId { get; set; }
        public int IdSegment { get; set; }
        public int MarketplaceProductId { get; set; }
        public int MarketplaceSupplierProductId { get; set; }
        public string Name { get; set; }
        public string ParentName { get; set; }
        public string ParentImageUrl { get; set; }
        public string Sku { get; set; }
        public int FinalProductId { get; set; }
        public string Description { get; set; }
        public string FullDescription { get; set; }
        public string ShortDescription { get; set; }
        public int MainCatalogueId { get; set; }
        public string MainCatalogueName { get; set; }
        public int Score { get; set; }
        public int SearchScore
        {
            get
            {
                if (!IsCalculated) return Score;
                if (CalculatedMin <= 0 && CalculatedMinimumValue <= 0) return Score;
                if (ProgressivePriceVariation != null && ProgressivePriceVariation.Any())
                {
                    var selectedPrice = ProgressivePriceVariation.FirstOrDefault(f => CalculatedMin >= f.From && CalculatedMin <= f.To);
                    if (selectedPrice == null) return Score * CalculatedMin;
                    return (int)selectedPrice.CostPerHectare * CalculatedMin;
                }
                if ((Score * CalculatedMin) < CalculatedMinimumValue) return CalculatedMinimumValue;
                return Score * CalculatedMin;
            }
        }
        public int ScoreBefore { get; set; }
        public double Price { get; set; }
        public double SearchPrice
        {
            get
            {
                if (!IsCalculated) return Price;
                if (CalculatedMin <= 0 && CalculatedMinimumValue <= 0) return Price;
                if (ProgressivePriceVariation != null && ProgressivePriceVariation.Any())
                {
                    var selectedPrice = ProgressivePriceVariation.FirstOrDefault(f => f.From >= CalculatedMin && f.To <= CalculatedMin);
                    if (selectedPrice == null) return Price * CalculatedMin;
                    return (double)selectedPrice.RegularPrice * CalculatedMin;
                }
                if ((Price * CalculatedMin) < CalculatedMinimumValue) return CalculatedMinimumValue;
                return Price * CalculatedMin;
            }
        }
        public double SellPriceBefore { get; set; }
        public double SellPriceBoleto { get; set; }
        public double SellPricePix { get; set; }
        public double CessionValue { get; set; }
        public double CessionShipmentValue { get; set; }
        public int MarketplaceSupplierId { get; set; }
        public string MarketplaceSupplierName { get; set; }
        public string MarketplaceSupplierImageUrl { get; set; }
        public string CategoriesText { get; set; }
        public bool Available { get; set; }
        public int StatusId { get; set; }
        public bool Enabled { get; set; }
        public string ImageUrl { get; set; }
        public string PicturesString { get; set; }
        public IList<string> Pictures { get; set; }
        public string VideosString { get; set; }
        public IList<string> Videos { get; set; }
        public DateTime IndexDate { get; set; }
        public int StarRating { get; set; }
        public float StarRatingFloat { get; set; }
        public int Ratings { get; set; }
        public int ManufacturerId { get; set; }
        public string ManufacturerName { get; set; }
        public string ManufacturerDocument { get; set; }
        public string Tags { get; set; }
        public string ProductType { get; set; }
        public string BillingType { get; set; }
        public int TypeLogistic { get; set; }
        public bool HideShippingTime { get; set; }
        public bool BoxDamaged { get; set; }
        public string QtdDescription { get; set; }
        public int StockQuantity { get; set; }
        public bool NotShowPrice { get; set; }
        public bool IsPromotion { get; set; }
        public bool IsFeatured { get; set; }
        public bool IsCalculated { get; set; }
        public int CalculatedMin { get; set; }
        public int CalculatedMinimumValue { get; set; }
        public int TipoCaracteristicaId { get; set; }
        public bool ShowProductVariable { get; set; }
        public string ServicoMetaData { get; set; }
        public bool NotShowServiceFields { get; set; }
        public bool ServicoExibirTermo { get; set; }
        public string ServicoTermo { get; set; }
        public string ServicoTermoHtml { get; set; }
        public double MultiplusConversionFactor { get; set; }
        public double PointConversionFactor { get; set; }
        public double PointProductFactor { get; set; }
        public bool IsProductPersonization { get; set; }
        public int ProductPersonizationLen { get; set; }
        public int ProductPersonizationDecimal { get; set; }
        public string ProductPersonizationTitle { get; set; }
        public string ProductPersonizationHint { get; set; }
        public bool RemoveQuestionsAnswers { get; set; }
        public bool HasInterstateTax { get; set; }
        public bool CalculaPontosParceiro { get; set; }
        public int? OrderLimitQtyByDay { get; set; }
        public int? OrderLimitQtyByMonth { get; set; }
        public int? OrderLimitByPeriodQty { get; set; }
        public int? OrderLimitByPeriodDays { get; set; }
        public bool IsAnnualPeriod { get; set; }
        public double MarketplaceBeforeSellPrice { get; set; }
        public double MarketplaceOriginalSellPrice { get; set; }
        public double MarketplaceOriginalSellPriceBankSlip { get; set; }
        public double MarketplaceOriginalSellPricePix { get; set; }
        public int MarketplaceProductTypeId { get; set; }
        public int SoldQuantity { get; set; }
        public int ViewsQuantity { get; set; }
        public bool ExibirPrecoApenasUsuarioLogado { get; set; }
        public int PercentageDiscount { get; set; }
        public IEnumerable<ProductCategory> Categories { get; set; }
        public IEnumerable<ProductCategory> MarketplaceCategories { get; set; }
        public IEnumerable<ProductFornecedorAreaAtuacao> FornecedorAreaAtuacaoBuyBox { get; set; }
        public IList<ProductFeature> Features { get; set; }
        public bool HasFeatures => Features != null && Features.Any();
        public string ProductOption { get; set; }
        public string ProductOptionType { get; set; }
        public string ProductOptionTypeDescription { get; set; }
        public int GroupProductId { get; set; }
        public IList<ProductDocument> RelatedProducts { get; set; }
        public bool HasRelatedProducts => RelatedProducts != null && RelatedProducts.Any();
        public string Brand { get; set; }
        public string Ean { get; set; }
        public IEnumerable<BuyBoxOption> BuyBoxOptions { get; set; }
        public IEnumerable<Documento> Documentos { get; set; }
        public bool VisibleOnSearch { get; set; }
        public IList<Cda> Cda { get; set; }
        public IList<BankSlipPaymentOption> BankSlipPaymentOptions { get; set; }
        public bool IsOnlyComboProduct { get; set; }
        public string UrlAlias { get; set; }
        public int TamanhoTipoId { get; set; }
        public string TamanhoDescricao { get; set; }
        public double TamanhoValor { get; set; }
        public int QuantidadeItensEmbalagem { get; set; }
        public string GroupProductPartnerSku { get; set; }
        public string Remarks { get; set; }
        public IList<ProgressivePriceVariation> ProgressivePriceVariation { get; set; }
        public static string FormatId(string campaignId, int productId, string sku, int marketplaceSupplierProductId)
        {
            var id = marketplaceSupplierProductId > 0
                ? string.Format("{0}-{1}-0-{2}", campaignId, productId, marketplaceSupplierProductId)
                : string.Format("{0}-{1}-{2}-0", campaignId, productId, sku);
            return id;
        }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string urlSEO { get; set; }
        public IList<ProductMetadata> Metadata { get; set; }
        public string Metatitle { get; set; }
        public string Metadescription { get; set; }
        public string Metakeywords { get; set; }
        public int MarcaId { get; set; }
        public int IndustriaId { get; set; }
        public bool CustomService { get; set; }
        public int QtdCustomService { get; set; }
        public bool ServicoPorPeriodo { get; set; }
        public DateTime? DataInicialServico { get; set; }
        public DateTime? DataFinalServico { get; set; }
        public bool IsBudget { get; set; }
        public CarrosselIndustria CarrosselIndustria { get; set; }
        public bool RequerMaioridade { get; set; }
        public IList<ProductRestriction> ProductRestriction { get; set; }
        public bool IsCustomizable { get; set; }
        public decimal Iva { get; set; }
        public string ProductPersonizationFieldType { get; set; }
        public int? QuantidadeExibicaoEstoqueRestante { get; set; }
        public bool? ExibirEstoqueRestanteMarketplace { get; set; }
        public int QuantidadeEstoque { get; set; }
        public int? QuantidadeEstoqueFuturo { get; set; }
        public IList<MarketplaceCashback> MarketplaceCashbacks { get; set; }
        public IList<int> IdsSegmentAssociates { get; set; }
    }

    public class ProductCategory
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int SegmentId { get; set; }
        public int Position { get; set; }
        public string ExternalId { get; set; }
    }

    public class ProductFeature
    {
        public int FeatureId { get; set; }
        public string FeatureName { get; set; }
        public string Value { get; set; }
        public int TypeId { get; set; }
        public string TypeName { get; set; }
        public string Description { get; set; }
        public bool EnableSelectOption { get; set; }
        public string ValueTypeText { get; set; }
        public int FeatureOder { get; set; }
        public int ValueOrder { get; set; }
        public ProductFeatureValueType ValueType { get; set; }
    }

    public class ProductMetadata
    {
        public string Key { get; set; }
        public string Value { get; set; }
        public bool Visible { get; set; }
    }

    public class ProductRestriction
    {
        public int Id { get; set; }
        public int GroupId { get; set; }
        public int ProductId { get; set; }
        public string SKU { get; set; }
        public int LimitPerParticipant { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class BuyBoxOption
    {
        public int ProductId { get; set; }
        public int MarketplaceProductId { get; set; }
        public int MarketplaceSupplierProductId { get; set; }
        public string Ean { get; set; }
        public int PontosAGanhar { get; set; }
        public bool Available { get; set; }
        public int QuantidadeEstoque { get; set; }
        public int QuantidadeEstoqueFuturo { get; set; }
        public int StatusId { get; set; }
        public bool Enabled { get; set; }
        public IEnumerable<ProductFornecedorAreaAtuacao> FornecedorAreaAtuacao { get; set; }
        public Seller Seller { get; set; }
        public Pricing DefaultPricing { get; set; }
        public IList<SegmentPricing> SegmentPricing { get; set; }
        public IList<PickupLocation> PickupLocations { get; set; }
        public decimal OrderValueForFreeShipping { get; set; }
    }

    public class Documento
    {
        public int Id { get; set; }
        public int DocumentEntityTypeId { get; set; }
        public string DocumentEntityId { get; set; }
        public int DocumentTypeId { get; set; }
        public string DocumentTypeDescription { get; set; }
        public string FileName { get; set; }
        public bool IsActive { get; set; }
        public string UserLogin { get; set; }
        public DateTime UpdateDate { get; set; }
        public string Imagem { get; set; }
        public string NomeDocumento { get; set; }
    }

    public class Cda
    {
        public int Id { get; set; }
        public int? PreRegistroId { get; set; }
        public int? FornecedorId { get; set; }
        public string EstadoId { get; set; }
        public string RegistroIndividual { get; set; }
    }

    public class ProgressivePriceVariation
    {
        public int Id { get; set; }
        public string CampaignId { get; set; }
        public int ProductId { get; set; }
        public double CostPerHectare { get; set; }
        public double RegularPrice { get; set; }
        public int From { get; set; }
        public int To { get; set; }
    }

    public class MarketplaceCashback
    {
        public int FornecedorProdutoId { get; set; }
        public string Origem { get; set; }
        public int Ordem { get; set; }
        public int CashbackConfiguracaoId { get; set; }
        public decimal CashbackValor { get; set; }
        public decimal CashbackPorcentagem { get; set; }
        public DateTime DataAtualizacao { get; set; }
    }

    public class ProductFornecedorAreaAtuacao
    {
        public int Id { get; set; }
        public int FornecedorId { get; set; }
        public string BandeiraId { get; set; }
        public int IdIBGE { get; set; }
        public bool FornecedorProdutoHabilitado { get; set; }
        public bool TodosOsMunicipios { get; set; }
    }

    public class BankSlipPaymentOption
    {
        public int Days { get; set; }
        public double Value { get; set; }
        public double Interest { get; set; }
    }

    public class CarrosselIndustria
    {
        public int Id { get; set; }
        public int IndustriaId { get; set; }
        public int Ordem { get; set; }
    }

    public class Seller
    {
        public string DocumentType { get; set; }
        public string Document { get; set; }
        public ICollection<SellerDocumentDto> Documents { get; set; }
    }

    public class SellerDocumentDto
    {
        public int Id { get; set; }
        public string DocumentType { get; set; }
        public string Document { get; set; }
    }

    public class Pricing
    {
        public double Price { get; set; }
        public double SellPrice { get; set; }
        public double SellPriceBoleto { get; set; }
        public double SellPricePix { get; set; }
    }

    public class SegmentPricing
    {
        public int SegmentId { get; set; }
        public double Price { get; set; }
    }

    public class PickupLocation
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
    }

    public enum ProductFeatureValueType
    {
        Text,
        Number,
        Boolean,
        Date
    }
}