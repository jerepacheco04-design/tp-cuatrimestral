<%@ Page Title="Recepcionistas" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Recepcionistas.aspx.cs" Inherits="ClinicaTurnos.Web.Recepcionistas" %>
<asp:Content ID="contenido" ContentPlaceHolderID="ContenidoPrincipal" runat="server">
    <a href="Default.aspx">Volver al inicio</a>
    <h1><asp:Literal ID="litTitulo" runat="server" Text="Cuentas de recepción" /></h1>
    <asp:Label ID="lblMensaje" runat="server" CssClass="aviso" role="status" />
    <asp:Panel ID="pnlFormulario" runat="server" DefaultButton="btnGuardar" CssClass="formulario formulario-columnas">
        <h2><asp:Literal ID="litSubtitulo" runat="server" Text="Agregar recepcionista" /></h2>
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
        <asp:Panel ID="pnlClave" runat="server">
            <div class="campo">
                <asp:Label runat="server" AssociatedControlID="txtClave" Text="Contraseña inicial (mínimo 12 caracteres)" />
                <asp:TextBox ID="txtClave" runat="server" TextMode="Password" MaxLength="100" autocomplete="new-password" />
            </div>
            <div class="campo">
                <asp:Label runat="server" AssociatedControlID="txtConfirmarClave" Text="Repetir contraseña" />
                <asp:TextBox ID="txtConfirmarClave" runat="server" TextMode="Password" MaxLength="100" autocomplete="new-password" />
            </div>
        </asp:Panel>
        <div class="acciones">
            <asp:Button ID="btnGuardar" runat="server" Text="Agregar recepcionista" OnClick="btnGuardar_Click" />
            <asp:HyperLink ID="linkCancelar" runat="server" NavigateUrl="~/Recepcionistas.aspx" Text="Cancelar" Visible="false" />
        </div>
    </asp:Panel>
    <h2>Listado de cuentas</h2>
    <div class="tabla-contenedor">
        <asp:GridView ID="grilla" runat="server" AutoGenerateColumns="false" CssClass="tabla" EmptyDataText="No hay cuentas de recepción cargadas." OnRowCommand="grilla_RowCommand">
            <Columns>
                <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                <asp:BoundField DataField="Apellido" HeaderText="Apellido" />
                <asp:BoundField DataField="NombreUsuario" HeaderText="Usuario" />
                <asp:BoundField DataField="Email" HeaderText="Correo electrónico" />
                <asp:TemplateField HeaderText="Estado">
                    <ItemTemplate><%# (bool)Eval("Activo") ? "Activa" : "Inactiva" %></ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Acciones">
                    <ItemTemplate>
                        <asp:LinkButton ID="linkModificar" runat="server" Text="Modificar" CommandName="Modificar" CommandArgument='<%# Eval("Id") %>' CausesValidation="false" />
                        <asp:HyperLink ID="linkClave" runat="server" Text="Cambiar contraseña" NavigateUrl='<%# "CambiarClaveCuenta.aspx?tipo=recepcionista&id=" + Eval("Id") %>' />
                        <asp:LinkButton ID="linkEstado" runat="server"
                            Text='<%# (bool)Eval("Activo") ? "Desactivar" : "Reactivar" %>'
                            CommandName='<%# (bool)Eval("Activo") ? "Desactivar" : "Reactivar" %>'
                            CommandArgument='<%# Eval("Id") %>' CausesValidation="false"
                            OnClientClick='<%# ConfirmarEstado(Eval("Activo")) %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
