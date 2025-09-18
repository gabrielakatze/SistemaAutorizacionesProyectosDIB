<%@ Page Title="Lista Solicitudes" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="SolicitudesDependencias.aspx.vb" Inherits="autorizacionesDib.SolicitudesDependencias" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">


    <asp:Panel ID="Panel1" CssClass="panelSolicitud" runat="server">

        <div class="row py-5 px-5">
            <div class="col-md-6">
                <asp:Label ID="lblTitulo" runat="server" Text="Solicitudes de Dependencias/Facultades" Font-Bold="True" Font-Size="XX-Large" padding="10px"></asp:Label>
                <br />
            </div>
            <div class="col-md-6">
                <asp:Button ID="btn_regresar" runat="server" Text="Regresar" CssClass="btn btn-success boton-derecha" />
            </div>
        </div>

        <%--        <asp:GridView ID="gvSolicitudes0" runat="server" AutoGenerateColumns="False" CellPadding="4" DataSourceID="dataSolicitudesJefeDIB" Font-Names="Calibri" ForeColor="#333333" GridLines="None" Width="100%">
            <AlternatingRowStyle BackColor="White" />
            <Columns>
                <asp:BoundField DataField="Folio" HeaderText="Folio" SortExpression="Folio" />
                <asp:BoundField DataField="Proyecto" HeaderText="Proyecto" SortExpression="Proyecto" />
                <asp:BoundField DataField="Fecha Elaboración" HeaderText="Fecha Elaboración" SortExpression="Fecha Elaboración" />
                <asp:BoundField DataField="Dependencia" HeaderText="Dependencia" SortExpression="Dependencia" />
                <asp:BoundField DataField="Usuario" HeaderText="Usuario" SortExpression="Usuario" />
                <asp:BoundField DataField="Estatus" HeaderText="Estatus" SortExpression="Estatus" />
            </Columns>
            <EditRowStyle BackColor="#7C6F57" />
            <FooterStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White" />
            <PagerStyle BackColor="#666666" ForeColor="White" HorizontalAlign="Center" />
            <RowStyle BackColor="#E3EAEB" />
            <SelectedRowStyle BackColor="#C5BBAF" Font-Bold="True" ForeColor="#333333" />
            <SortedAscendingCellStyle BackColor="#F8FAFA" />
            <SortedAscendingHeaderStyle BackColor="#246B61" />
            <SortedDescendingCellStyle BackColor="#D4DFE1" />
            <SortedDescendingHeaderStyle BackColor="#15524A" />
        </asp:GridView>--%>


   <%--     <asp:GridView ID="gvSolicitudes" runat="server" AutoGenerateColumns="False" CellPadding="4" DataSourceID="dataSolicitudesTelematica" Font-Names="Calibri" ForeColor="#333333" GridLines="None" Width="100%" CssClass="table table-bordered table-striped table-hover">
            <AlternatingRowStyle BackColor="White" />
            <Columns>
                <asp:BoundField DataField="Folio" HeaderText="Folio" SortExpression="Folio"></asp:BoundField>
                <asp:BoundField DataField="Proyecto" HeaderText="Proyecto" SortExpression="Proyecto"></asp:BoundField>
                <asp:BoundField DataField="Fecha Elaboración" HeaderText="Fecha Elaboración" SortExpression="Fecha Elaboración"></asp:BoundField>
                <asp:BoundField DataField="Dependencia" HeaderText="Dependencia" SortExpression="Dependencia"></asp:BoundField>
                <asp:BoundField DataField="Usuario" HeaderText="Usuario" SortExpression="Usuario"></asp:BoundField>
                <asp:BoundField DataField="Estatus" HeaderText="Estatus" SortExpression="Estatus"></asp:BoundField>
            </Columns>
            <EditRowStyle BackColor="#7C6F57" />
            <FooterStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White" Font-Names="Calibri" Font-Overline="False" HorizontalAlign="Center" VerticalAlign="Middle" />
            <PagerStyle BackColor="#666666" ForeColor="White" HorizontalAlign="Center" />
            <RowStyle BackColor="#E3EAEB" />
            <SelectedRowStyle BackColor="#C5BBAF" Font-Bold="True" ForeColor="#333333" />
            <SortedAscendingCellStyle BackColor="#F8FAFA" />
            <SortedAscendingHeaderStyle BackColor="#246B61" />
            <SortedDescendingCellStyle BackColor="#D4DFE1" />
            <SortedDescendingHeaderStyle BackColor="#15524A" />
        </asp:GridView>--%>

        <asp:GridView ID="gvSolicitudesTelematica" CssClass="table table-bordered table-striped table-hover centrar p-3" Width="80%" runat="server" AutoGenerateColumns="False" DataSourceID="dataSolicitudesTelematica" AllowPaging="True" PageSize="6">
            <Columns>
                <asp:BoundField DataField="Folio" HeaderText="Folio" SortExpression="Folio" />
                <asp:BoundField DataField="Proyecto" HeaderText="Proyecto" SortExpression="Proyecto" />
                <asp:BoundField DataField="Fecha Elaboración" HeaderText="Fecha Elaboración" SortExpression="Fecha Elaboración" />
                <asp:BoundField DataField="Dependencia" HeaderText="Dependencia" SortExpression="Dependencia" />
                <asp:BoundField DataField="Usuario" HeaderText="Usuario" SortExpression="Usuario" />
                <asp:BoundField DataField="Estatus" HeaderText="Estatus" SortExpression="Estatus" />
                <asp:ButtonField ButtonType="Image" CommandName="Select" ImageUrl="~/Images/editar.png">
                    <FooterStyle Width="10px" />
                    <HeaderStyle Width="10px" />
                    <ItemStyle Width="10px" HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:ButtonField>
            </Columns>
            <PagerStyle HorizontalAlign="Center" VerticalAlign="Middle" />
        </asp:GridView>

        <asp:SqlDataSource ID="dataSolicitudesTelematica" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT solicitud.folio AS Folio, solicitud.titulo_proyecto AS Proyecto, solicitud.fecha_registro AS [Fecha Elaboración], cat_dependencias.descripcion AS Dependencia, usuarios.nombre AS Usuario, cat_estatus_solicitud.descripcion AS Estatus FROM solicitud INNER JOIN cat_dependencias ON solicitud.dependencia_solicitante = cat_dependencias.num_dependencia INNER JOIN usuarios ON solicitud.usuario_elabora = usuarios.num_registro INNER JOIN cat_estatus_solicitud ON solicitud.estatus_solicitud = cat_estatus_solicitud.num_estatus WHERE (solicitud.estatus_solicitud = 1) OR (solicitud.estatus_solicitud = 3) OR (solicitud.estatus_solicitud = 5) ORDER BY Folio DESC"></asp:SqlDataSource>

        <asp:GridView ID="gvSolicitudesJefeDIB" CssClass="table table-bordered table-hover centrar p-3" Width="80%" runat="server" AutoGenerateColumns="False" DataSourceID="dataSolicitudesJefeDIB" AllowPaging="True" PageSize="6">
            <Columns>
                <asp:BoundField DataField="Folio" HeaderText="Folio" SortExpression="Folio" />
                <asp:BoundField DataField="Proyecto" HeaderText="Proyecto" SortExpression="Proyecto" />
                <asp:BoundField DataField="Fecha Elaboración" HeaderText="Fecha Elaboración" SortExpression="Fecha Elaboración" />
                <asp:BoundField DataField="Dependencia" HeaderText="Dependencia" SortExpression="Dependencia" />
                <asp:BoundField DataField="Usuario" HeaderText="Usuario" SortExpression="Usuario" />
                <asp:BoundField DataField="Estatus" HeaderText="Estatus" SortExpression="Estatus" />
                <asp:ButtonField ButtonType="Image" CommandName="Select" ImageUrl="~/Images//editar.png">
                    <FooterStyle Width="10px" />
                    <HeaderStyle Width="10px" />
                    <ItemStyle Width="10px" HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:ButtonField>
            </Columns>
            <PagerStyle HorizontalAlign="Center" VerticalAlign="Middle" />
        </asp:GridView>

        <asp:SqlDataSource ID="dataSolicitudesJefeDIB" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT solicitud.folio AS Folio, solicitud.titulo_proyecto AS Proyecto, solicitud.fecha_registro AS [Fecha Elaboración], cat_dependencias.descripcion AS Dependencia, usuarios.nombre AS Usuario, cat_estatus_solicitud.descripcion AS Estatus FROM solicitud INNER JOIN cat_dependencias ON solicitud.dependencia_solicitante = cat_dependencias.num_dependencia INNER JOIN usuarios ON solicitud.usuario_elabora = usuarios.num_registro INNER JOIN cat_estatus_solicitud ON solicitud.estatus_solicitud = cat_estatus_solicitud.num_estatus WHERE (solicitud.estatus_solicitud = 2) OR (solicitud.estatus_solicitud = 4) OR (solicitud.estatus_solicitud = 6) OR (solicitud.estatus_solicitud = 7) ORDER BY Folio DESC"></asp:SqlDataSource>

        <asp:Label ID="lblUsuario" runat="server" Visible="False"></asp:Label>
        <asp:Label ID="lblTipoUsuario" runat="server" Visible="False"></asp:Label>
        <asp:Label ID="lblNumRegistroUsuario" runat="server" Visible="False"></asp:Label>

        <br />
    </asp:Panel>


</asp:Content>
