using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using ClinicaTurnos.Dominio;
using ClinicaTurnos.Negocio;

namespace ClinicaTurnos.Web
{
    public partial class RecuperarClave : PaginaBase
    {
        private const string ClaveSesionMedico = "RecuperacionMedicoId";
        private const string ClaveSesionCodigo = "RecuperacionCodigo";
        private const string ClaveSesionVencimiento = "RecuperacionVencimiento";
        private const string ClaveSesionIntentos = "RecuperacionIntentos";

        protected override bool RequiereSesion { get { return false; } }

        protected void btnSolicitar_Click(object sender, EventArgs e)
        {
            lblMensajeSolicitud.Text = "";
            Page.Validate("Solicitud");
            if (!Page.IsValid)
                return;

            try
            {
                Usuario medico = new UsuarioNegocio().BuscarMedicoPorCorreo(txtCorreo.Text);
                if (medico == null || !medico.MedicoId.HasValue)
                {
                    lblMensajeSolicitud.Text = "No encontramos un médico activo con una cuenta asociada a ese correo.";
                    return;
                }

                LimpiarRecuperacion();
                string codigo = GenerarCodigo();
                Session[ClaveSesionMedico] = medico.MedicoId.Value;
                Session[ClaveSesionCodigo] = codigo;
                Session[ClaveSesionVencimiento] = DateTime.UtcNow.AddMinutes(10);
                Session[ClaveSesionIntentos] = 0;
                lblCodigoPrueba.Text = Server.HtmlEncode(codigo);
                lblMensajeCodigo.Text = "";
                pnlSolicitud.Visible = false;
                pnlCodigo.Visible = true;
            }
            catch (ArgumentException ex)
            {
                lblMensajeSolicitud.Text = Server.HtmlEncode(ex.Message);
            }
            catch (SqlException)
            {
                lblMensajeSolicitud.Text = "No se pudo buscar la cuenta. Intentá nuevamente.";
            }
        }

        protected void btnCambiar_Click(object sender, EventArgs e)
        {
            lblMensajeCodigo.Text = "";
            Page.Validate("Cambio");
            if (!Page.IsValid)
                return;

            int medicoId;
            string codigo;
            DateTime vencimiento;
            if (!EstadoRecuperacionValido(out medicoId, out codigo, out vencimiento) || DateTime.UtcNow > vencimiento)
            {
                LimpiarRecuperacion();
                pnlCodigo.Visible = false;
                pnlSolicitud.Visible = true;
                lblMensajeSolicitud.Text = "El código de prueba venció. Volvé a iniciar el proceso.";
                return;
            }

            if (!string.Equals(txtCodigo.Text.Trim(), codigo, StringComparison.Ordinal))
            {
                int intentos = Session[ClaveSesionIntentos] is int ? (int)Session[ClaveSesionIntentos] : 0;
                intentos++;
                if (intentos >= 5)
                {
                    LimpiarRecuperacion();
                    pnlCodigo.Visible = false;
                    pnlSolicitud.Visible = true;
                    lblMensajeSolicitud.Text = "Se agotaron los intentos. Volvé a iniciar el proceso.";
                    return;
                }

                Session[ClaveSesionIntentos] = intentos;
                lblMensajeCodigo.Text = "El código no es correcto. Revisalo e intentá nuevamente.";
                return;
            }

            if (!string.Equals(txtClaveNueva.Text, txtConfirmarClave.Text, StringComparison.Ordinal))
            {
                lblMensajeCodigo.Text = "Las contraseñas no coinciden.";
                return;
            }

            try
            {
                new UsuarioNegocio().RestablecerClaveMedico(medicoId, txtClaveNueva.Text);
                LimpiarRecuperacion();
                Session["MensajeAcceso"] = "La contraseña se cambió correctamente. Ya podés iniciar sesión.";
                Response.Redirect("~/Default.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (ArgumentException ex)
            {
                lblMensajeCodigo.Text = Server.HtmlEncode(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                LimpiarRecuperacion();
                pnlCodigo.Visible = false;
                pnlSolicitud.Visible = true;
                lblMensajeSolicitud.Text = Server.HtmlEncode(ex.Message);
            }
            catch (SqlException)
            {
                lblMensajeCodigo.Text = "No se pudo cambiar la contraseña. Intentá nuevamente.";
            }
        }

        private bool EstadoRecuperacionValido(out int medicoId, out string codigo, out DateTime vencimiento)
        {
            medicoId = 0;
            codigo = null;
            vencimiento = DateTime.MinValue;
            if (!(Session[ClaveSesionMedico] is int) || !(Session[ClaveSesionCodigo] is string) ||
                !(Session[ClaveSesionVencimiento] is DateTime))
                return false;

            medicoId = (int)Session[ClaveSesionMedico];
            codigo = (string)Session[ClaveSesionCodigo];
            vencimiento = (DateTime)Session[ClaveSesionVencimiento];
            return medicoId > 0;
        }

        private string GenerarCodigo()
        {
            byte[] datos = new byte[4];
            using (RandomNumberGenerator generador = RandomNumberGenerator.Create())
                generador.GetBytes(datos);
            return (100000 + BitConverter.ToUInt32(datos, 0) % 900000).ToString("D6");
        }

        private void LimpiarRecuperacion()
        {
            Session.Remove(ClaveSesionMedico);
            Session.Remove(ClaveSesionCodigo);
            Session.Remove(ClaveSesionVencimiento);
            Session.Remove(ClaveSesionIntentos);
        }
    }
}
