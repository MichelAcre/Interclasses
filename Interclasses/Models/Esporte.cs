using System.ComponentModel.DataAnnotations;

namespace Interclasses.Models
{
    public class Esporte
    {
        public int EsporteId { get; set; }
        [Required(ErrorMessage = "O nome do esporte é obrigatório.")]  // Este campo é obrigatório
        [MaxLength(50, ErrorMessage = "O nome do esporte pode ter no máximo 50 caracteres.")]
        [Display(Name = "Nome do Esporte")]
        public string? Nome { get; set; }
        [Required(ErrorMessage = "Informe a quantidade máxima de jogadores por Time.")]
        [Range(1, 25, ErrorMessage = "O número de jogadores deve estar entre 1 e 25.")]
        public int QtdJogadores { get; set; }
    }
}
