<%@ Page Title="Editar Solicitud" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="EditarSolicitud.aspx.vb" Inherits="autorizacionesDib.EditarSolicitud" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />
    <br />
    <br />
    <asp:Panel ID="panel" CssClass="panelSolicitud" runat="server">
       
        <asp:Panel ID="panel1" runat="server">
            <div class="row py-5 px-5">
                <div class="col-md-6">
                    <asp:Label ID="lbFolio" runat="server" Text="Folio: " Font-Bold="True" Font-Size="XX-Large" padding="10px"></asp:Label>
                    <asp:Label ID="auxFolio" runat="server" Font-Bold="True" Font-Size="XX-Large" padding="10px"></asp:Label>
                    <br />
                    <asp:SqlDataSource ID="dataConsultaFolio" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT folio, fecha_registro, dependencia_solicitante, usuario_elabora, planteamiento, justificacion, archivo_cotizacion_base, archivo_cotizacion_subasta1, archivo_cotizacion_subasta2, proveedor, costo, estatus_solicitud, observaciones_jdib, observaciones_jtel, motivo_rechazo, observacion_rechazo, titulo_proyecto, archivo_planteamiento, archivo_justificacion, aspectos_tecnicos, archivo_aspectos_tecnicos, equipos_servicios, archivo_equipos_servicios, archivo_oficio_obsolescencia, archivo_cotizacion_vobo FROM solicitud"></asp:SqlDataSource>
                    <asp:SqlDataSource ID="dataConsultaFolioMax" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT MAX(folio) AS Expr1 FROM solicitud"></asp:SqlDataSource>
                </div>

                <div class="col-md-6">
                    <asp:Button ID="btn_regresar" runat="server" Text="Regresar" CssClass="btn btn-success boton-derecha" />
                </div>
            </div>
            <div class="row px-5">
                <div class="col-md-3">
                    <asp:Label ID="lbDescripcion" runat="server" Font-Bold="True" Text="Nombre Proyecto:" ToolTip="Ingresar el nombre del proyecto de la solicitud"></asp:Label>
                    <asp:TextBox ID="txtDescripcion" runat="server" CssClass="form-control" Width="400px" MaxLength="1500"></asp:TextBox>
                </div>
                <div class="col-md-3">
                    <asp:Label ID="lblProveedor" runat="server" Text="Proveedor: " Font-Bold="True" padding="10px"></asp:Label>
                    <asp:TextBox ID="txtProveedor" runat="server" CssClass="form-control" Width="400px" MaxLength="1500"></asp:TextBox>
                </div>
                <div class="col-md-1">
                    <asp:Label ID="lblCosto" runat="server" Text="Costo: " Font-Bold="True" padding="10px"></asp:Label>
                    <asp:TextBox ID="txtCosto" runat="server" CssClass="form-control" Width="125px" MaxLength="1500"></asp:TextBox>
                </div>
                <div class="col-md-5">
                    <asp:Label ID="lblDependencia" runat="server" Text="Dependencia: " Font-Bold="True" padding="10px"></asp:Label>
                    <asp:DropDownList ID="ddlDependencia" runat="server" CssClass="form-control" DataSourceID="dataDependencia" DataTextField="descripcion" DataValueField="num_dependencia" Width="550px" Enabled="False"></asp:DropDownList>
                    <asp:DropDownList ID="ddlUbicacion" runat="server" CssClass="form-control" DataSourceID="dataUbicacion" DataTextField="descripcion" DataValueField="num_ubicacion" Enabled="False" Width="550px"></asp:DropDownList>
                    <asp:SqlDataSource ID="dataDependencia" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT * FROM [cat_dependencias]"></asp:SqlDataSource>
                    <asp:SqlDataSource ID="dataDependenciaUbicacion" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT num_dependencia, descripcion, cve_rh, cve_esc, cve_fin, num_ubicacion FROM cat_dependencias WHERE (num_dependencia = @num_dependencia)">
                        <SelectParameters>
                            <asp:ControlParameter ControlID="lblDependenciaUsuario" Name="num_dependencia" PropertyName="Text" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                    <asp:SqlDataSource ID="dataUbicacion" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT num_ubicacion, descripcion FROM cat_ubicacion"></asp:SqlDataSource>
                    
                </div>
            </div>

            <div class="row px-5 py-2">

                <div class="col-md-3">
                    <br />
                    <asp:Label ID="lbArchivoObsolescencia" runat="server" Text="Oficio de Obsolescencia:" Font-Bold="True" ToolTip="Subir el archivo del oficio de Obsolescencia"></asp:Label>
                    <%--<asp:FileUpload ID="fileObsolescencia" runat="server" Style="display: none;" />
                    <button type="button" onclick="document.getElementById('<%= fileObsolescencia.ClientID %>').click();">
                        <img src="\Imagenes\archivo.ico" alt="Subir archivo" style="width: 24px; vertical-align: middle;" />
                        <span id="fileNameObsolescencia" style="margin-left: 10px; font-weight: bold;"></span>
                    </button>--%>
                    <asp:ImageButton ID="btnArchivoObsolescencia" runat="server" style="width: 24px; vertical-align: middle;" ImageUrl="~/Images/archivo.ico" />

                </div>
                <div class="col-md-3">
                    <br />
                    <asp:Label ID="lblArchivoCotizacionBase" runat="server" Text="Cotización Base:" Font-Bold="True" ToolTip="Subir el archivo de la cotización base del proyecto"></asp:Label>
                    <%--<asp:FileUpload ID="fileCotizacionBase" runat="server" Style="display: none;" />
                    <button type="button" onclick="document.getElementById('<%= fileCotizacionBase.ClientID %>').click();">
                        <img src="\Imagenes\archivo.ico" alt="Subir archivo" style="width: 24px; vertical-align: middle;" />
                        <span id="fileNameCotizacionBase" style="margin-left: 10px; font-weight: bold;"></span>
                    </button>--%>
                    <asp:ImageButton ID="btnArchivoCotizacionBase" runat="server" Style="width: 24px; vertical-align: middle;" ImageUrl="~/Images/archivo.ico" />
                </div>
                <div class="col-md-3">
                    <asp:Label ID="lbEstatus" runat="server" Text="Estatus:" Font-Bold="True" ToolTip="Estatus de la solicitud" Visible="True"></asp:Label>
                    <asp:DropDownList ID="ddlEstatus" runat="server" CssClass="form-control" Width="700px" DataSourceID="dataEstatusSolicitud" DataTextField="descripcion" DataValueField="num_estatus" Visible="False" Enabled="False" AutoPostBack="True"></asp:DropDownList>
                    <asp:SqlDataSource ID="dataEstatusSolicitud" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" ProviderName="<%$ ConnectionStrings:cs_bd_sistema_voz_datos.ProviderName %>" SelectCommand="SELECT * FROM [cat_estatus_solicitud]"></asp:SqlDataSource>
                    <asp:DropDownList ID="ddlEstatusJD" runat="server" CssClass="form-control" Width="700px" DataSourceID="dataEstatusSolicitudJD" DataTextField="descripcion" DataValueField="num_estatus" Visible="False" AutoPostBack="True"></asp:DropDownList>
                    <asp:SqlDataSource ID="dataEstatusSolicitudJD" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT num_estatus, descripcion FROM cat_estatus_solicitud_jd"></asp:SqlDataSource>
                    <asp:DropDownList ID="ddlEstatusJT" runat="server" CssClass="form-control" Width="700px" DataSourceID="dataEstatusSolicitudJT" DataTextField="descripcion" DataValueField="num_estatus" Visible="False" AutoPostBack="True"></asp:DropDownList>
                    <asp:SqlDataSource ID="dataEstatusSolicitudJT" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT * FROM [cat_estatus_solicitud_jt]"></asp:SqlDataSource>
                    <br />
                </div>
            </div>
            <div class="row px-5 py-2">
                <div class="col-md-3">
                    <asp:Label ID="lbPlanteaText" runat="server" Text="Planteamiento:" Font-Bold="True" ToolTip="Le solicitamos ingresar el planteamiento de su solicitud de manera clara y detallada. Mientras más específico sea, mayores serán las posibilidades de que sea aprobado por el departamento correspondiente"></asp:Label>
                    <asp:TextBox ID="txtPlanteamiento" runat="server" CssClass="form-control" TextMode="MultiLine" Height="200px" MaxLength="4999"></asp:TextBox>
                </div>
                <div class="col-md-3">
                    <asp:Label ID="lbJustificaText" runat="server" Text="Justificación:" Font-Bold="True" ToolTip="Explique de forma clara y precisa la razón de su solicitud. Una justificación bien fundamentada ayudará a evaluar la necesidad y pertinencia de lo solicitado"></asp:Label>
                    <asp:TextBox ID="txtJustifica" runat="server" CssClass="form-control" TextMode="MultiLine" Height="200px" MaxLength="4999"></asp:TextBox>
                </div>
                <div class="col-md-3">
                    <asp:Label ID="lbAspectosText" runat="server" Text="Aspectos Técnicos:" Font-Bold="True" ToolTip="Describa los aspectos técnicos relevantes relacionados con su solicitud, como características específicas, compatibilidad, requerimientos operativos o condiciones necesarias para su implementación"></asp:Label>
                    <asp:TextBox ID="txtAspectos" runat="server" CssClass="form-control" TextMode="MultiLine" Height="200px" MaxLength="4999"></asp:TextBox>
                </div>
                <div class="col-md-3">
                    <asp:Label ID="lbServText" runat="server" Text="Equipos/Servicios:" Font-Bold="True" ToolTip="Indique con detalle los equipos, materiales o servicios que requiere, especificando cantidades, modelos, funciones u otras características importantes para su correcta identificación y evaluación"></asp:Label>
                    <asp:TextBox ID="txtEquipos" runat="server" CssClass="form-control" TextMode="MultiLine" Height="200px" MaxLength="4999"></asp:TextBox>
                </div>
            </div>
            <div class="row px-5">
                <div class="col-md-3">
                    <asp:Label ID="lbPlantea" runat="server" Text="Archivo Planteamiento:"></asp:Label>
                    <%--<asp:FileUpload ID="filePlantea" runat="server" Style="display: none;" />
                    <button type="button" onclick="document.getElementById('<%= filePlantea.ClientID %>').click();">
                        <img src="\Imagenes\archivo.ico" alt="Subir archivo" style="width: 24px; vertical-align: middle;" />
                        <span id="fileNamePlantea" style="margin-left:10px; font-weight:bold;"></span>
                    </button>--%>
                    <asp:ImageButton ID="btnArchivoPlantea" style="width: 24px; vertical-align: middle;" runat="server" ImageUrl="~/Images/archivo.ico" />
                </div>
                <div class="col-md-3">
                    <asp:Label ID="lbJustificacion" runat="server" Text="Adjuntar Justificación:"></asp:Label>
                    <%--<asp:FileUpload ID="fileJustifica" runat="server" Style="display: none;" />
                    <button type="button" onclick="document.getElementById('<%= fileJustifica.ClientID %>').click();">
                        <img src="\Imagenes\archivo.ico" alt="Subir archivo" style="width: 24px; vertical-align: middle;" />
                        <span id="fileNameJustifica" style="margin-left:10px; font-weight:bold;"></span>
                    </button>--%>
                    <asp:ImageButton ID="btnJustificacion" style="width: 24px; vertical-align: middle;" runat="server" ImageUrl="~/Images/archivo.ico" />
                </div>
                <div class="col-md-3">
                    <asp:Label ID="lbAspectos" runat="server" Text="Adjuntar Aspectos Técnicos:"></asp:Label>
                    <%--<asp:FileUpload ID="fileAspectos" runat="server" Style="display: none;" />
                    <button type="button" onclick="document.getElementById('<%= fileAspectos.ClientID %>').click();">
                        <img src="\Imagenes\archivo.ico" alt="Subir archivo" style="width: 24px; vertical-align: middle;" />
                        <span id="fileNameAspectos" style="margin-left:10px; font-weight:bold;"></span>
                    </button>--%>
                    <asp:ImageButton ID="btnAspectos" style="width: 24px; vertical-align: middle;" runat="server" ImageUrl="~/Images/archivo.ico" />
                </div>
                <div class="col-md-3">
                    <asp:Label ID="lbEquipos" runat="server" Text="Adjuntar Equipos/Servicios:"></asp:Label>
                    <%--<asp:FileUpload ID="fileEquipos" runat="server" Style="display: none;" />
                    <button type="button" onclick="document.getElementById('<%= fileEquipos.ClientID %>').click();">
                        <img src="\Imagenes\archivo.ico" alt="Subir archivo" style="width: 24px; vertical-align: middle;" />
                        <span id="fileNameEquipos" style="margin-left:10px; font-weight:bold;"></span>
                    </button>--%>
                    <asp:ImageButton ID="btnEquipos" Style="width: 24px; vertical-align: middle;" runat="server" ImageUrl="~/Images/archivo.ico" />
                </div>
            </div>

            <div class="row px-5 py-4">
                <div class="col-md-6">
                    <%--<asp:Label ID="lblObservaciones" runat="server" Text="Observaciones:" Font-Bold="True"></asp:Label>
                    <asp:TextBox ID="txtObservaciones" runat="server" CssClass="form-control" TextMode="MultiLine" Height="100px" Width="100%" MaxLength="4999"></asp:TextBox>
                    <br />
                    <asp:Button ID="btnGuardarObservacion" runat="server" Text="Guardar Observación" CssClass="btn btn-info centrado" Width="400px" />
                    <br />
                    <asp:SqlDataSource ID="dataGuardarObservacionJT" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT * FROM [bitacora_solicitud]" UpdateCommand="UPDATE solicitud SET observaciones_jtel = @observaciones WHERE (folio = @folio)" InsertCommand="INSERT INTO bitacora_solicitud(folio, fecha_movimiento, tipo_movimiento, usuario, observaciones, id_usuario_solicitud) VALUES (@folio, GETDATE(), @tipo_movimiento, @usuario, @observaciones, @id_usuario_solicitud)">
                        <InsertParameters>
                            <asp:ControlParameter ControlID="auxFolio" Name="folio" PropertyName="Text" />
                            <asp:ControlParameter ControlID="ddlEstatusJT" Name="tipo_movimiento" PropertyName="SelectedValue" />
                            <asp:ControlParameter ControlID="lblNumRegistroUsuario" Name="usuario" PropertyName="Text" />
                            <asp:ControlParameter ControlID="txtObservaciones" Name="observaciones" PropertyName="Text" />
                            <asp:ControlParameter ControlID="lblUsuarioQueHizoLaSolicitud" Name="id_usuario_solicitud" PropertyName="Text" />
                        </InsertParameters>
                        <UpdateParameters>
                            <asp:ControlParameter ControlID="txtObservaciones" Name="observaciones" PropertyName="Text" />
                            <asp:ControlParameter ControlID="auxFolio" Name="folio" PropertyName="Text" />
                        </UpdateParameters>
                    </asp:SqlDataSource>
                    <asp:SqlDataSource ID="dataGuardarObservacionJD" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT * FROM [solicitud]" UpdateCommand="UPDATE solicitud SET observaciones_jdib = @observaciones WHERE (folio = @folio)" InsertCommand="INSERT INTO bitacora_solicitud(folio, fecha_movimiento, tipo_movimiento, usuario, observaciones, id_usuario_solicitud) VALUES (@folio, GETDATE(), @tipo_movimiento, @usuario, @observaciones, @id_usuario_solicitud)">
                        <InsertParameters>
                            <asp:ControlParameter ControlID="auxFolio" Name="folio" PropertyName="Text" />
                            <asp:ControlParameter ControlID="ddlEstatusJD" Name="tipo_movimiento" PropertyName="SelectedValue" />
                            <asp:ControlParameter ControlID="lblNumRegistroUsuario" Name="usuario" PropertyName="Text" />
                            <asp:ControlParameter ControlID="txtObservaciones" Name="observaciones" PropertyName="Text" />
                            <asp:ControlParameter ControlID="lblUsuarioQueHizoLaSolicitud" Name="id_usuario_solicitud" PropertyName="Text" />
                        </InsertParameters>
                        <UpdateParameters>
                            <asp:ControlParameter ControlID="txtObservaciones" Name="observaciones" PropertyName="Text" />
                            <asp:ControlParameter ControlID="auxFolio" Name="folio" PropertyName="Text" />
                        </UpdateParameters>
                    </asp:SqlDataSource>
                    <br />--%>
                </div>
                
                <div class="col-md-6">
                    <%--<asp:Label ID="lblMensaje" runat="server" Font-Bold="True" Font-Size="X-Large" Visible="False"></asp:Label>--%>
                    <br />
                    <asp:Button ID="btnGuardarSolicitud" runat="server" Text="Guardar Solicitud" CssClass="btn btn-success centrado" Width="400px" EnableTheming="True" />
                    <br />
                    <asp:Button ID="btnFirmarSolicitud" runat="server" Text="Firmar VoBo" CssClass="btn btn-success centrado" Visible="False" />
                    <br />
                </div>
                <br />
                <br />
                <asp:SqlDataSource ID="dataInformacionUsuarioSolicitud" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT num_registro, usuario, contrasena, dependencia, ap_paterno, ap_materno, nombre, tipo_usuario, firma, correo FROM usuarios WHERE (num_registro = @num_registro)">
                    <SelectParameters>
                        <asp:ControlParameter ControlID="lblUsuarioSolicitud" Name="num_registro" PropertyName="Text" />
                    </SelectParameters>
                </asp:SqlDataSource>
                <asp:SqlDataSource ID="dataConsultaJefeDIB" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT num_registro, usuario, contrasena, dependencia, ap_paterno, ap_materno, nombre, tipo_usuario, firma, correo FROM usuarios WHERE (tipo_usuario = @tipo_usuario)">
                    <SelectParameters>
                        <asp:Parameter DefaultValue="3" Name="tipo_usuario" />
                    </SelectParameters>
                </asp:SqlDataSource>
                <asp:SqlDataSource ID="dataConsultaJefeTel" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT num_registro, usuario, contrasena, dependencia, ap_paterno, ap_materno, nombre, tipo_usuario, firma, correo FROM usuarios WHERE (tipo_usuario = @tipo_usuario)">
                    <SelectParameters>
                        <asp:Parameter DefaultValue="2" Name="tipo_usuario" />
                    </SelectParameters>
                </asp:SqlDataSource>
                <br />
            </div>
        </asp:Panel>
        <br />
        <asp:Panel ID="panelAuxiliares" runat="server" Visible="False">
            <asp:Label ID="lblUsuarioSolicitud" runat="server"></asp:Label>
            <asp:Label ID="lblUbicacionUsuario" runat="server"></asp:Label>
            <asp:Label ID="lblYear" runat="server"></asp:Label>
            <asp:Label ID="lblCorreoUsuarioSolicitud" runat="server"></asp:Label>
            <%--<asp:Label ID="lblDependencia" runat="server"></asp:Label>--%>
            <asp:Label ID="lblUsuarioElabora" runat="server"></asp:Label>
            <asp:Label ID="lblTipoUsuario" runat="server"></asp:Label>
            <asp:Label ID="lblNumRegistroUsuario" runat="server"></asp:Label>
            <asp:Label ID="auxArchivoObsolescencia" runat="server"></asp:Label>
            <asp:Label ID="auxArchivoCotizacionBase" runat="server"></asp:Label>
            <asp:Label ID="auxArchivoPlantea" runat="server"></asp:Label>
            <asp:Label ID="auxArchivoJustifica" runat="server"></asp:Label>
            <asp:Label ID="auxArchivoAspectos" runat="server"></asp:Label>
            <asp:Label ID="auxArchivoEquipos" runat="server"></asp:Label>
            <asp:Label ID="lblDependenciaUsuario" runat="server"></asp:Label>
            <asp:Label ID="auxEstatusAnterior" runat="server"></asp:Label>
            <asp:Label ID="lblUsuarioQueHizoLaSolicitud" runat="server"></asp:Label>
            <br />
            <asp:Label ID="lblNombreDocumento" runat="server"></asp:Label>
            <asp:Label ID="DireccionIPPriv" runat="server"></asp:Label>
            <asp:Label ID="PCName" runat="server"></asp:Label>
            <asp:Label ID="Date_Time" runat="server"></asp:Label>
            <asp:Label ID="MacAddress" runat="server"></asp:Label>
            <asp:Label ID="Pais" runat="server"></asp:Label>
            <asp:Label ID="Ciudad" runat="server"></asp:Label>
            <asp:Label ID="MD5Cadena" runat="server"></asp:Label>
            <asp:Label ID="SHACadena" runat="server"></asp:Label>
            <asp:Label ID="MD5_Archivo" runat="server"></asp:Label>
            <asp:Label ID="SHA_Archivo" runat="server"></asp:Label>
            <asp:Label ID="Cadena_Firma" runat="server"></asp:Label>
            <asp:Label ID="Cadena_Mostrar" runat="server"></asp:Label>
            <asp:Label ID="lblCorreoJefeDIB" runat="server"></asp:Label>
            <asp:Label ID="lblCorreoJefeTel" runat="server"></asp:Label>

        </asp:Panel>
        <asp:SqlDataSource ID="dataSolicitud" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" InsertCommand="INSERT INTO solicitud(folio, fecha_registro, dependencia_solicitante, usuario_elabora, planteamiento, justificacion, archivo_cotizacion_base, archivo_cotizacion_subasta1, archivo_cotizacion_subasta2, proveedor, costo, estatus_solicitud, observaciones_jdib, observaciones_jtel, motivo_rechazo, observacion_rechazo, titulo_proyecto, archivo_planteamiento, archivo_justificacion, aspectos_tecnicos, archivo_aspectos_tecnicos, equipos_servicios, archivo_equipos_servicios, archivo_oficio_obsolescencia, archivo_cotizacion_vobo) VALUES (@folio, GETDATE(), @dependencia_solicitante, @usuario_elabora, @planteamiento, @justificacion, @archivo_cotizacion_base, @archivo_cotizacion_subasta1, @archivo_cotizacion_subasta2, @proveedor, @costo, @estatus_solicitud, @observaciones_jdib, @observaciones_jtel, @motivo_rechazo, @observacion_rechazo, @titulo_proyecto, @archivo_planteamiento, @archivo_justificacion, @aspectos_tecnicos, @archivo_aspectos_tecnicos, @equipo_servicios, @archivo_equipos_servicios, @archivo_oficio_obsolescencia, @archivo_cotizacion_vobo)" SelectCommand="SELECT folio, fecha_registro, dependencia_solicitante, usuario_elabora, planteamiento, justificacion, archivo_cotizacion_base, archivo_cotizacion_subasta1, archivo_cotizacion_subasta2, proveedor, costo, estatus_solicitud, observaciones_jdib, observaciones_jtel, motivo_rechazo, observacion_rechazo, titulo_proyecto, archivo_planteamiento, archivo_justificacion, aspectos_tecnicos, archivo_aspectos_tecnicos, equipos_servicios, archivo_equipos_servicios, archivo_oficio_obsolescencia, archivo_cotizacion_vobo FROM solicitud WHERE (folio = @folio)" UpdateCommand="UPDATE solicitud SET estatus_solicitud = @estatus_solicitud WHERE (folio = @folio)">
            <InsertParameters>
                <asp:ControlParameter ControlID="auxFolio" Name="folio" PropertyName="Text" />
                <asp:ControlParameter ControlID="ddlDependencia" Name="dependencia_solicitante" PropertyName="SelectedValue" />
                <asp:Parameter DefaultValue="2" Name="usuario_elabora" />
                <asp:ControlParameter ControlID="txtPlanteamiento" DefaultValue="" Name="planteamiento" PropertyName="Text" />
                <asp:ControlParameter ControlID="txtJustifica" Name="justificacion" PropertyName="Text" />
                <asp:ControlParameter ControlID="auxArchivoCotizacionBase" Name="archivo_cotizacion_base" PropertyName="Text" DefaultValue="" />
                <asp:Parameter DefaultValue="&quot;&quot;" Name="archivo_cotizacion_subasta1" />
                <asp:Parameter DefaultValue="&quot;&quot;" Name="archivo_cotizacion_subasta2" />
                <asp:ControlParameter ControlID="txtProveedor" DefaultValue="&quot;&quot;" Name="proveedor" PropertyName="Text" />
                <asp:Parameter DefaultValue="1500" Name="costo" />
                <asp:Parameter DefaultValue="1" Name="estatus_solicitud" />
                <asp:Parameter DefaultValue="N/A" Name="observaciones_jdib" />
                <asp:Parameter DefaultValue="N/A" Name="observaciones_jtel" />
                <asp:Parameter DefaultValue="0" Name="motivo_rechazo" />
                <asp:Parameter DefaultValue="N/A" Name="observacion_rechazo" />
                <asp:ControlParameter ControlID="txtDescripcion" DefaultValue="" Name="titulo_proyecto" PropertyName="Text" />
                <asp:ControlParameter ControlID="auxArchivoPlantea" Name="archivo_planteamiento" PropertyName="Text" />
                <asp:ControlParameter ControlID="auxArchivoJustifica" Name="archivo_justificacion" PropertyName="Text" />
                <asp:ControlParameter ControlID="txtAspectos" Name="aspectos_tecnicos" PropertyName="Text" />
                <asp:ControlParameter ControlID="auxArchivoAspectos" Name="archivo_aspectos_tecnicos" PropertyName="Text" />
                <asp:ControlParameter ControlID="txtEquipos" Name="equipo_servicios" PropertyName="Text" />
                <asp:ControlParameter ControlID="auxArchivoEquipos" Name="archivo_equipos_servicios" PropertyName="Text" />
                <asp:ControlParameter ControlID="auxArchivoObsolescencia" Name="archivo_oficio_obsolescencia" PropertyName="Text" />
                <asp:Parameter DefaultValue="&quot;&quot;" Name="archivo_cotizacion_vobo" />
            </InsertParameters>
            <SelectParameters>
                <asp:ControlParameter ControlID="auxFolio" Name="folio" PropertyName="Text" />
            </SelectParameters>
            <UpdateParameters>
                <asp:ControlParameter ControlID="ddlEstatus" Name="estatus_solicitud" PropertyName="SelectedValue" />
                <asp:ControlParameter ControlID="auxFolio" Name="folio" PropertyName="Text" />
            </UpdateParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="dataUpdateSolicitud" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT * FROM [solicitud]" UpdateCommand="UPDATE solicitud SET estatus_solicitud = @estatus_solicitud WHERE (folio = @folio)">
            <UpdateParameters>
                <asp:ControlParameter ControlID="lblEstatusSeleccionado" Name="estatus_solicitud" PropertyName="Text" />
                <asp:ControlParameter ControlID="auxFolio" Name="folio" PropertyName="Text" />
            </UpdateParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="dataMovimientosSolicitud" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" InsertCommand="INSERT INTO bitacora_solicitud(folio, fecha_movimiento, tipo_movimiento, usuario, observaciones, id_usuario_solicitud) VALUES (@folio, GETDATE(), @tipo_movimiento, @usuario, 'N/A', @id_usuario_solicitud)" SelectCommand="SELECT * FROM [bitacora_solicitud]">
            <InsertParameters>
                <asp:ControlParameter ControlID="auxFolio" Name="folio" PropertyName="Text" />
                <asp:ControlParameter ControlID="lblNumRegistroUsuario" Name="usuario" PropertyName="Text" />
                <asp:ControlParameter ControlID="lblEstatusSeleccionado" Name="tipo_movimiento" PropertyName="Text" />
                <asp:ControlParameter ControlID="lblUsuarioQueHizoLaSolicitud" Name="id_usuario_solicitud" PropertyName="Text" />
            </InsertParameters>
        </asp:SqlDataSource>

        <%-- <asp:TextBox ID="RutaPDF" runat="server" Text="∼\Cotizaciones\Campus 2\2025-1\FACULTAD DE INGENIERIA\1003\tickets.pdf"></asp:TextBox>
        <asp:Button ID="btnVerPDF" runat="server" Text="Ver PDF" OnClientClick="mostrarModal(); return false;" />
        <asp:Button ID="btnAbrirPDF" runat="server" Text="Ver PDF" OnClientClick='<%# "mostrarModal(\"" & Eval(" + RutaPDF.Text + ")); return false;" %>' />--%>

        <asp:SqlDataSource ID="dataConsultaInformacionJDIB" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT num_registro, usuario, contrasena, dependencia, ap_paterno, ap_materno, nombre, tipo_usuario, firma, correo FROM usuarios WHERE (num_registro = @num_registro)">
            <SelectParameters>
                <asp:ControlParameter ControlID="lblNumRegistroUsuario" Name="num_registro" PropertyName="Text" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="dataRutaVoBo" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT Id, UsuarioId, DocumentoId, CadenaFirma, FechaFirma, HashDocumento, RutaDocumento, SiVoBo FROM FirmasElectronicas WHERE (SiVoBo = @siVoBo) AND (DocumentoId = @DocumentoId)">
            <SelectParameters>
                <asp:Parameter DefaultValue="1" Name="siVoBo" />
                <asp:ControlParameter ControlID="auxFolio" DefaultValue="" Name="DocumentoId" PropertyName="Text" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:Label ID="lblRutaVoBo" runat="server"></asp:Label>
        <asp:SqlDataSource ID="dataUpdateSolicitudVoBo" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT * FROM [solicitud]" UpdateCommand="UPDATE solicitud SET archivo_cotizacion_vobo = @ruta_vobo WHERE (folio = @folio)">
            <UpdateParameters>
                <asp:ControlParameter ControlID="lblRutaVoBo" Name="ruta_vobo" PropertyName="Text" />
                <asp:ControlParameter ControlID="auxFolio" Name="folio" PropertyName="Text" />
            </UpdateParameters>
        </asp:SqlDataSource>

        <asp:Panel ID="pnlModal" runat="server" CssClass="modal-panel" Visible="False">
            <div class="modal-content" style="height: 100%; width:60%">
                <%--<span class="close-button" onclick="ocultarModal();">&times;</span>--%>
                <asp:Button ID="btnCerrarModalPdf" runat="server" Text="&times;" CssClass="close-button" BackColor="White" BorderWidth="0px" Visible="True" />
                <iframe id="pdfViewer" runat="server" class="pdf-viewer"></iframe>
            </div>
        </asp:Panel>
        <br />
        <br />

        <asp:Panel ID="pnlMensaje" runat="server" CssClass="modal-panel" Visible="False">
            <div class="modal-content">
                <br />
                <asp:Label ID="lblMensaje" runat="server" Font-Bold="True" CssClass="centrado" Font-Size="X-Large" Text=""></asp:Label>
                <br />
                <asp:Button ID="btnAceptarModal" runat="server" Text="Aceptar" CssClass="btn btn-success centrado" Width="400px" />
                <br />
                <br />
            </div>
        </asp:Panel>

        <asp:Panel ID="pnlEnviarObservacion" runat="server" CssClass="modal-panel" Visible="False">
            <div class="modal-content">
                <asp:Button ID="btnCerrarModalObservacion" runat="server" Text="&times;" CssClass="close-button" BackColor="White" BorderWidth="0px" />
                <br />
                <div class="row px-5 py-4">
                    <div class="col-md-12">
                        <asp:Label ID="lblObservaciones" runat="server" Text="Observaciones:" Font-Bold="True"></asp:Label>
                        <asp:Label ID="lblEstatusSeleccionado" runat="server" Visible="False"></asp:Label>
                        <br />
                        <asp:Label ID="lblMensajeObservaciones" runat="server" Font-Bold="True" CssClass="centrado" Font-Size="X-Large" Visible="False"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtObservaciones" runat="server" CssClass="form-control" TextMode="MultiLine" Height="100px" Width="100%" MaxLength="4999"></asp:TextBox>
                        <br />
                        <asp:Button ID="btnGuardarObservacion" runat="server" Text="Guardar Solicitud" CssClass="btn btn-info centrado" Width="400px" />
                        <br />
                        <asp:SqlDataSource ID="dataGuardarObservacionJT" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT * FROM [bitacora_solicitud]" UpdateCommand="UPDATE solicitud SET observaciones_jtel = @observaciones WHERE (folio = @folio)" InsertCommand="INSERT INTO bitacora_solicitud(folio, fecha_movimiento, tipo_movimiento, usuario, observaciones, id_usuario_solicitud) VALUES (@folio, GETDATE(), @tipo_movimiento, @usuario, @observaciones, @id_usuario_solicitud)">
                            <InsertParameters>
                                <asp:ControlParameter ControlID="auxFolio" Name="folio" PropertyName="Text" />
                                <asp:ControlParameter ControlID="ddlEstatusJT" Name="tipo_movimiento" PropertyName="SelectedValue" />
                                <asp:ControlParameter ControlID="lblNumRegistroUsuario" Name="usuario" PropertyName="Text" />
                                <asp:ControlParameter ControlID="txtObservaciones" Name="observaciones" PropertyName="Text" />
                                <asp:ControlParameter ControlID="lblUsuarioQueHizoLaSolicitud" Name="id_usuario_solicitud" PropertyName="Text" />
                            </InsertParameters>
                            <UpdateParameters>
                                <asp:ControlParameter ControlID="txtObservaciones" Name="observaciones" PropertyName="Text" />
                                <asp:ControlParameter ControlID="auxFolio" Name="folio" PropertyName="Text" />
                            </UpdateParameters>
                        </asp:SqlDataSource>
                        <asp:SqlDataSource ID="dataGuardarObservacionJD" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT * FROM [solicitud]" UpdateCommand="UPDATE solicitud SET observaciones_jdib = @observaciones WHERE (folio = @folio)" InsertCommand="INSERT INTO bitacora_solicitud(folio, fecha_movimiento, tipo_movimiento, usuario, observaciones, id_usuario_solicitud) VALUES (@folio, GETDATE(), @tipo_movimiento, @usuario, @observaciones, @id_usuario_solicitud)">
                            <InsertParameters>
                                <asp:ControlParameter ControlID="auxFolio" Name="folio" PropertyName="Text" />
                                <asp:ControlParameter ControlID="ddlEstatusJD" Name="tipo_movimiento" PropertyName="SelectedValue" />
                                <asp:ControlParameter ControlID="lblNumRegistroUsuario" Name="usuario" PropertyName="Text" />
                                <asp:ControlParameter ControlID="txtObservaciones" Name="observaciones" PropertyName="Text" />
                                <asp:ControlParameter ControlID="lblUsuarioQueHizoLaSolicitud" Name="id_usuario_solicitud" PropertyName="Text" />
                            </InsertParameters>
                            <UpdateParameters>
                                <asp:ControlParameter ControlID="txtObservaciones" Name="observaciones" PropertyName="Text" />
                                <asp:ControlParameter ControlID="auxFolio" Name="folio" PropertyName="Text" />
                            </UpdateParameters>
                        </asp:SqlDataSource>
                        <br />
                    </div>
                    <br />
                </div>
            </div>
        </asp:Panel>

        <asp:Panel ID="pnlRechazo" runat="server" CssClass="modal-panel" Visible="False">
            <div class="modal-content">
                <asp:Button ID="btnCerrarModalRechazo" runat="server" Text="&times;" CssClass="close-button" BackColor="White" BorderWidth="0px" />
                <br />
                <div class="row px-5 py-4">
                    <div class="col-md-12">
                        <asp:Label ID="lblRechazo" runat="server" Text="Motivo de Rechazo:" Font-Bold="True"></asp:Label>
                        <asp:Label ID="lblEstatusSeleccionadoRechazo" runat="server" Visible="False"></asp:Label>
                        <br />
                        <asp:Label ID="lblMensajeRechazo" runat="server" Font-Bold="True" CssClass="centrado" Font-Size="X-Large" Visible="False"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtMotivoRechazo" runat="server" CssClass="form-control" TextMode="MultiLine" Height="100px" Width="100%" MaxLength="4999"></asp:TextBox>
                        <br />
                        <asp:Button ID="btnGuardarSolicitudRechazo" runat="server" Text="Guardar Solicitud" CssClass="btn btn-info centrado" Width="400px" />
                        <br />
                        <asp:SqlDataSource ID="dataGuardarMotivoRechazoJD" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT * FROM [bitacora_solicitud]" UpdateCommand="UPDATE solicitud SET observacion_rechazo = @observacion_rechazo WHERE (folio = @folio)" InsertCommand="INSERT INTO bitacora_solicitud(folio, fecha_movimiento, tipo_movimiento, usuario, observaciones, id_usuario_solicitud) VALUES (@folio, GETDATE(), @tipo_movimiento, @usuario, @observaciones, @id_usuario_solicitud)">
                            <InsertParameters>
                                <asp:ControlParameter ControlID="auxFolio" Name="folio" PropertyName="Text" />
                                <asp:ControlParameter ControlID="ddlEstatusJD" Name="tipo_movimiento" PropertyName="SelectedValue" />
                                <asp:ControlParameter ControlID="lblNumRegistroUsuario" Name="usuario" PropertyName="Text" />
                                <asp:ControlParameter ControlID="txtMotivoRechazo" Name="observaciones" PropertyName="Text" />
                                <asp:ControlParameter ControlID="lblUsuarioQueHizoLaSolicitud" Name="id_usuario_solicitud" PropertyName="Text" />
                            </InsertParameters>
                            <UpdateParameters>
                                <asp:ControlParameter ControlID="txtMotivoRechazo" Name="observacion_rechazo" PropertyName="Text" />
                                <asp:ControlParameter ControlID="auxFolio" Name="folio" PropertyName="Text" />
                            </UpdateParameters>
                        </asp:SqlDataSource>
                        <br />
                    </div>
                    <br />
                </div>
            </div>
        </asp:Panel>


    </asp:Panel>

