<%@ Page Title="Médicos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Medicos.aspx.cs" Inherits="ClinicaTurnos.Web.Medicos" %>
<asp:Content ID="contenido" ContentPlaceHolderID="ContenidoPrincipal" runat="server">
    <div class="encabezado-pagina">
        <h1>Médicos</h1>
        <a href="MedicoAlta.aspx" class="boton">Agregar médico</a>
    </div>
    <asp:Panel ID="pnlFiltro" runat="server" DefaultButton="btnBuscar" CssClass="filtros filtros-listado">
        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="ddlEspecialidad" Text="Especialidad" />
            <asp:DropDownList ID="ddlEspecialidad" runat="server">
                <asp:ListItem Text="Todas" Value="" />
            </asp:DropDownList>
        </div>
        <div class="acciones-filtro">
            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="Filtrar_Click" />
            <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" OnClick="Filtrar_Click" CssClass="boton-secundario" />
        </div>
    </asp:Panel>
    <asp:Label ID="lblMensaje" runat="server" CssClass="aviso" role="status" />
    <div class="tabla-contenedor">
        <asp:GridView ID="grilla" runat="server" AutoGenerateColumns="false" CssClass="tabla" ShowHeaderWhenEmpty="true" OnRowCommand="grilla_RowCommand">
            <Columns>
                <asp:BoundField DataField="Matricula" HeaderText="Matrícula" />
                <asp:BoundField DataField="Apellido" HeaderText="Apellido" />
                <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                <asp:BoundField DataField="Email" HeaderText="Correo electrónico" />
                <asp:TemplateField HeaderText="Horario de trabajo">
                    <ItemTemplate><%#: Eval("TurnoTrabajo.Nombre") %></ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Especialidades">
                    <ItemTemplate><%#: MostrarEspecialidades(Eval("Especialidades")) %></ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Estado">
                    <ItemTemplate>
                        <span class='<%# (bool)Eval("Activo") ? "estado estado-activo" : "estado" %>'><%# (bool)Eval("Activo") ? "Activo" : "Inactivo" %></span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Acciones">
                    <ItemTemplate>
                        <asp:HyperLink ID="linkModificar" runat="server" Text="Modificar" NavigateUrl='<%# "MedicoAlta.aspx?id=" + Eval("Id") %>' />
                        <asp:HyperLink ID="linkClave" runat="server" Text="Cambiar contraseña" Visible='<%# PuedeCambiarClave(Eval("NombreUsuario")) %>' NavigateUrl='<%# "CambiarClaveCuenta.aspx?tipo=medico&id=" + Eval("Id") %>' />
                        <asp:LinkButton ID="linkEstado" runat="server"
                            CssClass='<%# (bool)Eval("Activo") ? "accion-peligro" : "" %>'
                            Text='<%# (bool)Eval("Activo") ? "Dar de baja" : "Reactivar" %>'
                            CommandName='<%# (bool)Eval("Activo") ? "DarDeBaja" : "Reactivar" %>'
                            CommandArgument='<%# Eval("Id") %>' CausesValidation="false" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
