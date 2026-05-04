namespace ClinicaFds.Models
{
    public class ChamadaModel
    {
    public string? id { get; set; }
    public string? nomePaciente { get; set; }
    public string? consultorio { get; set; }
    public static List<string> chamadaPaciente = new List<string>();
    }
}
