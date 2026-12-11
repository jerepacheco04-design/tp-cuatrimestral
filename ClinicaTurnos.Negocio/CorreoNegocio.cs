using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;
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

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                using (MailMessage mensaje = new MailMessage())
                using (SmtpClient correo = new SmtpClient())
                {
                    mensaje.To.Add(new MailAddress(paciente.Email));
                    mensaje.Subject = "Confirmación de turno - Clínica médica";
                    mensaje.SubjectEncoding = Encoding.UTF8;
                    mensaje.BodyEncoding = Encoding.UTF8;
                    mensaje.Body = "Estimado/a " + paciente.Nombre + " " + paciente.Apellido + ":\r\n\r\n"
                        + "Le confirmamos que su turno fue registrado.\r\n\r\n"
                        + "Número de turno: " + turno.Id + "\r\n"
                        + "Fecha y hora: " + turno.FechaHora.ToString("dddd dd 'de' MMMM 'de' yyyy 'a las' HH:mm", new CultureInfo("es-AR")) + "\r\n"
                        + "Especialidad: " + especialidad.Nombre + "\r\n"
                        + "Profesional: " + medico.Nombre + " " + medico.Apellido + "\r\n\r\n"
                        + "Atentamente,\r\nClínica médica";

                    correo.Credentials = new NetworkCredential(usuario, clave);
                    correo.DeliveryMethod = SmtpDeliveryMethod.Network;
                    correo.Timeout = 15000;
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