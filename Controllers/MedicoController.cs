using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ClinicaFds.Model;


namespace ClinicaFds.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class MedicoController : ControllerBase
    {
        public static List<MedicoModel> listaMedicos = new List<MedicoModel>();

        [HttpPost("cadastrarMedico")]
        public string cadastrarMedico([FromBody] MedicoModel medico)
        {
            listaMedicos.Add(medico);
            return $"Dr. {medico.nome} cadastrado com sucesso!";
        }

        //listar os médicos
        [HttpGet("listarMedicos")]
        public List<MedicoModel> listarMedicos()
        {
            return listaMedicos;
        }
        
        //editar médico

        //buscar médico

        //excluir médico
    }

}
