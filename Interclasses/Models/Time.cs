using System.ComponentModel.DataAnnotations;

namespace Interclasses.Models
{
    public class Time
    {
        public int TimeId { get; set; } // Chave Primária (Id)
        [Required(ErrorMessage = "O nome do time é obrigatório.")]  // Este campo é obrigatório
        [MaxLength(50, ErrorMessage = "O nome do time pode ter no máximo 50 caracteres.")]
        [Display(Name = "Nome do Time")]
        public string? Nome { get; set; }

        // Relacionamento entre Models (Tabelas no Banco de Dados)
        // Chave Estrangeira
        public int EsporteId { get; set; } // Vincular o campo do Id da tabela
        public Esporte? Esporte { get; set; } // Vincular o objeto relacionado ao Id acima.
    }
}
