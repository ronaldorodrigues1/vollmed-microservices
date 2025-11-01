using MedVoll.Web.Dtos;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedVoll.Web.Models
{
   
    public class Consulta
    {

        public long Id { get; private set; }

        public long PacienteId { get; private set; }
        public string PacienteNome { get; private set; }
        public string PacienteCpf { get; private set; }

        public long MedicoId { get; private set; }
        public string MedicoNome { get; private set; }

        public DateTime Data { get; private set; }

        public virtual Medico Medico { get; private set; }
        

        public Consulta() { }

        public Consulta(Medico medico, ConsultaDto dados)
        {
            ModificarDados(medico, dados);
        }

        public void ModificarDados(Medico medico, ConsultaDto dados)
        {
            Medico = medico;
            PacienteId = dados.PacienteId;

            Data = dados.Data;
        }
    }
}


