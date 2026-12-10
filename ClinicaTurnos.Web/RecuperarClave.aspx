<%@ Page Title="Recuperar contraseña" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="RecuperarClave.aspx.cs" Inherits="ClinicaTurnos.Web.RecuperarClave" %>
<asp:Content ID="contenido" ContentPlaceHolderID="ContenidoPrincipal" runat="server">
    <asp:HyperLink ID="linkVolver" runat="server" NavigateUrl="~/Default.aspx" Text="Volver al inicio" />
    <asp:Panel ID="pnlSolicitud" runat="server" CssClass="acceso">
        <div class="acceso-cabecera">
            <h1>Recuperar contraseña</h1>
            <p>Ingresá el correo de tu cuenta de médico.</p>
            <p>Esta función es una simulación para el trabajo: no se envían correos. Si la cuenta existe, el código de prueba aparece en pantalla.</p>
        </div>
        <div class="campo">
            <asp:Label ID="lblCorreo" runat="server" AssociatedControlID="txtCorreo" Text="Correo electrónico" />
            <asp:TextBox ID="txtCorreo" runat="server" TextMode="Email" MaxLength="254" autocomplete="email" />
            <asp:RequiredFieldValidator ID="reqCorreo" runat="server" ControlToValidate="txtCorreo" ValidationGroup="Solicitud" ErrorMessage="Ingresá el correo electrónico." Text="Campo obligatorio." Display="Dynamic" CssClass="validacion" />
        </div>
        <asp:Label ID="lblMensajeSolicitud" runat="server" CssClass="aviso" role="status" />
        <asp:Button ID="btnSolicitar" runat="server" Text="Validar correo" ValidationGroup="Solicitud" OnClick="btnSolicitar_Click" />
    </asp:Panel>
    <asp:Panel ID="pnlCodigo" runat="server" CssClass="acceso" Visible="false">
        <div class="acceso-cabecera">
            <h1>Confirmar cuenta</h1>
            <p>Ingresá el código de prueba para elegir una contraseña nueva. El código vence en 10 minutos.</p>
        </div>
        <div class="campo">
            <asp:Label ID="lblCodigoPruebaTitulo" runat="server" Text="Código de prueba (simulación)" />
            <asp:Label ID="lblCodigoPrueba" runat="server" CssClass="aviso" />
        </div>
        <div class="campo">
            <asp:Label ID="lblCodigo" runat="server" AssociatedControlID="txtCodigo" Text="Ingresá el código" />
            <asp:TextBox ID="txtCodigo" runat="server" MaxLength="6" autocomplete="one-time-code" />
            <asp:RequiredFieldValidator ID="reqCodigo" runat="server" ControlToValidate="txtCodigo" ValidationGroup="Cambio" ErrorMessage="Ingresá el código de prueba." Text="Campo obligatorio." Display="Dynamic" CssClass="validacion" />
        </div>
        <div class="campo">
            <asp:Label ID="lblClaveNueva" runat="server" AssociatedControlID="txtClaveNueva" Text="Nueva contraseña (mínimo 12 caracteres)" />
            <asp:TextBox ID="txtClaveNueva" runat="server" TextMode="Password" MaxLength="100" autocomplete="new-password" />
            <asp:RequiredFieldValidator ID="reqClaveNueva" runat="server" ControlToValidate="txtClaveNueva" ValidationGroup="Cambio" ErrorMessage="Ingresá una nueva contraseña." Text="Campo obligatorio." Display="Dynamic" CssClass="validacion" />
        </div>
        <div class="campo">
            <asp:Label ID="lblConfirmarClave" runat="server" AssociatedControlID="txtConfirmarClave" Text="Repetir contraseña" />
            <asp:TextBox ID="txtConfirmarClave" runat="server" TextMode="Password" MaxLength="100" autocomplete="new-password" />
            <asp:RequiredFieldValidator ID="reqConfirmarClave" runat="server" ControlToValidate="txtConfirmarClave" ValidationGroup="Cambio" ErrorMessage="Repetí la nueva contraseña." Text="Campo obligatorio." Display="Dynamic" CssClass="validacion" />
            <asp:CompareValidator ID="cmpClave" runat="server" ControlToValidate="txtConfirmarClave" ControlToCompare="txtClaveNueva" ValidationGroup="Cambio" Operator="Equal" Type="String" ErrorMessage="Las contraseñas no coinciden." Text="Las contraseñas no coinciden." Display="Dynamic" CssClass="validacion" />
        </div>
        <asp:Label ID="lblMensajeCodigo" runat="server" CssClass="aviso" role="status" />
        <div class="acciones">
            <asp:Button ID="btnCambiar" runat="server" Text="Cambiar contraseña" ValidationGroup="Cambio" OnClick="btnCambiar_Click" />
            <asp:HyperLink ID="linkCancelar" runat="server" NavigateUrl="~/Default.aspx" Text="Cancelar" CssClass="boton boton-secundario" />
        </div>
    </asp:Panel>
</asp:Content>
