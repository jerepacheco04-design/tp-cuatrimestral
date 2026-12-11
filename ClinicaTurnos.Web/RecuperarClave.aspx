<%@ Page Title="Recuperar contraseña" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="RecuperarClave.aspx.cs" Inherits="ClinicaTurnos.Web.RecuperarClave" %>
<asp:Content ID="contenido" ContentPlaceHolderID="ContenidoPrincipal" runat="server">
    <asp:HyperLink ID="linkVolver" runat="server" NavigateUrl="~/Default.aspx" Text="Volver al inicio" />
    <asp:Panel ID="pnlCodigo" runat="server" CssClass="acceso" DefaultButton="btnCambiar">
        <div class="acceso-cabecera">
            <h1>Recuperar contraseña</h1>
        </div>
        <div class="campo">
            <asp:Label ID="lblCodigo" runat="server" AssociatedControlID="txtCodigo" Text="Codigo de recuperacion del administrador" />
            <asp:TextBox ID="txtCodigo" runat="server" TextMode="Password" MaxLength="512" autocomplete="off" />
        </div>
        <div class="campo">
            <asp:Label ID="lblClaveNueva" runat="server" AssociatedControlID="txtClaveNueva" Text="Nueva contraseña (minimo 12 caracteres)" />
            <asp:TextBox ID="txtClaveNueva" runat="server" TextMode="Password" MaxLength="100" autocomplete="new-password" />
        </div>
        <div class="campo">
            <asp:Label ID="lblConfirmarClave" runat="server" AssociatedControlID="txtConfirmarClave" Text="Repetir contraseña" />
            <asp:TextBox ID="txtConfirmarClave" runat="server" TextMode="Password" MaxLength="100" autocomplete="new-password" />
        </div>
        <asp:Label ID="lblMensajeCodigo" runat="server" CssClass="aviso" role="status" />
        <asp:Button ID="btnCambiar" runat="server" Text="Cambiar contraseña" OnClick="btnCambiar_Click" />
    </asp:Panel>
</asp:Content>
