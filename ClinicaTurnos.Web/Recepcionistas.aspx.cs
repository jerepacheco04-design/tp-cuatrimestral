using System;
using System.Data.SqlClient;
using ClinicaTurnos.Dominio;
using ClinicaTurnos.Negocio;

namespace ClinicaTurnos.Web
{
    public partial class Recepcionistas : PaginaBase
    {
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            lblMensaje.CssClass = "aviso";
            lblMensaje.Text = "";

            if (!string.Equals(txtClave.Text, txtConfirmarClave.Text, StringComparison.Ordinal))
            {
                lblMensaje.Text = "Las contraseñas no coinciden.";
                return;
            }

            try
            {
                new UsuarioNegocio().CrearRecepcionista(new Usuario
                {
                    Nombre = txtNombre.Text,
                    Apellido = txtApellido.Text,
                    Email = txtEmail.Text,
                    NombreUsuario = txtUsuario.Text
                }, txtClave.Text);

                txtNombre.Text = "";
                txtApellido.Text = "";
                txtEmail.Text = "";
                txtUsuario.Text = "";
                txtClave.Text = "";
                txtConfirmarClave.Text = "";
                lblMensaje.CssClass = "aviso exito";
                lblMensaje.Text = "Cuenta de recepción agregada correctamente.";
            }
            catch (ArgumentException ex)
            {
                lblMensaje.Text = Server.HtmlEncode(ex.Message);
            }
            catch (SqlException)
            {
                lblMensaje.Text = "No se pudo guardar la cuenta. Intentá nuevamente más tarde.";
            }
        }
    }
}
