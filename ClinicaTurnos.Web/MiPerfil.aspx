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
    <asp:Panel ID="pnlRecuperacion" runat="server" CssClass="formulario" DefaultButton="btnGenerarCodigo" Visible="false">
        <h2>Codigo de recuperacion</h2>
        <div class="campo">
            <asp:Label ID="lblClaveCodigo" runat="server" AssociatedControlID="txtClaveCodigo" Text="Contraseña actual" />
            <asp:TextBox ID="txtClaveCodigo" runat="server" TextMode="Password" MaxLength="100" autocomplete="current-password" />
        </div>
        <asp:Label ID="lblMensajeCodigo" runat="server" CssClass="aviso" role="status" />
        <asp:Button ID="btnGenerarCodigo" runat="server" Text="Generar codigo" OnClick="btnGenerarCodigo_Click" />
        <asp:Panel ID="pnlCodigoGenerado" runat="server" Visible="false" EnableViewState="false">
            <div class="campo">
                <asp:Label ID="lblCodigoGenerado" runat="server" AssociatedControlID="txtCodigoGenerado" Text="Guarda este codigo en un lugar privado." />
                <asp:TextBox ID="txtCodigoGenerado" runat="server" ReadOnly="true" EnableViewState="false" />
            </div>
        </asp:Panel>
    </asp:Panel>
</asp:Content>
