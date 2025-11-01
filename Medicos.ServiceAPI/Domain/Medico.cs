using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Medicos.ServiceAPI.Dto;

namespace Medicos.ServiceAPI.Domain
{
    [Table("medicos")]
    public class Medico
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        public string Nome { get; set; }

        public string Email { get; set; }

        public string Telefone { get; set; }

        public string Crm { get; set; }

        public Especialidade Especialidade { get; set; }

        public Medico() { }
        public Medico(MedicoDto dados)
        {
            AtualizarDados(dados);
        }

        public void AtualizarDados(MedicoDto dados)
        {
            Nome = dados.Nome;
            Email = dados.Email;
            Telefone = dados.Telefone;
            Crm = dados.Crm;
            Especialidade = dados.Especialidade;
        }


    }

    public enum Especialidade
    {
        [Display(Name = "Clínico Geral")]
        ClinicoGeral = 0,

        [Display(Name = "Cardiologia")]
        Cardiologia = 1,

        [Display(Name = "Neurocirurgia")]
        Neurocirurgia = 2,

        [Display(Name = "Cirurgia Geral")]
        CirurgiaGeral = 3,

        [Display(Name = "Pediatria")]
        Pediatria = 4,

        [Display(Name = "Oncologia")]
        Oncologia = 5,

        [Display(Name = "Diagnóstico")]
        Diagnostico = 6
    }
}
