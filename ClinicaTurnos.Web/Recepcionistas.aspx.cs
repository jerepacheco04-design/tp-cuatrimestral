using System;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using ClinicaTurnos.Dominio;
using ClinicaTurnos.Negocio;

namespace ClinicaTurnos.Web
{
    public partial class Recepcionistas : PaginaBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
                return;

            if (Session["Mensaje"] is string mensaje)
            {
                lblMensaje.Text = Server.HtmlEncode(mensaje);
                lblMensaje.CssClass = "aviso exito";
                Session.Remove("Mensaje");
            }

            CargarRecepcionistas();
            CargarEdicion();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            lblMensaje.CssClass = "aviso";
            lblMensaje.Text = "";
            int id = IdEdicion;
            if (id < 0 || !pnlFormulario.Visible)
            {
                lblMensaje.Text = "La cuenta seleccionada no es válida.";
                return;
            }

            if (id == 0 && !string.Equals(txtClave.Text, txtConfirmarClave.Text, StringComparison.Ordinal))
            {
                lblMensaje.Text = "Las contraseñas no coinciden.";
                return;
            }

            Usuario recepcionista = new Usuario
            {
                Id = id,
                Nombre = txtNombre.Text,
                Apellido = txtApellido.Text,
                Email = txtEmail.Text,
                NombreUsuario = txtUsuario.Text
            };

            try
            {
                UsuarioNegocio negocio = new UsuarioNegocio();
                if (id == 0)
                {
                    negocio.CrearRecepcionista(recepcionista, txtClave.Text);
                    Session["Mensaje"] = "Cuenta de recepción agregada correctamente.";
                }
                else
                {
                    negocio.ModificarRecepcionista(recepcionista);
                    Session["Mensaje"] = "Cuenta de recepción modificada correctamente.";
                }
                Response.Redirect("Recepcionistas.aspx");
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
                lblMensaje.Text = "No se pudieron guardar los cambios.";
            }
        }

        protected void grilla_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id) || id <= 0)
            {
                lblMensaje.Text = "La cuenta seleccionada no es válida.";
                return;
            }

            if (e.CommandName == "Modificar")
            {
                Response.Redirect("Recepcionistas.aspx?id=" + id);
                return;
            }

            if (e.CommandName != "Desactivar" && e.CommandName != "Reactivar")
                return;

            try
            {
                new UsuarioNegocio().CambiarEstadoRecepcionista(id, e.CommandName == "Reactivar");
                Session["Mensaje"] = e.CommandName == "Reactivar"
                    ? "Cuenta de recepción reactivada correctamente."
                    : "Cuenta de recepción desactivada correctamente.";
                Response.Redirect("Recepcionistas.aspx");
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
                lblMensaje.Text = "No se pudo cambiar el estado de la cuenta.";
            }
        }

        protected string ConfirmarEstado(object activo)
        {
            return Convert.ToBoolean(activo)
                ? "if (!pedirConfirmacion(this, '¿Desactivar esta cuenta de recepción?')) return false;"
                : "";
        }

        private void CargarRecepcionistas()
        {
            try
            {
                grilla.DataSource = new UsuarioNegocio().ListarRecepcionistas();
                grilla.DataBind();
            }
            catch (SqlException)
            {
                lblMensaje.CssClass = "aviso";
                lblMensaje.Text = "No se pudieron cargar las cuentas de recepción.";
            }
        }

        private void CargarEdicion()
        {
            int id = IdEdicion;
            if (id < 0)
            {
                lblMensaje.Text = "La cuenta seleccionada no es válida.";
                pnlFormulario.Visible = false;
                return;
            }
            if (id == 0)
                return;

            try
            {
                Usuario recepcionista = new UsuarioNegocio().ObtenerRecepcionista(id);
                if (recepcionista == null)
                {
                    lblMensaje.Text = "La cuenta no existe o ya no es de recepción.";
                    pnlFormulario.Visible = false;
                    return;
                }

                litTitulo.Text = "Modificar cuenta de recepción";
                litSubtitulo.Text = "Datos de la cuenta";
                btnGuardar.Text = "Guardar cambios";
                pnlClave.Visible = false;
                linkCancelar.Visible = true;
                txtNombre.Text = recepcionista.Nombre;
                txtApellido.Text = recepcionista.Apellido;
                txtEmail.Text = recepcionista.Email;
                txtUsuario.Text = recepcionista.NombreUsuario;
            }
            catch (SqlException)
            {
                lblMensaje.Text = "No se pudo cargar la cuenta de recepción.";
                pnlFormulario.Visible = false;
            }
        }

        private int IdEdicion
        {
            get
            {
                string valor = Request.QueryString["id"];
                if (valor == null)
                    return 0;

                int id;
                return int.TryParse(valor, out id) && id > 0 ? id : -1;
            }
        }
    }
}
