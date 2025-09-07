using System;

namespace EM.Domain.Models
{
    public class Aluno
    {
        public int Matricula { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? CPF { get; set; }
        public DateTime Nascimento { get; set; }
        public EnumeradorSexo Sexo { get; set; }
    }
}
