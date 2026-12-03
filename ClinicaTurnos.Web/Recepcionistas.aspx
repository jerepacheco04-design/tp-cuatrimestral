<%@ Page Title="Recepcionistas" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Recepcionistas.aspx.cs" Inherits="ClinicaTurnos.Web.Recepcionistas" %>
<asp:Content ID="contenido" ContentPlaceHolderID="ContenidoPrincipal" runat="server">
    <a href="Default.aspx">Volver al inicio</a>
    <h1>Agregar recepcionista</h1>
    <asp:Label ID="lblMensaje" runat="server" CssClass="aviso" role="status" />
    <asp:Panel ID="pnlFormulario" runat="server" DefaultButton="btnGuardar">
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
            <asp:Label runat="server" AssociatedControlID="txtUsuario" Text="Usuario" />
            <asp:TextBox ID="txtUsuario" runat="server" MaxLength="50" autocomplete="off" />
        </div>
        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="txtClave" Text="Contraseña inicial (mínimo 12 caracteres)" />
            <asp:TextBox ID="txtClave" runat="server" TextMode="Password" MaxLength="100" autocomplete="new-password" />
        </div>
        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="txtConfirmarClave" Text="Repetir contraseña" />
            <asp:TextBox ID="txtConfirmarClave" runat="server" TextMode="Password" MaxLength="100" autocomplete="new-password" />
        </div>
        <div class="acciones">
            <asp:Button ID="btnGuardar" runat="server" Text="Agregar recepcionista" OnClick="btnGuardar_Click" />
        </div>
    </asp:Panel>
</asp:Content>
