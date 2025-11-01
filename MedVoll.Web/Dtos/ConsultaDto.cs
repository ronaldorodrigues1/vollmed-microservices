using MedVoll.Web.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace MedVoll.Web.Dtos
{
    public class ConsultaDto
    {
        //public ConsultaDto()
        //{
        //}

        //public ConsultaDto(
        //    long Id,
        //    long MedicoId,
        //    long PacienteId,
        //    string PacienteNome,
        //    string PacienteCpf,
        //    string MedicoNome,

        //    DateTime Data,
        //    Especialidade Especialidade
        //)
        //{
        //    this.Id = Id;
        //    this.MedicoId = MedicoId;
        //    this.MedicoNome = MedicoNome;

        //    this.PacienteId = PacienteId;
        //    this.PacienteNome = PacienteNome;
        //    this.PacienteCpf = PacienteCpf!;
        //    this.Data = Data;
        //    this.Especialidade = Especialidade;
        //}

        //public ConsultaDto(Consulta consulta)
        //{
        //    Id = consulta.Id;
        //    MedicoId = consulta.MedicoId;
        //    MedicoNome = consulta.MedicoNome;
        //    PacienteId = consulta.PacienteId;
        //    PacienteNome = consulta.PacienteNome;
        //    PacienteId = consulta.PacienteId;
        //    Data = consulta.Data;
        //}

        public long Id { get; set; }
        public string _method { get; set; }

        [Required(ErrorMessage = "Campo obrigatório")]
        public long MedicoId { get; set; }

        [ValidateNever]
        public string MedicoNome { get; set; }

        [Required(ErrorMessage = "Campo obrigatório")]
        public long PacienteId { get; set; }

        [ValidateNever]
        public string PacienteNome { get; set; }

        [Required(ErrorMessage = "Campo obrigatório"), StringLength(11, MinimumLength = 11, ErrorMessage = "CPF deve ter 11 digitos")]
        public string PacienteCpf { get; set; }

        [Required(ErrorMessage = "Campo obrigatório"), DataType(DataType.DateTime)]
        public DateTime Data { get; set; }

        [Required(ErrorMessage = "Campo obrigatório")]
        public Especialidade Especialidade { get; set; }
    }

}


