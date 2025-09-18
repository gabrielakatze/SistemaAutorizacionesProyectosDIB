<%@ Page Title="Solicitudes" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="PanelSolicitudes.aspx.vb" Inherits="autorizacionesDib.PanelSolicitudes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">


    <asp:Panel ID="panel" CssClass="panelSolicitud" runat="server">

        <div class="row py-5 px-5">
            <div class="col-md-6">
                <asp:Label ID="lbTitulo" runat="server" Text="Solicitudes" Font-Bold="True" Font-Size="XX-Large" padding="10px"></asp:Label>
                <br />
            </div>
            <div class="col-md-6">
                <asp:Button ID="btn_regresar" runat="server" Text="Regresar" CssClass="btn btn-success boton-derecha" />
            </div>
        </div>
        <asp:GridView ID="gvSolicitudes" OnRowDataBound="gvSolicitudes_RowDataBound" CssClass="table table-bordered table-striped table-hover centrar p-3" Width="80%" runat="server" AutoGenerateColumns="False" DataSourceID="dataSolicitudesDependencia" Visible ="False" AllowPaging="True" PageSize="6">
            <Columns>
                <asp:BoundField DataField="Folio" HeaderText="Folio" SortExpression="Folio" />
                <asp:BoundField DataField="Fecha Movimiento" HeaderText="Fecha Movimiento" SortExpression="Fecha Movimiento" />
                <asp:BoundField DataField="Usuario" HeaderText="Usuario" SortExpression="Usuario" />
                <asp:BoundField DataField="Estatus" HeaderText="Estatus" SortExpression="Estatus" />
                <asp:BoundField DataField="Observaciones" HeaderText="Observaciones" SortExpression="Observaciones" Visible="False" />
                <asp:ButtonField ButtonType="Image" CommandName="Select" ImageUrl="~/Images/lupa.png">
                    <FooterStyle Width="10px" />
                    <HeaderStyle Width="10px" />
                    <ItemStyle Width="10px" HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:ButtonField>
            </Columns>
            <PagerStyle HorizontalAlign="Center" VerticalAlign="Middle" />
        </asp:GridView>

        <asp:SqlDataSource ID="dataSolicitudesDependencia" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="WITH UltimosMovimientos AS (SELECT folio, MAX(fecha_movimiento) AS UltimaFecha FROM bitacora_solicitud GROUP BY folio) SELECT bs.folio AS Folio, bs.fecha_movimiento AS [Fecha Movimiento], u.usuario AS Usuario, ces.descripcion AS Estatus, bs.observaciones AS Observaciones, bs.id_usuario_solicitud FROM bitacora_solicitud AS bs INNER JOIN usuarios AS u ON bs.usuario = u.num_registro INNER JOIN cat_estatus_solicitud AS ces ON bs.tipo_movimiento = ces.num_estatus INNER JOIN UltimosMovimientos AS um ON bs.folio = um.folio AND bs.fecha_movimiento = um.UltimaFecha WHERE (bs.id_usuario_solicitud = @id_usuario_solicitud) ORDER BY Folio DESC">
            <SelectParameters>
                <asp:ControlParameter Name="usuario" ControlID="lblNumRegistroUsuario" PropertyName="Text" />
                <asp:ControlParameter ControlID="lblNumRegistroUsuario" Name="id_usuario_solicitud" PropertyName="Text" />
            </SelectParameters>
        </asp:SqlDataSource>
       
        <br />
        <asp:GridView ID="gvSolicitudesGeneral" CssClass="table table-bordered table-striped table-hover centrar p-3" runat="server" OnRowDataBound="gvSolicitudesGeneral_RowDataBound" AllowPaging="True" AutoGenerateColumns="False" DataSourceID="dataSolicitudesGeneral" PageSize="6" Width="80%">
            <Columns>
                <asp:BoundField DataField="Folio" HeaderText="Folio" SortExpression="Folio" />
                <asp:BoundField DataField="Fecha Movimiento" HeaderText="Fecha Movimiento" SortExpression="Fecha Movimiento" />
                <asp:BoundField DataField="Usuario" HeaderText="Usuario" SortExpression="Usuario" />
                <asp:BoundField DataField="Estatus" HeaderText="Estatus" SortExpression="Estatus" />
                <asp:BoundField DataField="Observaciones" HeaderText="Observaciones" SortExpression="Observaciones" Visible="False" />
                <asp:ButtonField ButtonType="Image" CommandName="Select" ImageUrl="~/Images/lupa.png">
                <FooterStyle Width="10px" />
                <HeaderStyle Width="10px" />
                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="10px" />
                </asp:ButtonField>
                <asp:BoundField DataField="id_usuario_solicitud" HeaderText="id_usuario_solicitud" SortExpression="id_usuario_solicitud" Visible="False" />
            </Columns>
            <PagerStyle HorizontalAlign="Center" VerticalAlign="Middle" />
        </asp:GridView>

        <asp:SqlDataSource ID="dataSolicitudesGeneral" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="WITH UltimosMovimientos AS (SELECT folio, MAX(fecha_movimiento) AS UltimaFecha FROM bitacora_solicitud GROUP BY folio) SELECT bs.folio AS Folio, bs.fecha_movimiento AS [Fecha Movimiento], u.usuario AS Usuario, ces.descripcion AS Estatus, bs.observaciones AS Observaciones, bs.id_usuario_solicitud FROM bitacora_solicitud AS bs INNER JOIN usuarios AS u ON bs.usuario = u.num_registro INNER JOIN cat_estatus_solicitud AS ces ON bs.tipo_movimiento = ces.num_estatus INNER JOIN UltimosMovimientos AS um ON bs.folio = um.folio AND bs.fecha_movimiento = um.UltimaFecha ORDER BY Folio DESC"></asp:SqlDataSource>
        <br />
        <asp:Panel ID="panelAuxiliares" runat="server" Visible="False">
            <asp:Label ID="lblUsuario" runat="server"></asp:Label>
            <asp:Label ID="lblNumRegistroUsuario" runat="server"></asp:Label>
            <asp:Label ID="lblTipoUsuario" runat="server"></asp:Label>
            <asp:Label ID="lblFolioSeleccionado" runat="server" Visible="False"></asp:Label>
        </asp:Panel>
       
        <asp:SqlDataSource ID="dataSolicitudSeleccionada" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT bitacora_solicitud.folio AS Folio, bitacora_solicitud.fecha_movimiento AS [Fecha Movimiento], usuarios.usuario AS Usuario, cat_estatus_solicitud.descripcion AS Estatus, bitacora_solicitud.observaciones AS Observaciones FROM bitacora_solicitud INNER JOIN usuarios ON bitacora_solicitud.usuario = usuarios.num_registro INNER JOIN cat_estatus_solicitud ON bitacora_solicitud.tipo_movimiento = cat_estatus_solicitud.num_estatus WHERE (bitacora_solicitud.folio = @folio) ORDER BY [Fecha Movimiento] DESC">
            <SelectParameters>
                <asp:ControlParameter ControlID="lblFolioSeleccionado" Name="folio" PropertyName="Text" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="dataInformacionSolicitud" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT solicitud.folio, solicitud.fecha_registro, cat_dependencias.descripcion AS dependencia, usuarios.usuario, solicitud.planteamiento, solicitud.justificacion, solicitud.archivo_cotizacion_base, solicitud.archivo_cotizacion_subasta1, solicitud.archivo_cotizacion_subasta2, solicitud.proveedor, solicitud.costo, solicitud.estatus_solicitud, solicitud.observaciones_jdib, solicitud.observaciones_jtel, solicitud.motivo_rechazo, solicitud.observacion_rechazo, solicitud.titulo_proyecto, solicitud.archivo_planteamiento, solicitud.archivo_justificacion, solicitud.aspectos_tecnicos, solicitud.archivo_aspectos_tecnicos, solicitud.equipos_servicios, solicitud.archivo_equipos_servicios, solicitud.archivo_oficio_obsolescencia, solicitud.archivo_cotizacion_vobo, solicitud.cadena_SHA, solicitud.cadena_MD5 FROM solicitud INNER JOIN cat_dependencias ON solicitud.dependencia_solicitante = cat_dependencias.num_dependencia INNER JOIN usuarios ON solicitud.usuario_elabora = usuarios.num_registro WHERE (solicitud.folio = @folio)">
            <SelectParameters>
                <asp:ControlParameter ControlID="lblFolioSeleccionado" Name="folio" PropertyName="Text" />
            </SelectParameters>
        </asp:SqlDataSource>
        <br />

        <asp:Panel ID="pnlModal" runat="server" CssClass="modal-panel" Visible="False">
            <div class="modal-content">
                <span class="close-button" onclick="ocultarModal();">&times;</span>
                <%--<iframe id="pdfViewer" runat="server" class="pdf-viewer" ></iframe>--%>
                <br />
                <asp:GridView ID="gvSolicitudSeleccionada" runat="server" OnRowDataBound="gvSolicitudSeleccionada_RowDataBound" CssClass="table table-bordered table-striped table-hover centrar p-3" Width="80%" AutoGenerateColumns="False" DataSourceID="dataSolicitudSeleccionada">
                    <Columns>
                        <asp:BoundField DataField="Folio" HeaderText="Folio" SortExpression="Folio" />
                        <asp:BoundField DataField="Fecha Movimiento" HeaderText="Fecha Movimiento" SortExpression="Fecha Movimiento" />
                        <asp:BoundField DataField="Usuario" HeaderText="Usuario" SortExpression="Usuario" />
                        <asp:BoundField DataField="Estatus" HeaderText="Estatus" SortExpression="Estatus" />
                        <asp:BoundField DataField="Observaciones" HeaderText="Observaciones" SortExpression="Observaciones" />
                    </Columns>
                </asp:GridView>
                <br />

                <asp:HyperLink ID="hlDocumento" runat="server" Target="_blank" CssClass="btn btn-primary" Visible="False" Font-Bold="True">
