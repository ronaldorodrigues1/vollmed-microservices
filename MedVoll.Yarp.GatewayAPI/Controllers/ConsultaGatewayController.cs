using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace MedVoll.GatewayYarpAPI.Controllers
{
    [ApiController]
    [Route("gateway/consulta")]
    public class ConsultaGatewayController : ControllerBase
    {
        private readonly IHttpClientFactory _clientFactory;

        public ConsultaGatewayController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        [HttpPost("agendar-orquestrado")]
        public async Task<IActionResult> AgendarConsulta([FromBody] ConsultaDto consulta)
        {
            var http = _clientFactory.CreateClient();

            // 1. Buscar paciente
            var pacienteResp = await http.GetAsync($"https://localhost:7218/api/paciente/{consulta.PacienteId}");
            if (!pacienteResp.IsSuccessStatusCode)
                return BadRequest("Paciente não encontrado");

            // 2. Buscar médico
            var medicoResp = await http.GetAsync($"https://localhost:7163/api/medico/{consulta.MedicoId}");
            if (!medicoResp.IsSuccessStatusCode)
                return BadRequest("Médico não encontrado");

            // 3. Enviar para o serviço de consulta
            var content = JsonContent.Create(consulta);
            var consultaResp = await http.PostAsync("https://localhost:7194/api/consulta", content);

            if (!consultaResp.IsSuccessStatusCode)
                return StatusCode((int)consultaResp.StatusCode, "Erro ao agendar consulta");

            return Ok(await consultaResp.Content.ReadAsStringAsync());
        }
    }

    public class ConsultaDto
    {
        public long Id { get; set; }
        public string _method { get; set; }
        public long MedicoId { get; set; }
        public string MedicoNome { get; set; }
        public long PacienteId { get; set; }
        public string PacienteNome { get; set; }
        public string PacienteCpf { get; set; }
        public DateTime Data { get; set; }
        public Especialidade Especialidade { get; set; }
    }

    public enum Especialidade
    {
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
