<%@ Page Title="Verificacion de Firmas" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="VerificarFirma.aspx.vb" Inherits="autorizacionesDib.VerificarFirma" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container">
        <h1>Verificación de Firma Electrónica</h1>

        <div runat="server" id="divResultado" class="result-card" visible="false">
            <h2 runat="server" id="h2Estado"></h2>
            <p></p>
            <p><strong>Folio:</strong>
                <asp:Label ID="lblDocumentoId" runat="server"></asp:Label></p>
            <p><strong>Usuario VoBo:</strong>
                <asp:Label ID="lblUsuarioId" runat="server"></asp:Label></p>
            <p><strong>ID de Firma:</strong>
                <asp:Label ID="lblFirmaId" runat="server"></asp:Label></p>
            <p>
                <asp:Label ID="lbDep" runat="server" Text="Dependencia: " Font-Bold="True" Visible="False"></asp:Label>
                <asp:Label ID="lblDependencia" runat="server"></asp:Label>
            </p>
            <p runat="server" id="pMensaje"></p>

            <!-- Opcional: Mostrar información adicional del documento -->
            <asp:HyperLink ID="hlDocumento" runat="server" Target="_blank" CssClass="btn btn-primary" Visible="False" Font-Bold="True">
            Ver Documento Original
            </asp:HyperLink>
            <br />
            <br />
            <asp:SqlDataSource ID="dataInformacionFirma" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT num_registro, usuario, contrasena, dependencia, ap_paterno, ap_materno, nombre, tipo_usuario, firma, correo FROM usuarios WHERE (num_registro = @num_registro)">
                <SelectParameters>
                    <asp:ControlParameter ControlID="lblUsuarioId" DefaultValue="0" Name="num_registro" PropertyName="Text" />
                </SelectParameters>
            </asp:SqlDataSource>
            <asp:SqlDataSource ID="dataInformacionSolicitud" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT solicitud.folio, solicitud.fecha_registro, cat_dependencias.descripcion AS dependencia, usuarios.usuario, solicitud.planteamiento, solicitud.justificacion, solicitud.archivo_cotizacion_base, solicitud.archivo_cotizacion_subasta1, solicitud.archivo_cotizacion_subasta2, solicitud.proveedor, solicitud.costo, solicitud.estatus_solicitud, solicitud.observaciones_jdib, solicitud.observaciones_jtel, solicitud.motivo_rechazo, solicitud.observacion_rechazo, solicitud.titulo_proyecto, solicitud.archivo_planteamiento, solicitud.archivo_justificacion, solicitud.aspectos_tecnicos, solicitud.archivo_aspectos_tecnicos, solicitud.equipos_servicios, solicitud.archivo_equipos_servicios, solicitud.archivo_oficio_obsolescencia, solicitud.archivo_cotizacion_vobo, solicitud.cadena_SHA, solicitud.cadena_MD5 FROM solicitud INNER JOIN cat_dependencias ON solicitud.dependencia_solicitante = cat_dependencias.num_dependencia INNER JOIN usuarios ON solicitud.usuario_elabora = usuarios.num_registro WHERE (solicitud.folio = @folio)">
                <SelectParameters>
                    <asp:ControlParameter ControlID="lblDocumentoId" Name="folio" PropertyName="Text" />
                </SelectParameters>
            </asp:SqlDataSource>
        </div>

        <div runat="server" id="divError" class="result-card invalid" visible="false">
            <asp:Label ID="lblError" runat="server"></asp:Label>
        </div>
    </div>


    <style>
        body {
            font-family: Arial, sans-serif;
            margin: 20px;
        }

        .result-card {
            padding: 20px;
            margin: 20px 0;
            border-radius: 5px;
        }

        .valid {
            background-color: #d4edda;
            border: 1px solid #c3e6cb;
            color: #155724;
        }

        .invalid {
            background-color: #f8d7da;
            border: 1px solid #f5c6cb;
            color: #721c24;
        }

        .info {
            background-color: #e2e3e5;
            border: 1px solid #d6d8db;
            color: #383d41;
        }
    </style>

</asp:Content>