Ver Documento VoBo
                </asp:HyperLink>
                <br />

            </div>
        </asp:Panel>

    </asp:Panel>

    <script type="text/javascript">
        function mostrarModal() {
            // Cambia el display del Panel (modal) y carga el PDF
            document.getElementById('<%= pnlModal.ClientID %>').style.display = 'flex';
            document.getElementById('<%= gvSolicitudSeleccionada.ClientID %>').style.display = 'block';
        }

        function ocultarModal() {
            document.getElementById('<%= pnlModal.ClientID %>').style.display = 'none';
            // Opcional: Limpiar o ocultar la segunda GridView al cerrar el modal
            document.getElementById('<%= gvSolicitudSeleccionada.ClientID %>').style.display = 'none';
        }
    </script>

    <%--<style type="text/css">
        .estatus-1 {
            background-color: #FFF3CD;
        }
        /* En revisión - Jefe Telemática (Amarillo claro) */
        .estatus-2 {
            background-color: #FFE0B2;
        }
        /* En revisión - Jefe DIB (Naranja claro) */
        .estatus-3 {
            background-color: #C8E6C9;
        }
        /* Aprobado - Jefe Telemática (Verde claro) */
        .estatus-4 {
            background-color: #A5D6A7;
        }
        /* Aprobado - Jefe DIB (Verde más intenso) */
        .estatus-5 {
            background-color: #FFCDD2;
        }
        /* Observaciones - Jefe Telemática (Rojo claro) */
        .estatus-6 {
            background-color: #EF9A9A;
        }
        /* Observaciones - Jefe DIB (Rojo más intenso) */
        .estatus-7 {
            background-color: #B71C1C;
            color: white;
        }
        /* Rechazada - Jefe DIB (Rojo oscuro, texto blanco) */
    </style>--%>


</asp:Content>
