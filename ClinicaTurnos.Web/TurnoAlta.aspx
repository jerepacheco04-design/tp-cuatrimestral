<%@ Page Title="Agregar turno" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TurnoAlta.aspx.cs" Inherits="ClinicaTurnos.Web.TurnoAlta" %>
<asp:Content ID="contenido" ContentPlaceHolderID="ContenidoPrincipal" runat="server">
    <a href="Turnos.aspx">Volver al listado</a>
    <h1><asp:Literal ID="litTitulo" runat="server" Text="Agregar turno" /></h1>
    <asp:Label ID="lblTurnoActual" runat="server" />
    <asp:Label ID="lblMensaje" runat="server" CssClass="aviso" role="alert" />
    <asp:Panel ID="pnlFormulario" runat="server" DefaultButton="btnGuardar" CssClass="formulario-turno">
        <div class="campo campo-completo">
            <asp:Label runat="server" AssociatedControlID="ddlPaciente" Text="Paciente" />
            <asp:DropDownList ID="ddlPaciente" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlPaciente_SelectedIndexChanged" />
        </div>
        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="ddlEspecialidad" Text="Especialidad" />
            <asp:DropDownList ID="ddlEspecialidad" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlEspecialidad_SelectedIndexChanged" />
        </div>
        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="ddlMedico" Text="Médico" />
            <asp:DropDownList ID="ddlMedico" runat="server" Enabled="false" AutoPostBack="true" OnSelectedIndexChanged="ddlMedico_SelectedIndexChanged" />
        </div>
        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="txtFecha" Text="Fecha" />
            <asp:TextBox ID="txtFecha" runat="server" TextMode="Date" Enabled="false" AutoPostBack="true" OnTextChanged="ActualizarHorarios" />
        </div>
        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="ddlHora" Text="Hora de inicio" />
            <asp:DropDownList ID="ddlHora" runat="server" />
        </div>
        <asp:Panel ID="pnlSugerencias" runat="server" CssClass="campo campo-completo sugerencias" Visible="false">
            <asp:Label runat="server" AssociatedControlID="ddlSugerencia" Text="Sugerencias del medico" />
            <asp:DropDownList ID="ddlSugerencia" runat="server" />
            <asp:Button ID="btnUsarSugerencia" runat="server" Text="Usar sugerencia" CausesValidation="false" OnClick="btnUsarSugerencia_Click" CssClass="boton-secundario" />
        </asp:Panel>
        <div class="campo campo-completo">
            <asp:Label runat="server" AssociatedControlID="txtMotivo" Text="Motivo de consulta" />
            <asp:TextBox ID="txtMotivo" runat="server" TextMode="MultiLine" Rows="3" maxlength="500" />
        </div>
        <div class="acciones">
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
            <a href="Turnos.aspx" class="boton boton-secundario">Cancelar</a>
        </div>
    </asp:Panel>
</asp:Content>
