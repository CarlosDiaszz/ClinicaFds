using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaFds.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ConsultasController : ControllerBase
{

    [HttpGet("atendidosHoje")]
    public List<string> pacientesAtendidosHoje()
    {
        List<string> pacientesAtendidosHoje = new List<string>();
        pacientesAtendidosHoje = ["Giovanni", "Ricardo", "Sérgio"];
        return pacientesAtendidosHoje;
    }


}
}
