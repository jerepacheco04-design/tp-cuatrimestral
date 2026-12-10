<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="ClinicaTurnos.Web.Inicio" %>
<asp:Content ID="contenido" ContentPlaceHolderID="ContenidoPrincipal" runat="server">
    <asp:Panel ID="pnlLogin" runat="server" CssClass="acceso">
        <div class="acceso-cabecera">
            <span class="marca-icono" aria-hidden="true">+</span>
            <h1>Iniciar sesión</h1>
        </div>
        <div class="campo">
            <asp:Label ID="lblUsuario" runat="server" AssociatedControlID="txtUsuario">Usuario o correo</asp:Label>
            <asp:TextBox ID="txtUsuario" runat="server" MaxLength="254" autocomplete="username" />
        </div>
        <div class="campo">
            <asp:Label ID="lblClave" runat="server" AssociatedControlID="txtClave">Contraseña</asp:Label>
            <asp:TextBox ID="txtClave" runat="server" TextMode="Password" MaxLength="100" />
        </div>
        <asp:Label ID="lblMensaje" runat="server" CssClass="aviso" role="status" />
        <asp:Button ID="btnIngresar" runat="server" Text="Ingresar" OnClick="btnIngresar_Click" />
        <asp:HyperLink ID="lnkRecuperarClave" runat="server" NavigateUrl="~/RecuperarClave.aspx" CssClass="recuperar-clave" Text="Olvidé mi contraseña" />
    </asp:Panel>
    <asp:Panel ID="pnlInicio" runat="server" Visible="false">
        <section class="bienvenida">
            <h1>Inicio</h1>
            <asp:Label ID="lblBienvenida" runat="server" />
            <p class="descripcion-inicio"><asp:Label ID="lblDescripcionInicio" runat="server" /></p>
        </section>
        <asp:Label ID="lblMensajeInicio" runat="server" CssClass="aviso" role="status" />
        <asp:PlaceHolder ID="pnlInicioGestion" runat="server">
            <ul class="accesos">
                <li><a href="Pacientes.aspx">
                    <span class="acceso-icono" aria-hidden="true">
                        <svg viewBox="0 0 24 24"><circle cx="12" cy="7" r="4" /><path d="M4 21v-2a4 4 0 0 1 4-4h8a4 4 0 0 1 4 4v2" /></svg>
                    </span>
                    <strong>Pacientes</strong>
                    <span>Fichas e historial de turnos</span>
                </a></li>
                <li><a href="Medicos.aspx">
                    <span class="acceso-icono" aria-hidden="true">
                        <svg viewBox="0 0 24 24"><path d="M5 3H3v6a5 5 0 0 0 10 0V3h-2M8 14v2a5 5 0 0 0 10 0v-3" /><circle cx="18" cy="10" r="3" /></svg>
                    </span>
                    <strong>Medicos</strong>
                    <span>Especialidades y horarios</span>
                </a></li>
                <li><a href="Turnos.aspx">
                    <span class="acceso-icono" aria-hidden="true">
                        <svg viewBox="0 0 24 24"><rect x="3" y="4" width="18" height="17" rx="2" /><path d="M8 2v4m8-4v4M3 10h18" /></svg>
                    </span>
                    <strong>Turnos</strong>
                    <span>Agenda y reprogramaciones</span>
                </a></li>
            </ul>
        </asp:PlaceHolder>
        <asp:HyperLink ID="lnkMiAgenda" runat="server" CssClass="boton" NavigateUrl="~/MiAgenda.aspx" Text="Mi agenda" />
    </asp:Panel>
</asp:Content>
