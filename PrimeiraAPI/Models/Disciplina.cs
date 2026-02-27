using System.ComponentModel.DataAnnotations;

namespace PrimeiraAPI.Models
{
    public class Disciplina
    {
        public Guid DisciplinaId { get; set; }
        [Required(ErrorMessage = "O nome da disciplina é obrigatório.")]
        public string Nome { get; set; }
        public int CargaHoraria { get; set; }
        public string Semestre { get; set; }

    }
}
