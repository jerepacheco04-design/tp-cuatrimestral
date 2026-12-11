using System;
using System.Data.SqlClient;
using ClinicaTurnos.Dominio;
using ClinicaTurnos.Negocio;

namespace ClinicaTurnos.Web
{
    public partial class MiPerfil : PaginaBase
    {
        protected override bool PermiteMedico { get { return true; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            pnlRecuperacion.Visible = UsuarioActual.Perfil == PerfilUsuario.Administrador;
            if (!IsPostBack)
                lblUsuario.Text = Server.HtmlEncode(UsuarioActual.Email);
        }

        protected void btnGenerarCodigo_Click(object sender, EventArgs e)
        {
            lblMensajeCodigo.Text = "";
            try
            {
                byte[] sal = new UsuarioNegocio().ObtenerSalAdministrador(UsuarioActual, txtClaveCodigo.Text);
                txtCodigoGenerado.Text = CodigoRecuperacion.Crear(UsuarioActual.Id, sal);
                pnlCodigoGenerado.Visible = true;
            }
            catch (ArgumentException ex)
            {
                lblMensajeCodigo.Text = Server.HtmlEncode(ex.Message);
            }
            catch (SqlException)
            {
                lblMensajeCodigo.Text = "No se pudo generar el codigo.";
            }
        }
        protected void btnCambiar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
            try
            {
                if (!string.Equals(txtClaveNueva.Text, txtConfirmarClave.Text, StringComparison.Ordinal))
                    throw new ArgumentException("Las contraseñas nuevas no coinciden.");

                new UsuarioNegocio().CambiarClave(UsuarioActual, txtClaveActual.Text, txtClaveNueva.Text);
                txtClaveActual.Text = "";
                txtClaveNueva.Text = "";
                txtConfirmarClave.Text = "";
                lblMensaje.CssClass = "aviso exito";
                lblMensaje.Text = "La contraseña se cambió correctamente.";
            }
            catch (ArgumentException ex)
            {
                lblMensaje.CssClass = "aviso";
                lblMensaje.Text = Server.HtmlEncode(ex.Message);
            }
            catch (SqlException)
            {
                lblMensaje.CssClass = "aviso";
                lblMensaje.Text = "No se pudo cambiar la contraseña. Intentá nuevamente más tarde.";
            }
        }
    }
}
