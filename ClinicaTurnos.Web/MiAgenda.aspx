<%@ Page Title="Mi agenda" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MiAgenda.aspx.cs" Inherits="ClinicaTurnos.Web.MiAgenda" %>
<asp:Content ID="contenido" ContentPlaceHolderID="ContenidoPrincipal" runat="server">
    <h1>Mi agenda</h1>
    <asp:Panel ID="pnlFiltro" runat="server" DefaultButton="btnBuscar" CssClass="filtros">
        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="txtFecha" Text="Fecha" />
            <asp:TextBox ID="txtFecha" runat="server" TextMode="Date" />
        </div>
        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="ddlEstado" Text="Estado" />
            <asp:DropDownList ID="ddlEstado" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Filtrar_Click">
                <asp:ListItem Text="Pendientes" Value="Pendiente" />
                <asp:ListItem Text="Revisados" Value="Revisado" />
                <asp:ListItem Text="Todos" Value="" Selected="True" />
            </asp:DropDownList>
        </div>
        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="ddlOrden" Text="Orden" />
            <asp:DropDownList ID="ddlOrden" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Filtrar_Click">
                <asp:ListItem Text="Mas antiguo primero" Value="Antiguo" />
                <asp:ListItem Text="Mas reciente primero" Value="Reciente" />
            </asp:DropDownList>
        </div>
        <div class="acciones-filtro">
            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="Filtrar_Click" />
            <asp:Button ID="btnLimpiarFiltros" runat="server" Text="Limpiar filtros" OnClick="LimpiarFiltros_Click" CssClass="boton-secundario" />
            <asp:Button ID="btnHoy" runat="server" Text="Pendientes de hoy" OnClick="PendientesHoy_Click" CssClass="boton-secundario" />
        </div>
    </asp:Panel>
    <asp:Label ID="lblMensaje" runat="server" CssClass="aviso" role="status" />
    <div class="tabla-contenedor">
        <asp:GridView ID="grilla" runat="server" CssClass="tabla" AutoGenerateColumns="false" EmptyDataText="No tenés turnos asignados." OnRowCommand="grilla_RowCommand">
            <Columns>
                <asp:BoundField DataField="Id" HeaderText="Número" />
                <asp:BoundField DataField="FechaHora" HeaderText="Fecha y hora" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                <asp:TemplateField HeaderText="Paciente">
                    <ItemTemplate><%#: Eval("Paciente.Apellido") %>, <%#: Eval("Paciente.Nombre") %></ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Especialidad">
                    <ItemTemplate><%#: Eval("Especialidad.Nombre") %></ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Estado">
                    <ItemTemplate>
                        <span class="estado" data-estado='<%#: Eval("EstadoVisible") %>'><%#: Eval("EstadoVisible") %></span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="MotivoConsulta" HeaderText="Motivo" />
                <asp:TemplateField HeaderText="Consulta">
                    <ItemTemplate>
                        <asp:LinkButton runat="server" Text="Ver consulta" CommandName="VerConsulta"
                            CommandArgument='<%# Eval("Id") %>' CausesValidation="false" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
