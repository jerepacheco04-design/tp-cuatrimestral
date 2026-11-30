using System;

namespace ClinicaTurnos.Dominio
{
    public class Paciente
    {
        public int Id { get; set; }
        public bool Activo { get; set; } = true;
        public string Dni { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Direccion { get; set; }
    }
}
