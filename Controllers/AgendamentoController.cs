<<<<<<< HEAD
﻿using ClinicaFds.DTOS;
using ClinicaFds.Models;
using ClinicaFds.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaFds.Controllers
=======
﻿using ClinicaDocMais.Data;
using ClinicaDocMais.DTOs;
using ClinicaDocMais.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicaDocMais.Controllers
>>>>>>> eef71f76a45bade61cdfb7a77be760cd96a1e2ed
{
    [Route("[controller]")]
    [ApiController]
    public class AgendamentoController : ControllerBase
    {
<<<<<<< HEAD
        public static List<AgendamentoModel> listaDeAgendamentos = new List<AgendamentoModel>();

        [HttpPost("agendarconsulta")]
        public async Task<IActionResult> AgendarConsulta([FromBody] AgendamentoDTOS dadosAgendamento)
=======
        private ClinicaContext _context;
        public AgendamentoController(ClinicaContext context)
        {
            _context = context;
        }

        [HttpPost("agendarconsulta")]
        public async Task<IActionResult> AgendarConsulta([FromBody] AgendamentoDTO dadosAgendamento)
>>>>>>> eef71f76a45bade61cdfb7a77be760cd96a1e2ed
        {
            //pegar as informações que vieram no corpo da requisição e jogar na lista
            try
            {
<<<<<<< HEAD
                AgendamentoModel agendamento = new AgendamentoModel();
                agendamento.nomePaciente = dadosAgendamento.paciente?.nome;
                agendamento.telefonePaciente = dadosAgendamento.paciente?.telefone;
                agendamento.cpfPaciente = dadosAgendamento.paciente?.cpf;
                agendamento.nomeMedico = dadosAgendamento.medico?.nome;
                agendamento.crmMedico = dadosAgendamento.medico?.crm;
                agendamento.especialidadeMedico = dadosAgendamento.medico?.especialidade;
                agendamento.dataHoraAgendamento = dadosAgendamento.dataHoraAgendada;

                listaDeAgendamentos.Add(agendamento);
=======
                //CONVERSÃO DE UM DTO PARA UM MODEL
                AgendamentoModel agendamento = new AgendamentoModel();

                agendamento.id = dadosAgendamento.id;
                agendamento.dataHoraAgendamento = dadosAgendamento.dataHoraAgendada;
                agendamento.crmMedico = dadosAgendamento.crmMedico;
                agendamento.cpfPaciente = dadosAgendamento.cpfPaciente;

                await _context.Agendamentos.AddAsync(agendamento);
                _context.SaveChanges();

>>>>>>> eef71f76a45bade61cdfb7a77be760cd96a1e2ed
                return Created();

            }
            catch (Exception ex)
            {
                return BadRequest("Erro Inesperado: " + ex.Message);
<<<<<<< HEAD
            }
        }
    }
}
=======
            }  
        }

        [HttpGet("buscarAgendamentos")]
        public async Task<IActionResult> BuscarAgendamentos()
        {
            try
            {
                var listaAgendamentos = await _context.Agendamentos.Include(p => p.paciente)
                    .Include(m => m.medico).ToListAsync();
                
                return Ok(listaAgendamentos);

            }catch(Exception ex)
            {
                return BadRequest("Erro. " + ex.Message);
            }
        }
    }
}
>>>>>>> eef71f76a45bade61cdfb7a77be760cd96a1e2ed
