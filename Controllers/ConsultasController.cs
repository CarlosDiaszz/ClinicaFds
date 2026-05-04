using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

<<<<<<< HEAD
namespace ClinicaFds.Controllers
=======
namespace ClinicaDocMais.Controllers
>>>>>>> eef71f76a45bade61cdfb7a77be760cd96a1e2ed
{
    [Route("[controller]")]
    [ApiController]
    public class ConsultasController : ControllerBase
<<<<<<< HEAD
{

    [HttpGet("atendidosHoje")]
    public List<string> pacientesAtendidosHoje()
    {
        List<string> pacientesAtendidosHoje = new List<string>();
        pacientesAtendidosHoje = ["Giovanni", "Ricardo", "Sérgio"];
        return pacientesAtendidosHoje;
    }


}
=======
    {

        //Método Http que retorne os pacientes atendidos hoje (nome)
        [HttpGet("atendidosHoje")]
        public List<string> pacientesAtendidosHoje()
        {
            //a lógica para retornar os nomes dos pacientes (pelo menos 3)
            List<string> pacientesAtendidosHoje = new List<string>();
            pacientesAtendidosHoje = ["Giovanni", "Ricardo", "Sérgio"];
            return pacientesAtendidosHoje;
        }


    }
>>>>>>> eef71f76a45bade61cdfb7a77be760cd96a1e2ed
}
