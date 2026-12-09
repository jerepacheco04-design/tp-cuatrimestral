using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Text;
using ClinicaTurnos.Dominio;

namespace ClinicaTurnos.Negocio
{
    public class CorreoNegocio
    {
        public bool EnviarConfirmacion(Turno turno)
        {
            if (turno == null || turno.Paciente == null || turno.Paciente.Id <= 0 ||
                turno.Medico == null || turno.Medico.Id <= 0 ||
                turno.Especialidad == null || turno.Especialidad.Id <= 0)
                return false;

            string usuario = ConfigurationManager.AppSettings["CorreoUsuario"];
            string clave = ConfigurationManager.AppSettings["CorreoClave"];
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(clave))
                return false;

            try
            {
                Paciente paciente = new PacienteNegocio().Obtener(turno.Paciente.Id);
                Medico medico = new MedicoNegocio().Obtener(turno.Medico.Id);
                Especialidad especialidad = new EspecialidadNegocio().Obtener(turno.Especialidad.Id);
                if (paciente == null || string.IsNullOrWhiteSpace(paciente.Email) || medico == null || especialidad == null)
                    return false;

                using (MailMessage mensaje = new MailMessage())
                using (SmtpClient correo = new SmtpClient())
                {
                    mensaje.To.Add(new MailAddress(paciente.Email));
                    mensaje.Subject = "Confirmación de turno";
                    mensaje.SubjectEncoding = Encoding.UTF8;
                    mensaje.BodyEncoding = Encoding.UTF8;
                    mensaje.Body = "Hola " + paciente.Nombre + " " + paciente.Apellido + ",\r\n\r\n"
                        + "Tu turno quedó registrado.\r\n"
                        + "Paciente: " + paciente.Nombre + " " + paciente.Apellido + "\r\n"
                        + "DNI: " + paciente.Dni + "\r\n"
                        + "Número de turno: " + turno.Id + "\r\n"
                        + "Especialidad: " + especialidad.Nombre + "\r\n"
                        + "Médico: " + medico.Nombre + " " + medico.Apellido + "\r\n"
                        + "Fecha: " + turno.FechaHora.ToString("dd/MM/yyyy") + "\r\n"
                        + "Hora: " + turno.FechaHora.ToString("HH:mm");

                    correo.Credentials = new NetworkCredential(usuario, clave);
                    correo.Timeout = 5000;
                    correo.Send(mensaje);
                }
                return true;
            }
            catch (SqlException)
            {
                return false;
            }
            catch (FormatException)
            {
                return false;
            }
            catch (SmtpException)
            {
                return false;
            }
        }
    }
}
