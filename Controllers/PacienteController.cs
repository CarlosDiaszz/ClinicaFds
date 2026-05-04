<<<<<<< HEAD
﻿using ClinicaFds.Data;
using ClinicaFds.Models;
=======
﻿using ClinicaDocMais.Data;
using ClinicaDocMais.Models;
>>>>>>> eef71f76a45bade61cdfb7a77be760cd96a1e2ed
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

<<<<<<< HEAD
namespace ClinicaFds.Controllers
=======
namespace ClinicaDocMais.Controllers
>>>>>>> eef71f76a45bade61cdfb7a77be760cd96a1e2ed
{
    [ApiController]
    [Route("[controller]")]
    public class PacienteController : ControllerBase
<<<<<<< HEAD
{
    private readonly ClinicaContext _context;
    public PacienteController(ClinicaContext context)
    {
        _context = context;
    }

    [HttpPost("cadastrarpaciente")]
    public async Task<IActionResult> CadastrarPaciente([FromBody] PacienteModel pacienteCadastrado)
    {
        try
        {
            _context.Add(pacienteCadastrado);
            await _context.SaveChangesAsync();
            return Created();
        }
        catch (Exception ex)
        {
            return BadRequest("Erro Inesperado: " + ex.Message);
        }
    }

    [HttpGet("buscaPaciente/{cpf}")]
    public async Task<IActionResult> buscaPaciente(string cpf)
    {
        try
        {
            PacienteModel? pacienteEncontrado = await _context.Pacientes.FindAsync(cpf);
            return Ok(pacienteEncontrado);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }

    }

    [HttpGet("listarpacientes")]
    public async Task<IActionResult> ListarPacientes()
    {
        try
        {
            var listaPacientes = await _context.Pacientes.ToListAsync();
            return Ok(listaPacientes);

        }
        catch (Exception ex)
        {
            return BadRequest("Erro. " + ex.Message);
        }
    }

    [HttpGet("buscarPaciente/{nome}")]
    public async Task<IActionResult> BuscarPaciente(string nome)
    {
        try
        {
            var listaBuscaPaciente = await _context.Pacientes.Where(p => p.nome.Contains(nome)).ToListAsync();
            return Ok(listaBuscaPaciente);

        }
        catch (Exception ex)
        {
            return BadRequest("Erro. " + ex.Message);
        }
    }


    [HttpPut("editarPaciente/{cpf}")]
    public async Task<IActionResult> editarPaciente([FromBody] PacienteModel pacienteEditado, string cpf)
    {
        try
        {
            _context.Pacientes.Update(pacienteEditado);
            await _context.SaveChangesAsync();
            return Ok(pacienteEditado);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("deletarPaciente/{cpf}")]
    public async Task<IActionResult> deletarPaciente(string cpf)
    {
        try
        {
            //se o paciente existir no meu banco de dados, eu deleto, caso contrario eu retorno um erro 
            PacienteModel? pacienteEncontrado = await _context.Pacientes.FindAsync(cpf);

            if (pacienteEncontrado != null)
            {
                _context.Pacientes.Remove(pacienteEncontrado);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            else
            {
                throw new Exception($"Paciente de CPF: {cpf} não existe");
            }
        }
        catch (Exception ex)
        {
            return BadRequest("Erro. " + ex.Message);
        }
    }
}
}
=======
    {
        private readonly ClinicaContext _context; 
        public PacienteController(ClinicaContext context)
        {
            _context = context;
        }

        //cadastrarPaciente
        [HttpPost("cadastrarpaciente")]
        public async Task<IActionResult> CadastrarPaciente([FromBody] PacienteModel pacienteCadastrado)
        {
            try
            {
                _context.Add(pacienteCadastrado);
                await _context.SaveChangesAsync();
                return Created(); // ou return Ok($"Paciente {pacienteCadastrado.nome} criado com sucesso");
            }
            catch (Exception ex)
            { 
                return BadRequest("Erro Inesperado: " + ex.Message);
            }
        }
       
        //buscaPaciente
        [HttpGet("buscaPaciente/{cpf}")]
        public async Task<IActionResult> buscaPaciente(string cpf)
        {
            try
            {
                PacienteModel? pacienteEncontrado = await _context.Pacientes.FindAsync(cpf);
                return Ok(pacienteEncontrado);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            
        }

        [HttpGet("listarpacientes")]
        public async Task<IActionResult> ListarPacientes()
        {
            try
            {
                var listaPacientes = await _context.Pacientes.ToListAsync();
                return Ok(listaPacientes);

            }catch (Exception ex)
            {
                return BadRequest("Erro. " + ex.Message);
            }
        }

        [HttpGet("buscarPaciente/{nome}")]
        public async Task<IActionResult> BuscarPaciente(string nome) 
        {
            try
            {
                var listaBuscaPaciente = await _context.Pacientes.Where(p => p.nome.Contains(nome)).ToListAsync();
                return Ok(listaBuscaPaciente);

            }catch(Exception ex)
            {
                return BadRequest("Erro. " + ex.Message);
            }
        }


        [HttpPut("editarPaciente/{cpf}")]
        public async Task<IActionResult> editarPaciente([FromBody] PacienteModel pacienteEditado, string cpf) 
        {
            try
            {
                _context.Pacientes.Update(pacienteEditado);
                await _context.SaveChangesAsync();
                return Ok(pacienteEditado);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("deletarPaciente/{cpf}")]
        public async Task<IActionResult> deletarPaciente(string cpf)
        {
            try
            {
                //se o paciente existir no meu banco de dados, eu deleto, caso contrario eu retorno um erro 
                PacienteModel? pacienteEncontrado = await _context.Pacientes.FindAsync(cpf);

                if (pacienteEncontrado != null)
                {
                    _context.Pacientes.Remove(pacienteEncontrado);
                    await _context.SaveChangesAsync();
                    return NoContent();
                }
                else
                {
                    throw new Exception($"Paciente de CPF: {cpf} não existe");
                }
            }
            catch (Exception ex)
            {
                return BadRequest("Erro. " + ex.Message);
            }
        }
    }
}
>>>>>>> eef71f76a45bade61cdfb7a77be760cd96a1e2ed
