using System.ComponentModel.DataAnnotations;

namespace Interclasses.Models
{
    public class Jogador
    {
        public int JogadorId { get; set; }
        [Required(ErrorMessage = "O nome do Jogador é obrigatório.")]
        [MaxLength(50, ErrorMessage = "O nome do Jogador pode ter no máximo 50 caracteres.")]
        [Display(Name = "Nome do Jogador")]
        public string? Nome { get; set; }
        [Required(ErrorMessage = "O número do Jogador é obrigatório.")]
        [Range(1, 999, ErrorMessage = "O número do Jogador deve estar entre 1 e 999.")]
        [Display(Name = "Número do Jogador")]
        public int Numero { get; set; }
        [Display(Name = "Posição")]
        public string? Posicao { get; set; }
        [Display(Name = "Time")]
        public int TimeId { get; set; }
        public Time? Time { get; set; }
    }
}
