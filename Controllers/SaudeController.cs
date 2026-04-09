using clinicaMedControl.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
 
namespace clinicaMedControl.Models
{
    [ApiController]
    [Route("[controller]")]
    public class SaudeController : Controller
    {
        public static List<PacienteModel> listaPaciente = new List<PacienteModel>();
 
        [HttpGet("retornoCasa")]
        public string casa()
        {
            return "casa";
        }
 
        [HttpGet("nomePaciente")]
        public string paciente()
        {
            string nome = "Giovanni";
            return "Paciente: " + nome;
        }
 
        [HttpGet("listaPacientes")]
        public List<string> listaNome()
        {
            List<string> listaPacientes = new List<string>();
            listaPacientes = ["Giovanni", "Carlos", "Pedro"];
            return listaPacientes;
        }
 
        [HttpGet("pacientes")]
        public List<PacienteModel> listarPaciente()
        {
            PacienteModel novoPaciente = new PacienteModel("1019210", "Giovanni", "10/04/1999", "Vermelha");
            listaPaciente.Add(novoPaciente);
            novoPaciente = new PacienteModel("1020220", "Eduarda", "15/03/1990", "Verde");
            listaPaciente.Add(novoPaciente);
            return listaPaciente;
        }
 
        [HttpGet("buscaPaciente/{id}")]
        public PacienteModel? buscarPaciente(string id)
        {
            foreach (var paciente in listaPaciente)
            {
                if(paciente.cpf == id)
                {
                    return paciente;
                }
            }
 
            return null;
        }

        [HttpDelete("excluirPaciente/{id}")]

        public string excluirPaciente(string id)

        {

            foreach (var paciente in listaPaciente)

            {
                if (paciente.cpf == id)

                {
                    listaPaciente.Remove(paciente);

                    return $"Paciente com o Cpf: {id} deltado com sucesso!";

                }

            }

            return "Paciente não encontrado!";

        }

    }
}