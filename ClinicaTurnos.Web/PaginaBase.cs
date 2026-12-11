using System;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using ClinicaTurnos.Dominio;
using ClinicaTurnos.Negocio;

namespace ClinicaTurnos.Web
{
    public class PaginaBase : Page
    {
        protected Usuario UsuarioActual
        {
            get { return Session["Usuario"] as Usuario; }
        }

        protected virtual bool RequiereSesion { get { return true; } }
        protected virtual bool EsPaginaMedico { get { return false; } }
        protected virtual bool PermiteMedico { get { return EsPaginaMedico; } }

        protected bool DesdeAltaMedico
        {
            get { return Request.QueryString["desde"] == "medico" && Request.QueryString["id"] == null; }
        }

        protected string UrlVolverAltaMedico
        {
            get
            {
                Guid borrador;
                if (!Guid.TryParseExact(Request.QueryString["borrador"], "N", out borrador))
                    return "MedicoAlta.aspx";

                string url = "MedicoAlta.aspx?borrador=" + borrador.ToString("N");
                int id;
                if (int.TryParse(Request.QueryString["medicoId"], out id) && id > 0)
                    url += "&id=" + id;
                return url;
            }
        }

        protected override void OnInit(EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Usuario usuario = UsuarioActual;
            if (RequiereSesion)
            {
                if (usuario == null)
                {
                    Response.Redirect("~/Default.aspx");
                    return;
                }

                if (usuario.Perfil == PerfilUsuario.Medico && !MedicoActivo(usuario))
                {
                    Session.Clear();
                    Response.Redirect("~/Default.aspx");
                    return;
                }

                if (!PuedeAcceder(usuario, Request.AppRelativeCurrentExecutionFilePath) ||
                    (EsPaginaMedico && usuario.Perfil != PerfilUsuario.Medico) ||
                    (usuario.Perfil == PerfilUsuario.Medico && (!usuario.MedicoId.HasValue || !PermiteMedico)))
                {
                    if (usuario.Perfil == PerfilUsuario.Medico && usuario.MedicoId.HasValue)
                        Response.Redirect("~/MiAgenda.aspx");

                    Session["MensajeAcceso"] = "No tenes permiso para entrar.";
                    Response.Redirect("~/Default.aspx");
                    return;
                }
            }

            if (Session["ClaveFormulario"] == null)
                Session["ClaveFormulario"] = Guid.NewGuid().ToString();
            ViewStateUserKey = (string)Session["ClaveFormulario"];
            base.OnInit(e);
        }

        private bool MedicoActivo(Usuario usuario)
        {
            try
            {
                return usuario.MedicoId.HasValue && new MedicoNegocio().EstaActivo(usuario.MedicoId.Value);
            }
            catch (SqlException)
            {
                return false;
            }
        }

        private bool PuedeAcceder(Usuario usuario, string ruta)
        {
            if (usuario.Perfil == PerfilUsuario.Administrador)
                return true;

            if (usuario.Perfil == PerfilUsuario.Medico)
            {
                string[] paginasMedico =
                {
                    "~/MiAgenda.aspx",
                    "~/ConsultaTurno.aspx",
                    "~/MiPerfil.aspx",
                    "~/HistorialPaciente.aspx"
                };
                foreach (string pagina in paginasMedico)
                    if (string.Equals(ruta, pagina, StringComparison.OrdinalIgnoreCase))
                        return true;
                return false;
            }

            if (usuario.Perfil != PerfilUsuario.Recepcionista)
                return false;

            if (DesdeAltaMedico &&
                (string.Equals(ruta, "~/EspecialidadAlta.aspx", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(ruta, "~/TurnoTrabajoAlta.aspx", StringComparison.OrdinalIgnoreCase)))
                return true;

            string[] paginasRecepcion =
            {
                "~/Pacientes.aspx",
                "~/PacienteAlta.aspx",
                "~/Medicos.aspx",
                "~/CambiarClaveCuenta.aspx",
                "~/MedicoAlta.aspx",
                "~/Turnos.aspx",
                "~/TurnoAlta.aspx",
                "~/HistorialPaciente.aspx",
                "~/MiPerfil.aspx"
            };

            foreach (string pagina in paginasRecepcion)
                if (string.Equals(ruta, pagina, StringComparison.OrdinalIgnoreCase))
                    return true;

            return false;
        }
    }
}
