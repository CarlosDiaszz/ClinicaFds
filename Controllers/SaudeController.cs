using clinicaMedControl.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;

namespace ClinicaFds.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SaudeController : Controller
    {
        [HttpGet("retornoCasa")]
        public string casa()
        {
            return "casa";
        }

        [HttpGet("nomePaciente")]

        public string paciente()
        {
            string nome = "Carlos";
            return "Paciente: " + nome; 
        }

        [HttpGet("listaPacientes")]
        public List<string> listaNome()
        {
            List<string> listaPacientes = new List<string>();
            listaPacientes = ["Carlos", "Marcelo", "Pedro"];
            return listaPacientes;

        }

        [HttpGet("pacientes")]
        public List<Paciente> listaPaciente()
        {
            Paciente novoPaciente = new Paciente("101918", "Carlos", "11/11/2011", "Vermelha");
            List<Paciente> listaPaciente = new List<Paciente>();
            listaPaciente.Add(novoPaciente);
            novoPaciente = new Paciente("1020220", "Emerson", "15/03/1990", "Verde");
            listaPaciente.Add(novoPaciente);
            return listaPaciente;
        }
       
    }
}
