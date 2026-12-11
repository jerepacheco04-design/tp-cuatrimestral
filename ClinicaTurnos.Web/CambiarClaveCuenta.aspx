<%@ Page Title="Cambiar contraseña" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CambiarClaveCuenta.aspx.cs" Inherits="ClinicaTurnos.Web.CambiarClaveCuenta" %>
<asp:Content ID="contenido" ContentPlaceHolderID="ContenidoPrincipal" runat="server">
    <asp:HyperLink ID="linkVolver" runat="server" Text="Volver al listado" />
    <h1>Cambiar contraseña</h1>
    <asp:Label ID="lblCuenta" runat="server" CssClass="aviso" />
    <asp:Label ID="lblMensaje" runat="server" CssClass="aviso" role="alert" />
    <asp:Panel ID="pnlFormulario" runat="server" DefaultButton="btnGuardar" CssClass="formulario">
        <asp:ValidationSummary ID="resumen" runat="server" CssClass="resumen" HeaderText="Revisá los datos del formulario:" />
        <div class="campo">
            <asp:Label ID="lblClave" runat="server" AssociatedControlID="txtClave" Text="Nueva contraseña (mínimo 12 caracteres)" />
            <asp:TextBox ID="txtClave" runat="server" TextMode="Password" MaxLength="100" autocomplete="new-password" />
            <asp:RequiredFieldValidator ID="reqClave" runat="server" ControlToValidate="txtClave" ErrorMessage="Completá la nueva contraseña." Text="Campo obligatorio." Display="Dynamic" CssClass="validacion" />
        </div>
        <div class="campo">
            <asp:Label ID="lblConfirmarClave" runat="server" AssociatedControlID="txtConfirmarClave" Text="Repetir contraseña" />
            <asp:TextBox ID="txtConfirmarClave" runat="server" TextMode="Password" MaxLength="100" autocomplete="new-password" />
            <asp:RequiredFieldValidator ID="reqConfirmarClave" runat="server" ControlToValidate="txtConfirmarClave" ErrorMessage="Repetí la nueva contraseña." Text="Campo obligatorio." Display="Dynamic" CssClass="validacion" />
            <asp:CompareValidator ID="cmpClave" runat="server" ControlToValidate="txtConfirmarClave" ControlToCompare="txtClave" Operator="Equal" Type="String" ErrorMessage="Las contraseñas no coinciden." Text="Las contraseñas no coinciden." Display="Dynamic" CssClass="validacion" />
        </div>
        <div class="acciones">
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar contraseña" OnClick="btnGuardar_Click" />
            <asp:HyperLink ID="linkCancelar" runat="server" Text="Cancelar" CssClass="boton boton-secundario" />
        </div>
    </asp:Panel>
</asp:Content>