<%@ Page Title="Mi perfil" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MiPerfil.aspx.cs" Inherits="ClinicaTurnos.Web.MiPerfil" %>
<asp:Content ID="contenido" ContentPlaceHolderID="ContenidoPrincipal" runat="server">
    <a href="Default.aspx">Volver al inicio</a>
    <h1>Mi perfil</h1>
    <p>Correo: <asp:Label ID="lblUsuario" runat="server" /></p>
    <h2>Cambiar contraseña</h2>
    <asp:Label ID="lblMensaje" runat="server" CssClass="aviso" role="status" />
    <asp:Panel ID="pnlFormulario" runat="server" CssClass="formulario" DefaultButton="btnCambiar">
        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="txtClaveActual" Text="Contraseña actual" />
            <asp:TextBox ID="txtClaveActual" runat="server" TextMode="Password" MaxLength="100" autocomplete="current-password" />
        </div>
        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="txtClaveNueva" Text="Nueva contraseña (mínimo 12 caracteres)" />
            <asp:TextBox ID="txtClaveNueva" runat="server" TextMode="Password" MaxLength="100" autocomplete="new-password" />
        </div>
        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="txtConfirmarClave" Text="Repetir nueva contraseña" />
            <asp:TextBox ID="txtConfirmarClave" runat="server" TextMode="Password" MaxLength="100" autocomplete="new-password" />
        </div>
        <div class="acciones">
            <asp:Button ID="btnCambiar" runat="server" Text="Cambiar contraseña" OnClick="btnCambiar_Click" />
        </div>
    </asp:Panel>
</asp:Content>
