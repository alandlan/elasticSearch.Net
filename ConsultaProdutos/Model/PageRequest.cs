namespace ConsultaProdutos.Model
{
    public class PageRequest
    {

        //
        // Summary:
        //     Número da página.
        public int Page { get; set; }

        //
        // Summary:
        //     Campo que será utilizado para ordenar a consulta.
        public string SortBy { get; set; }

        //
        // Summary:
        //     Direção dos registros ASC/DESC.
        public SortDirection SortDirection { get; set; }

        //
        // Summary:
        //     Quantidade de itens por página
        public int ItemsPerPage { get; set; }
    }

    public enum SortDirection
    {
        ASC,
        DESC
    }
}
