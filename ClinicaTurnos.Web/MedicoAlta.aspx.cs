using System;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI.WebControls;
using ClinicaTurnos.Dominio;
using ClinicaTurnos.Negocio;

namespace ClinicaTurnos.Web
{
    public partial class MedicoAlta : PaginaBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
            int id = IdEdicion;
            if (id < 0)
            {
                lblMensaje.Text = "El médico seleccionado no es válido.";
                btnGuardar.Enabled = false;
                return;
            }
            if (id > 0)
            {
                litTitulo.Text = "Modificar médico";
                btnGuardar.Text = "Guardar cambios";
            }
            if (IsPostBack)
                return;

            try
            {
                ddlHorario.DataSource = new TurnoTrabajoNegocio().Listar();
                ddlHorario.DataTextField = "Nombre";
                ddlHorario.DataValueField = "Id";
                ddlHorario.DataBind();
                ddlHorario.Items.Insert(0, new ListItem("Seleccioná un horario", ""));

                foreach (Especialidad especialidad in new EspecialidadNegocio().Listar())
                    listaEspecialidades.Items.Add(new ListItem(Server.HtmlEncode(especialidad.Nombre), especialidad.Id.ToString()));

                if (id > 0)
                {
                    CargarMedico(id);
                }
                else
                {
                    phFaltaHorario.Visible = ddlHorario.Items.Count == 1;
                    phFaltaEspecialidad.Visible = listaEspecialidades.Items.Count == 0;
                    pnlFormulario.Visible = !phFaltaHorario.Visible && !phFaltaEspecialidad.Visible;
                }

                if (pnlFormulario.Visible && btnGuardar.Enabled)
                    RecuperarBorrador(id);
            }
            catch (SqlException)
            {
                lblMensaje.Text = "No se pudo cargar el formulario del médico.";
                btnGuardar.Enabled = false;
            }
        }

        private void CargarMedico(int id)
        {
            Medico medico = new MedicoNegocio().Obtener(id);
            if (medico == null)
            {
                lblMensaje.Text = "El médico ya no existe. Volvé al listado.";
                btnGuardar.Enabled = false;
                return;
            }
            txtMatricula.Text = medico.Matricula;
            txtNombre.Text = medico.Nombre;
            txtApellido.Text = medico.Apellido;
            txtEmail.Text = medico.Email;
            pnlAcceso.Visible = string.IsNullOrEmpty(medico.NombreUsuario);
            if (!pnlAcceso.Visible)
                lblAcceso.Text = "Acceso habilitado";

            string horarioId = medico.TurnoTrabajo.Id.ToString();
            if (ddlHorario.Items.FindByValue(horarioId) == null)
                ddlHorario.Items.Add(new ListItem(medico.TurnoTrabajo.Nombre + " (Inactivo)", horarioId));
            ddlHorario.SelectedValue = horarioId;

            foreach (Especialidad especialidad in medico.Especialidades)
            {
                string especialidadId = especialidad.Id.ToString();
                ListItem opcion = listaEspecialidades.Items.FindByValue(especialidadId);
                if (opcion == null)
                {
                    opcion = new ListItem(Server.HtmlEncode(especialidad.Nombre) + " (Inactiva)", especialidadId);
                    listaEspecialidades.Items.Add(opcion);
                }
                opcion.Selected = true;
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            int id = IdEdicion;
            if (id < 0 || !pnlFormulario.Visible || !btnGuardar.Enabled)
                return;

            try
            {
                new MedicoNegocio().Guardar(LeerMedico(id), pnlAcceso.Visible ? txtClaveMedico.Text : null);
                Session["Mensaje"] = id == 0 ? "Médico agregado correctamente." : "Médico modificado correctamente.";
                Response.Redirect("Medicos.aspx");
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
                lblMensaje.Text = "No se pudo guardar el médico.";
            }
        }

        protected void AgregarOpcion_Click(object sender, EventArgs e)
        {
            int id = IdEdicion;
            if (id < 0 || !pnlFormulario.Visible || !btnGuardar.Enabled)
                return;

            string borrador = Guid.NewGuid().ToString("N");
            Session["MedicoAlta:" + borrador] = LeerMedico(id);

            LinkButton enlace = (LinkButton)sender;
            string url = enlace.CommandArgument + "?desde=medico&borrador=" + borrador;
            if (id > 0)
                url += "&medicoId=" + id;
            Response.Redirect(url);
        }

        private Medico LeerMedico(int id)
        {
            int horario;
            int.TryParse(ddlHorario.SelectedValue, out horario);
            return new Medico
            {
                Id = id,
                Matricula = txtMatricula.Text,
                Nombre = txtNombre.Text,
                Apellido = txtApellido.Text,
                Email = txtEmail.Text,
                TurnoTrabajo = new TurnoTrabajo { Id = horario },
                Especialidades = listaEspecialidades.Items.Cast<ListItem>()
                    .Where(opcion => opcion.Selected)
                    .Select(opcion => new Especialidad { Id = int.Parse(opcion.Value) })
                    .ToList()
            };
        }

        private void RecuperarBorrador(int id)
        {
            Guid borrador;
            if (!Guid.TryParseExact(Request.QueryString["borrador"], "N", out borrador))
                return;

            string clave = "MedicoAlta:" + borrador.ToString("N");
            Medico medico = Session[clave] as Medico;
            if (medico == null || medico.Id != id)
                return;

            txtMatricula.Text = medico.Matricula;
            txtNombre.Text = medico.Nombre;
            txtApellido.Text = medico.Apellido;
            txtEmail.Text = medico.Email;

            string horario = medico.TurnoTrabajo.Id.ToString();
            ddlHorario.SelectedValue = ddlHorario.Items.FindByValue(horario) != null ? horario : "";

            foreach (ListItem opcion in listaEspecialidades.Items)
                opcion.Selected = medico.Especialidades.Any(especialidad => especialidad.Id.ToString() == opcion.Value);

            Session.Remove(clave);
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
