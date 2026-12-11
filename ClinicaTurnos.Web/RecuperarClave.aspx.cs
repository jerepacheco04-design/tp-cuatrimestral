using System;
using System.Data.SqlClient;
using ClinicaTurnos.Negocio;

namespace ClinicaTurnos.Web
{
    public partial class RecuperarClave : PaginaBase
    {
        protected override bool RequiereSesion { get { return false; } }

        protected void btnCambiar_Click(object sender, EventArgs e)
        {
            lblMensajeCodigo.Text = "";
            int id;
            byte[] sal;
            if (!CodigoRecuperacion.Leer(txtCodigo.Text, out id, out sal))
            {
                lblMensajeCodigo.Text = "El codigo no es valido o ya se uso.";
                return;
            }

            if (!string.Equals(txtClaveNueva.Text, txtConfirmarClave.Text, StringComparison.Ordinal))
            {
                lblMensajeCodigo.Text = "Las contraseñas no coinciden.";
                return;
            }

            try
            {
                if (!new UsuarioNegocio().RecuperarClaveAdministrador(id, sal, txtClaveNueva.Text))
                {
                    lblMensajeCodigo.Text = "El codigo no es valido o ya se uso.";
                    return;
                }

                Session.Clear();
                Session["MensajeAcceso"] = "Contraseña cambiada. Ya podes iniciar sesion.";
                Response.Redirect("~/Default.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (ArgumentException ex)
            {
                lblMensajeCodigo.Text = Server.HtmlEncode(ex.Message);
            }
            catch (SqlException)
            {
                lblMensajeCodigo.Text = "No se pudo cambiar la contraseña.";
            }
        }
    }
}
