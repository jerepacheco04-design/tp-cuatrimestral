<%@ Page Title="Médico" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MedicoAlta.aspx.cs" Inherits="ClinicaTurnos.Web.MedicoAlta" %>
<asp:Content ID="contenido" ContentPlaceHolderID="ContenidoPrincipal" runat="server">
    <a href="Medicos.aspx">Volver a médicos</a>
    <h1><asp:Literal ID="litTitulo" runat="server" Text="Agregar médico" /></h1>
    <asp:Label ID="lblMensaje" runat="server" CssClass="aviso" role="alert" />
    <asp:PlaceHolder ID="phFaltaHorario" runat="server" Visible="false">
        <p>Falta un horario de trabajo. <a href="TurnoTrabajoAlta.aspx?desde=medico">Agregar horario</a></p>
    </asp:PlaceHolder>
    <asp:PlaceHolder ID="phFaltaEspecialidad" runat="server" Visible="false">
        <p>Falta una especialidad. <a href="EspecialidadAlta.aspx?desde=medico">Agregar especialidad</a></p>
    </asp:PlaceHolder>
    <asp:Panel ID="pnlFormulario" runat="server" CssClass="formulario formulario-columnas" DefaultButton="btnGuardar">
        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="txtMatricula" Text="Matrícula" />
            <asp:TextBox ID="txtMatricula" runat="server" MaxLength="30" />
        </div>
        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="txtNombre" Text="Nombre" />
            <asp:TextBox ID="txtNombre" runat="server" MaxLength="80" />
        </div>
        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="txtApellido" Text="Apellido" />
            <asp:TextBox ID="txtApellido" runat="server" MaxLength="80" />
        </div>
        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="txtEmail" Text="Correo electrónico" />
            <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" MaxLength="254" />
        </div>
        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="ddlHorario" Text="Horario de trabajo" />
            <asp:DropDownList ID="ddlHorario" runat="server" />
            <div>
                <asp:LinkButton ID="linkNuevoHorario" runat="server" Text="Nuevo horario" CommandArgument="TurnoTrabajoAlta.aspx"
                    CausesValidation="false" OnClick="AgregarOpcion_Click" />
            </div>
        </div>
        <fieldset class="campo-completo">
            <legend>Especialidades</legend>
            <asp:CheckBoxList ID="listaEspecialidades" runat="server" RepeatLayout="Flow" CssClass="especialidades-lista" />
            <div>
                <asp:LinkButton ID="linkNuevaEspecialidad" runat="server" Text="Nueva especialidad" CommandArgument="EspecialidadAlta.aspx"
                    CausesValidation="false" OnClick="AgregarOpcion_Click" />
            </div>
        </fieldset>
        <asp:Panel ID="pnlAcceso" runat="server" CssClass="campo-completo acceso-medico">
            <h3>Acceso del médico (opcional)</h3>
            <div class="campo">
                <asp:Label runat="server" AssociatedControlID="txtClaveMedico" Text="Contraseña (mínimo 12 caracteres)" />
                <asp:TextBox ID="txtClaveMedico" runat="server" TextMode="Password" MaxLength="100" autocomplete="new-password" />
            </div>
        </asp:Panel>
        <asp:Label ID="lblAcceso" runat="server" />
        <div class="acciones">
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
            <a href="Medicos.aspx" class="boton boton-secundario">Cancelar</a>
        </div>
    </asp:Panel>
</asp:Content>
