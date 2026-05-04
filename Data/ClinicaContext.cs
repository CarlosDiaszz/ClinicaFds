using Microsoft.EntityFrameworkCore;
<<<<<<< HEAD
using ClinicaFds.Models;

namespace ClinicaFds.Data
=======
using ClinicaDocMais.Models;

namespace ClinicaDocMais.Data
>>>>>>> eef71f76a45bade61cdfb7a77be760cd96a1e2ed
{
    public class ClinicaContext : DbContext
    {
        public ClinicaContext(DbContextOptions<ClinicaContext> options) : base(options)
        {
            
        }

        public DbSet<PacienteModel> Pacientes { get; set; }
        public DbSet<MedicoModel> Medicos { get; set; }
        public DbSet<AgendamentoModel> Agendamentos { get; set; }
        public DbSet<ChamadaModel> Chamadas { get; set; }

        }
}
