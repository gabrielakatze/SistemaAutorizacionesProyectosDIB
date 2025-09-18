<%@ Page Title="Bitácora" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Bitacora.aspx.vb" Inherits="autorizacionesDib.Bitacora" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">


    <%--<link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet">--%>

    <asp:Panel ID="panel" CssClass="panelSolicitud" runat="server">
        <div class="row py-5 px-5">
            <div class="col-md-6">
                <asp:Label ID="lbTitulo" runat="server" Text="Bitácora de Solicitud" Font-Bold="True" Font-Size="XX-Large" Visible="True"></asp:Label>
                <br />
            </div>
            <div class="col-md-6">
                <asp:Button ID="btn_regresar" runat="server" Text="Regresar" CssClass="btn btn-success boton-derecha" />
            </div>
        </div>
        <br />
        <asp:GridView ID="GridView1" runat="server" CssClass="table table-bordered table-striped table-hover" Width="500px" AutoGenerateColumns="False" Visible="False">
            <Columns>
                <asp:BoundField DataField="folio" HeaderText="Nombre" />
                <asp:BoundField DataField="titulo_proyecto" HeaderText="Proyecto" />
                <asp:BoundField DataField="dependencia_solicitante" HeaderText="Dependencia/UA" />
                <asp:TemplateField HeaderText="Costo">
                    <ItemTemplate>
                        <asp:TextBox ID="txtCosto" runat="server" Text='<%# Eval("costo") %>' CssClass="form-control" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="estatus_solicitud" HeaderText="Estatus" />
            </Columns>
        </asp:GridView>

        <asp:GridView ID="gvSolicitudes" runat="server" CssClass="table table-bordered table-striped table-hover centrar p-3" Width="80%" AutoGenerateColumns="False" DataSourceID="dataSolicitudes">
            <Columns>
                <asp:BoundField DataField="Folio" HeaderText="Folio" SortExpression="Folio" />
                <asp:BoundField DataField="Fecha Movimiento" HeaderText="Fecha Movimiento" SortExpression="Fecha Movimiento" />
                <asp:BoundField DataField="Usuario" HeaderText="Usuario" SortExpression="Usuario" />
                <asp:BoundField DataField="Estatus" HeaderText="Estatus" SortExpression="Estatus" />
                <asp:BoundField DataField="observaciones" HeaderText="observaciones" SortExpression="observaciones" Visible="False" />
            </Columns>
        </asp:GridView>
    </asp:Panel>
    <asp:SqlDataSource ID="dataSolicitudes" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT bitacora_solicitud.folio AS Folio, bitacora_solicitud.fecha_movimiento AS [Fecha Movimiento], cat_estatus_solicitud.descripcion AS Estatus, bitacora_solicitud.observaciones, usuarios.usuario FROM bitacora_solicitud INNER JOIN cat_estatus_solicitud ON bitacora_solicitud.tipo_movimiento = cat_estatus_solicitud.num_estatus INNER JOIN usuarios ON bitacora_solicitud.usuario = usuarios.num_registro WHERE (bitacora_solicitud.folio = @folio) ORDER BY Folio">
        <SelectParameters>
            <asp:SessionParameter Name="folio" SessionField="Folio" />
        </SelectParameters>
    </asp:SqlDataSource>

</asp:Content>
