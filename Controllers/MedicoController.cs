using ClinicaFds.Data;
using ClinicaFds.Models;
using ClinicaFds.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaFds.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class MedicoController : ControllerBase
{
    private readonly ClinicaContext _context;
    public MedicoController(ClinicaContext context)
    {
        _context = context;
    }

    public static List<MedicoModel> listaMedicos = new List<MedicoModel>();

    [HttpPost("cadastroMedico")]
    public async Task<IActionResult> cadastrarMedico([FromBody] MedicoModel medico)
    {
        try
        {
            if (medico != null)
            {

                _context.Add(medico);
                await _context.SaveChangesAsync();

                return Ok($"Dr. {medico.nome} cadastrado com sucesso");
            }
            else
            {
                throw new Exception("Dados do médico não podem ser nulos");
            }
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao cadastrar médico: {ex.Message}");
        }
    }

    // Listar Médicos
    [HttpGet("listaMedicos")]
    public List<MedicoModel> listarMedicos()
    {
        return listaMedicos;
    }

    // Editar Médico
    [HttpPut("editarMedico/{crm}")]
    public string editarMedico([FromBody] MedicoModel medicoEditado, string crm)
    {
        MedicoService medico = new MedicoService();
        medico.editarMedico(medicoEditado, crm);

        if (medico == null)
        {
            return "Médico não encontrado";
        }
        else
        {
            return $"Médico de CRM Nº {crm} editado com sucesso";
        }

    }

}
}
