using System;

namespace ClinicaTurnos.Dominio
{
    public class Turno
    {
        public static readonly TimeSpan Duracion = TimeSpan.FromHours(1);

        public int Id { get; set; }
        public Paciente Paciente { get; set; }
        public Medico Medico { get; set; }
        public Especialidad Especialidad { get; set; }
        public Usuario Recepcionista { get; set; }
        public string CargadoPor { get { return Recepcionista?.NombreUsuario; } }
        public DateTime FechaHora { get; set; }
        public EstadoTurno Estado { get; set; }
        public string EstadoVisible
        {
            get
            {
                if (EstaPendiente)
                    return "Pendiente";
                if (Estado == EstadoTurno.Cerrado)
                    return "Presente";
                if (Estado == EstadoTurno.NoAsistio)
                    return "Ausente";

                return Estado.ToString();
            }
        }
        public string MotivoConsulta { get; set; }
        public string ObservacionesDiagnostico { get; set; }

        public bool EstaPendiente
        {
            get { return Estado == EstadoTurno.Nuevo || Estado == EstadoTurno.Reprogramado; }
        }

        public bool EstaAbierto
        {
            get { return EstaPendiente || Estado == EstadoTurno.Revisado; }
        }

        public bool PuedeCambiarAgenda(DateTime ahora)
        {
            return FechaHora > ahora && EstaAbierto;
        }
    }
}
