namespace ClinicaFds.Model
{
    public class PacienteModel
    {
        public string? nome { get; set; }

        public string? crm { get; set; }

        public string? telefone { get; set; }

        public string? dataNascimento { get; set; }

        public string? endereco { get; set; }

        public string? genero { get; set; }

        public string? email { get; set; }

        public PacienteModel( string crm, string nome, string dataNascimento, string genero)
        {
            this.crm = crm;
            this.nome = nome;
            this.dataNascimento = dataNascimento;
            this.genero = genero;
        }

    }

}