<%--    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            var fileUpload = document.getElementById('<%= fileObsolescencia.ClientID %>');
            var fileNameLabel = document.getElementById('fileNameObsolescencia');

        fileUpload.addEventListener('change', function () {
            if (fileUpload.files.length > 0) {
                fileNameLabel.textContent = fileUpload.files[0].name;
            } else {
                fileNameLabel.textContent = '';
            }
        });
    });

    </script>

    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            var fileUpload = document.getElementById('<%= fileCotizacionBase.ClientID %>');
            var fileNameLabel = document.getElementById('fileNameCotizacionBase');

        fileUpload.addEventListener('change', function () {
            if (fileUpload.files.length > 0) {
                fileNameLabel.textContent = fileUpload.files[0].name;
            } else {
                fileNameLabel.textContent = '';
            }
        });
    });
    </script>

    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            var fileUpload = document.getElementById('<%= filePlantea.ClientID %>');
            var fileNameLabel = document.getElementById('fileNamePlantea');

            fileUpload.addEventListener('change', function () {
                if (fileUpload.files.length > 0) {
                    fileNameLabel.textContent = fileUpload.files[0].name;
                } else {
                    fileNameLabel.textContent = '';
                }
            });
        });
    </script>

    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            var fileUpload = document.getElementById('<%= fileJustifica.ClientID %>');
            var fileNameLabel = document.getElementById('fileNameJustifica');

            fileUpload.addEventListener('change', function () {
                if (fileUpload.files.length > 0) {
                    fileNameLabel.textContent = fileUpload.files[0].name;
                } else {
                    fileNameLabel.textContent = '';
                }
            });
        });
    </script>

    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            var fileUpload = document.getElementById('<%= fileAspectos.ClientID %>');
            var fileNameLabel = document.getElementById('fileNameAspectos');

            fileUpload.addEventListener('change', function () {
                if (fileUpload.files.length > 0) {
                    fileNameLabel.textContent = fileUpload.files[0].name;
                } else {
                    fileNameLabel.textContent = '';
                }
            });
        });
    </script>

    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            var fileUpload = document.getElementById('<%= fileEquipos.ClientID %>');
            var fileNameLabel = document.getElementById('fileNameEquipos');

            fileUpload.addEventListener('change', function () {
                if (fileUpload.files.length > 0) {
                    fileNameLabel.textContent = fileUpload.files[0].name;
                } else {
                    fileNameLabel.textContent = '';
                }
            });
        });
    </script>

    <script>
        function formatearMoneda(input) {
            let valor = input.value.replace(/[^0-9]/g, '');

            if (valor.length === 0) {
                input.value = '';
                return;
            }

            let numero = parseFloat(valor) / 100;
            input.value = numero.toLocaleString('es-MX', { style: 'currency', currency: 'MXN' });
        }

        document.addEventListener('DOMContentLoaded', function () {
            const input = document.getElementById('<%= txtCosto.ClientID %>');
    input.addEventListener('input', function () {
        formatearMoneda(input);
    });
});
    </script>--%>








    <%--<script type="text/javascript">
        function mostrarModal() {
            // Cambia el display del Panel (modal) y carga el PDF
            document.getElementById('<%= pnlModal.ClientID %>').style.display = 'flex';
            //document.getElementById('pdfViewer').src = "\Cotizaciones\Campus 2\2025-1\FACULTAD DE INGENIERIA\1003\tickets.pdf"; // Cambia por tu ruta
            document.getElementById('pdfViewer').src = rutaPDF;
        }

        function ocultarModal() {
            document.getElementById('<%= pnlModal.ClientID %>').style.display = 'none';
            document.getElementById('pdfViewer').src = '';
        }
    </script>--%>



</asp:Content>

