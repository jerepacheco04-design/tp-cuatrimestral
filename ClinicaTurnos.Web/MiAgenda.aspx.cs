using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web.UI.WebControls;
using ClinicaTurnos.Dominio;
using ClinicaTurnos.Negocio;

namespace ClinicaTurnos.Web
{
    public partial class MiAgenda : PaginaBase
    {
        protected override bool EsPaginaMedico { get { return true; } }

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
            txtFecha.Text = "";
            ddlEstado.SelectedValue = "";
            ddlOrden.SelectedValue = "Antiguo";
            CargarAgenda(null);
        }

        protected void Filtrar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
            lblMensaje.CssClass = "aviso";
            if (string.IsNullOrWhiteSpace(txtFecha.Text))
            {
                CargarAgenda(null);
                return;
            }

            DateTime fecha;
            if (!DateTime.TryParseExact(txtFecha.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out fecha))
            {
                lblMensaje.Text = "Elegí una fecha válida.";
                return;
            }

            CargarAgenda(fecha.Date);
        }

        protected void PendientesHoy_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
            lblMensaje.CssClass = "aviso";
            MostrarPendientesHoy();
        }

        protected void LimpiarFiltros_Click(object sender, EventArgs e)
        {
            txtFecha.Text = "";
            ddlEstado.SelectedValue = "";
            lblMensaje.Text = "";
            lblMensaje.CssClass = "aviso";
            CargarAgenda(null);
        }

        private void MostrarPendientesHoy()
        {
            DateTime hoy = DateTime.Today;
            txtFecha.Text = hoy.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            ddlEstado.SelectedValue = "Pendiente";
            ddlOrden.SelectedValue = "Antiguo";
            CargarAgenda(hoy);
        }

        protected void grilla_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "VerConsulta" || !int.TryParse(Convert.ToString(e.CommandArgument), out int turnoId))
                return;

            Response.Redirect("ConsultaTurno.aspx?id=" + turnoId);
        }

        private void CargarAgenda(DateTime? fecha)
        {
            try
            {
                IEnumerable<Turno> turnos = new TurnoNegocio().ListarDelMedico(UsuarioActual.MedicoId.Value, fecha);
                if (ddlEstado.SelectedValue == "Pendiente")
                    turnos = turnos.Where(turno => turno.EstaPendiente);
                else if (ddlEstado.SelectedValue == "Revisado")
                    turnos = turnos.Where(turno => turno.Estado == EstadoTurno.Revisado);

                if (ddlOrden.SelectedValue == "Reciente")
                    turnos = turnos.OrderByDescending(turno => turno.FechaHora).ThenByDescending(turno => turno.Id);

                grilla.DataSource = turnos;
                grilla.DataBind();
            }
            catch (SqlException)
            {
                lblMensaje.CssClass = "aviso";
                lblMensaje.Text = "No se pudo cargar la agenda. Intentá nuevamente más tarde.";
            }
        }
    }
}
