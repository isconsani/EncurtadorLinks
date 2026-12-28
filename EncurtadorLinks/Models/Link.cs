namespace EncurtadorLinks.Models
{
    public class Link
    {
        public int Id { get; set; }
        public required string UrlOriginal { get; set; }
        public required string Codigo { get; set; }
        public DateTime DataCriacao { get; set; }
        public long Cliques { get; set; }
        public const int TamanhoCodigo = 7;
        public const int TamanhoLimiteUrl = 2048;
    }
}
