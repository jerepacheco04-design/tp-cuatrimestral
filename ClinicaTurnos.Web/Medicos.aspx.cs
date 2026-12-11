using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI.WebControls;
using ClinicaTurnos.Dominio;
using ClinicaTurnos.Negocio;

namespace ClinicaTurnos.Web
{
    public partial class Medicos : PaginaBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
            lblMensaje.CssClass = "aviso";
            if (IsPostBack)
                return;

            if (Session["Mensaje"] is string mensaje)
            {
                lblMensaje.Text = Server.HtmlEncode(mensaje);
                lblMensaje.CssClass = "aviso exito";
                Session.Remove("Mensaje");
            }
            CargarMedicos();
        }

        private void CargarMedicos()
        {
            try
            {
                if (!IsPostBack)
                {
                    foreach (Especialidad especialidad in new EspecialidadNegocio().Listar(incluirInactivos: true))
                        ddlEspecialidad.Items.Add(new ListItem(especialidad.Nombre, especialidad.Id.ToString()));
                }

                List<Medico> medicos = new MedicoNegocio().Listar(incluirInactivos: true);
                int especialidadId;
                if (int.TryParse(ddlEspecialidad.SelectedValue, out especialidadId))
                    medicos = medicos.Where(medico => medico.Especialidades.Any(especialidad => especialidad.Id == especialidadId)).ToList();
                grilla.DataSource = medicos;
                grilla.DataBind();
            }
            catch (SqlException)
            {
                lblMensaje.CssClass = "aviso";
                lblMensaje.Text = "No se pudieron cargar los médicos.";
            }
        }

        protected bool PuedeCambiarClave(object nombreUsuario)
        {
            return UsuarioActual != null && UsuarioActual.Perfil == PerfilUsuario.Administrador &&
                   !string.IsNullOrWhiteSpace(Convert.ToString(nombreUsuario));
        }

        protected string MostrarEspecialidades(object valor)
        {
            List<Especialidad> especialidades = (List<Especialidad>)valor;
            return string.Join(", ", especialidades.Select(especialidad => especialidad.Nombre));
        }

        protected void Filtrar_Click(object sender, EventArgs e)
        {
            if (sender == btnLimpiar)
                ddlEspecialidad.SelectedIndex = 0;

            lblMensaje.Text = "";
            CargarMedicos();
        }

        protected void grilla_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DarDeBaja" && e.CommandName != "Reactivar")
                return;

            lblMensaje.CssClass = "aviso";
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id) || id <= 0)
            {
                lblMensaje.Text = "Registro invalido.";
                return;
            }

            try
            {
                new MedicoNegocio().CambiarEstado(id, e.CommandName == "Reactivar");
                Response.Redirect("Medicos.aspx");
            }
            catch (InvalidOperationException ex)
            {
                lblMensaje.Text = Server.HtmlEncode(ex.Message);
            }
            catch (SqlException)
            {
                lblMensaje.Text = "No se pudo cambiar el estado.";
            }
        }
    }
}
