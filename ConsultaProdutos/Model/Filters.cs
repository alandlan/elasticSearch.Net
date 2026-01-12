using ConsultaProdutos.Repository;
using System.Linq.Expressions;
using System.Reflection;

namespace ConsultaProdutos.Model
{
    public interface IProductFilter
    {
        /// <summary>
        /// List with resolution IDs to be displayed.
        /// </summary>
        IList<string> IdList { get; set; }
    }

    public interface ISearchFilter
    {

    }
    public class ProductFilter : IProductFilter
    {
        /// <summary>
        /// List with resolution IDs to be displayed.
        /// </summary>
        public IList<string> IdList { get; set; }
    }

    public sealed class CampaignFilter : ISearchFilter
    {
        //
        // Summary:
        //     Id da campanha.
        public string CampaignId { get; private set; }

        //
        // Summary:
        //     Sombente produtos com estoque.
        public bool OnlyProductWithStock { get; private set; }

        //
        // Summary:
        //     Inclui a regra de ExibirProduto na consulta
        public bool ProdutoSemEstoqueOuServicoForaPeriodo { get; private set; }

        //
        // Summary:
        //     Método construtor.
        public CampaignFilter(string campaignId, bool onlyProductWithStock, bool produtoSemEstoqueOuServicoForaPeriodo = true)
        {
            CampaignId = campaignId;
            OnlyProductWithStock = onlyProductWithStock;
            ProdutoSemEstoqueOuServicoForaPeriodo = produtoSemEstoqueOuServicoForaPeriodo;
        }
    }

    public class PropertyFilter<T> : ISearchFilter where T : class
    {
        //
        // Summary:
        //     Propriedade selecionada do objeto
        public PropertyInfo Property { get; private set; }

        //
        // Summary:
        //     Valor da propriedade para filtro.
        public object Value { get; private set; }

        public PropertyFilter<T> FilterBy<TResult>(Expression<Func<T, TResult>> expression, TResult value)
        {
            Expression<Func<T, TResult>> obj = expression ?? throw new ArgumentException();
            if (obj.Body.NodeType != ExpressionType.MemberAccess)
            {
                throw new ArgumentException();
            }

            MemberExpression memberExpression = obj.Body as MemberExpression;
            Property = memberExpression.Member as PropertyInfo;
            Value = value;
            return this;
        }
    }

    public class ProductDocumentPropertyFilter : PropertyFilter<ProductDocument>
    {

    }

    public sealed class SortScriptFilter : ISearchFilter
    {
        public string Type { get; private set; }

        public string Source { get; private set; }

        public string Lang { get; private set; }

        public SortScriptFilter(string type, string source, string lang)
        {
            Type = type;
            Source = source;
            Lang = lang;
        }
    }

    public class ValueRangeFilter<T> : ISearchFilter
    {
        //
        // Summary:
        //     Valor mínimo
        public T Min { get; private set; }

        //
        // Summary:
        //     Valor mínimo
        public T Max { get; private set; }

        //
        // Summary:
        //     Método construtor
        //
        // Parameters:
        //   min:
        //     Valor mínimo
        //
        //   max:
        //     Valor máximo
        public ValueRangeFilter(T min, T max)
        {
            Min = min;
            Max = max;
        }
    }
    public sealed class PointRageFilter : ValueRangeFilter<int>, ISearchFilter
    {
        //
        // Summary:
        //     Método construtor.
        //
        // Parameters:
        //   min:
        //     Valor mímimo.
        //
        //   max:
        //     Valor máximo.
        public PointRageFilter(int min, int max)
            : base(min, max)
        {
        }
    }
}
