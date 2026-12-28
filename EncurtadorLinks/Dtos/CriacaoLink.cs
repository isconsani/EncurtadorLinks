using EncurtadorLinks.Models;
using System.ComponentModel.DataAnnotations;

namespace EncurtadorLinks.Dtos
{
    public class CriacaoLink
    {
        [Required(ErrorMessage = "É obrigatório informar a URL")]
        [MaxLength(Link.TamanhoLimiteUrl, ErrorMessage = "O tamanho limite da URL é de 2048 caracteres")]
        public string Url { get; set; } = string.Empty;
    }
}
