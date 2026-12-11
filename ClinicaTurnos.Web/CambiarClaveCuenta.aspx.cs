using System;
using System.Data.SqlClient;
using ClinicaTurnos.Dominio;
using ClinicaTurnos.Negocio;

namespace ClinicaTurnos.Web
{
    public partial class CambiarClaveCuenta : PaginaBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            PerfilUsuario perfil;
            int id;
            if (!TryLeerCuenta(out perfil, out id))
            {
                lblMensaje.Text = "La cuenta seleccionada no es válida.";
                pnlFormulario.Visible = false;
                btnGuardar.Enabled = false;
                return;
            }

            string urlListado = UrlListado(perfil);
            linkVolver.NavigateUrl = urlListado;
            linkCancelar.NavigateUrl = urlListado;
            lblMensaje.Text = "";
            if (IsPostBack)
                return;

            try
            {
                Usuario cuenta = new UsuarioNegocio().ObtenerCuenta(UsuarioActual, id, perfil);
                if (cuenta == null)
                {
                    lblMensaje.Text = "No se encontró la cuenta seleccionada.";
                    pnlFormulario.Visible = false;
                    btnGuardar.Enabled = false;
                    return;
                }

                lblCuenta.Text = Server.HtmlEncode(cuenta.Nombre + " " + cuenta.Apellido + " - " + cuenta.Email);
            }
            catch (SqlException)
            {
                lblMensaje.Text = "No se pudo cargar la cuenta.";
                pnlFormulario.Visible = false;
                btnGuardar.Enabled = false;
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            PerfilUsuario perfil;
            int id;
            if (!TryLeerCuenta(out perfil, out id))
            {
                lblMensaje.Text = "La cuenta seleccionada no es válida.";
                return;
            }

            Page.Validate();
            if (!Page.IsValid)
                return;

            if (!string.Equals(txtClave.Text, txtConfirmarClave.Text, StringComparison.Ordinal))
            {
                lblMensaje.Text = "Las contraseñas no coinciden.";
                return;
            }

            try
            {
                new UsuarioNegocio().RestablecerClave(UsuarioActual, id, perfil, txtClave.Text);
                Session["Mensaje"] = "Contraseña modificada correctamente.";
                Response.Redirect(UrlListado(perfil));
            }
            catch (ArgumentException ex)
            {
                lblMensaje.Text = Server.HtmlEncode(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                lblMensaje.Text = Server.HtmlEncode(ex.Message);
            }
            catch (SqlException)
            {
                lblMensaje.Text = "No se pudo cambiar la contraseña.";
            }
        }

        private bool TryLeerCuenta(out PerfilUsuario perfil, out int id)
        {
            perfil = PerfilUsuario.Recepcionista;
            id = 0;
            string tipo = Request.QueryString["tipo"];
            if (string.Equals(tipo, "medico", StringComparison.OrdinalIgnoreCase))
                perfil = PerfilUsuario.Medico;
            else if (!string.Equals(tipo, "recepcionista", StringComparison.OrdinalIgnoreCase))
                return false;

            return int.TryParse(Request.QueryString["id"], out id) && id > 0 &&
                   UsuarioNegocio.PuedeRestablecerClave(UsuarioActual, perfil);
        }

        private string UrlListado(PerfilUsuario perfil)
        {
            return perfil == PerfilUsuario.Medico ? "Medicos.aspx" : "Recepcionistas.aspx";
        }
    }
}
