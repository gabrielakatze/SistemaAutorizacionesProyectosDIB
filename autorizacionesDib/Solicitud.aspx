<%@ Page Title="Solicitud" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Solicitud.aspx.vb" Inherits="autorizacionesDib.WebForm1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />
    <br />
    <br />


    <asp:Panel ID="panel" CssClass="panelSolicitud" runat="server">

<%--        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>--%>
                <asp:Panel ID="panel1" runat="server">

                    <div class="row py-3 px-5">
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
                            <asp:DropDownList ID="ddlUbicacion" runat="server" CssClass="form-control" DataSourceID="dataUbicacion" DataTextField="descripcion" DataValueField="num_ubicacion" Width="550px" Enabled="False"></asp:DropDownList>
                            <asp:SqlDataSource ID="dataDependencia" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT * FROM [cat_dependencias]"></asp:SqlDataSource>
                            <asp:SqlDataSource ID="dataDependenciaUbicacion" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT num_dependencia, descripcion, cve_rh, cve_esc, cve_fin, num_ubicacion FROM cat_dependencias WHERE (num_dependencia = @num_dependencia)">
                                <SelectParameters>
                                    <asp:ControlParameter ControlID="lblDependenciaUsuario" Name="num_dependencia" PropertyName="Text" />
                                </SelectParameters>
                            </asp:SqlDataSource>
                            <asp:SqlDataSource ID="dataUbicacion" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT num_ubicacion, descripcion FROM cat_ubicacion"></asp:SqlDataSource>
                        </div>
                    </div>

                    <div class="row px-5 py-5">

                        <div class="col-md-3">
                                    <asp:Label ID="lbArchivoObsolescencia" runat="server" Text="Oficio de Obsolescencia:" Font-Bold="True" ToolTip="Subir el archivo del oficio de Obsolescencia"></asp:Label>
                                    <asp:FileUpload ID="fileObsolescencia" runat="server" Style="display: none;" onchange="uploadFile();" />
                                    <button type="button" onclick="document.getElementById('<%= fileObsolescencia.ClientID %>').click();">
                                        <img src="<%= ResolveUrl("~/Imagenes/archivo.ico") %>" alt="Subir archivo" style="width: 24px; vertical-align: middle;" />
                                        <span id="fileNameObsolescencia" style="margin-left: 10px; font-weight: bold;"></span>
                                    </button>
                        </div>
                        <div class="col-md-3">
                            <asp:Label ID="lblArchivoCotizacionBase" runat="server" Text="Cotización Base:" Font-Bold="True" ToolTip="Subir el archivo de la cotización base del proyecto"></asp:Label>
                            <asp:FileUpload ID="fileCotizacionBase" runat="server" Style="display: none;" />
                            <button type="button" onclick="document.getElementById('<%= fileCotizacionBase.ClientID %>').click();">
                                <img src="<%= ResolveUrl("~/Imagenes/archivo.ico") %>" alt="Subir archivo" style="width: 24px; vertical-align: middle;" />
                                <span id="fileNameCotizacionBase" style="margin-left: 10px; font-weight: bold;"></span>
                            </button>
                            <asp:Label ID="lblAsterisco" runat="server" Font-Bold="True" Font-Size="Large" ForeColor="Red" Text="*"></asp:Label>
                        </div>
                        <div class="col-md-3">
                            <asp:Label ID="lbEstatus" runat="server" Text="Estatus:" Font-Bold="True" ToolTip="Estatus de la solicitud" Visible="False"></asp:Label>
                            <asp:DropDownList ID="ddlEstatus" runat="server" CssClass="form-control" Width="500px" DataSourceID="dataEstatusSolicitud" DataTextField="descripcion" DataValueField="num_estatus" Visible="False"></asp:DropDownList>
                            <asp:SqlDataSource ID="dataEstatusSolicitud" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" ProviderName="<%$ ConnectionStrings:cs_bd_sistema_voz_datos.ProviderName %>" SelectCommand="SELECT * FROM [cat_estatus_solicitud]"></asp:SqlDataSource>
                        </div>

                    </div>

                    <div class="row px-5 py-2">

                        <div class="row py-3 px-2">
                            <div class="col-md-10">
                                <asp:Label ID="lblInstruccion" Font-Bold="True" Font-Size="X-Large" padding="10px" runat="server" Text="Si desea complementar la información de sus archivos adjuntos seleccione las casillas para habilitar la caja de texto"></asp:Label>
                                <br />
                            </div>
                        </div>

                        <div class="col-md-3">
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>
                                    <asp:Label ID="lbPlanteaText" runat="server" Text="Planteamiento:" Font-Bold="True" ToolTip="Le solicitamos ingresar el planteamiento de su solicitud de manera clara y detallada. Mientras más específico sea, mayores serán las posibilidades de que sea aprobado por el departamento correspondiente"></asp:Label>
                                    &nbsp;
                            <asp:CheckBox ID="chkPlanteamiento" runat="server" AutoPostBack="True" />
                                    <asp:TextBox ID="txtPlanteamiento" runat="server" CssClass="form-control" TextMode="MultiLine" Height="200px" MaxLength="4999" Enabled="False"></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>

                        <div class="col-md-3">
                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                <ContentTemplate>
                                    <asp:Label ID="lbJustificaText" runat="server" Text="Justificación:" Font-Bold="True" ToolTip="Explique de forma clara y precisa la razón de su solicitud. Una justificación bien fundamentada ayudará a evaluar la necesidad y pertinencia de lo solicitado"></asp:Label>
                                    &nbsp;
                            <asp:CheckBox ID="chkJustifica" runat="server" AutoPostBack="True" />
                                    <asp:TextBox ID="txtJustifica" runat="server" CssClass="form-control" TextMode="MultiLine" Height="200px" MaxLength="4999" Enabled="False"></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>

                        <div class="col-md-3">
                            <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                <ContentTemplate>
                                    <asp:Label ID="lbAspectosText" runat="server" Text="Aspectos Técnicos:" Font-Bold="True" ToolTip="Describa los aspectos técnicos relevantes relacionados con su solicitud, como características específicas, compatibilidad, requerimientos operativos o condiciones necesarias para su implementación"></asp:Label>
                                    &nbsp;
                            <asp:CheckBox ID="chkAspectos" runat="server" AutoPostBack="True" />
                                    <asp:TextBox ID="txtAspectos" runat="server" CssClass="form-control" TextMode="MultiLine" Height="200px" MaxLength="4999" Enabled="False"></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>

                        <div class="col-md-3">
                            <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                <ContentTemplate>
                                    <asp:Label ID="lbServText" runat="server" Text="Equipos/Servicios:" Font-Bold="True" ToolTip="Indique con detalle los equipos, materiales o servicios que requiere, especificando cantidades, modelos, funciones u otras características importantes para su correcta identificación y evaluación"></asp:Label>
                                    &nbsp;
                            <asp:CheckBox ID="chkEquipos" runat="server" AutoPostBack="True" />
                                    <asp:TextBox ID="txtEquipos" runat="server" CssClass="form-control" TextMode="MultiLine" Height="200px" MaxLength="4999" Enabled="False"></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>

                    </div>

                    <div class="row px-5 py-3">
                        <div class="col-md-3">
                            <asp:Label ID="lbPlantea" runat="server" Text="Adjuntar Planteamiento:"></asp:Label>
                            <asp:FileUpload ID="filePlantea" runat="server" Style="display: none;" />
                            <button type="button" onclick="document.getElementById('<%= filePlantea.ClientID %>').click();">
                                <img src="<%= ResolveUrl("~/Imagenes/archivo.ico") %>" alt="Subir archivo" style="width: 24px; vertical-align: middle;" />
                                <span id="fileNamePlantea" style="margin-left: 10px; font-weight: bold;"></span>
                            </button>
                        </div>
                        <div class="col-md-3">
                            <asp:Label ID="lbJustificacion" runat="server" Text="Adjuntar Justificación:"></asp:Label>
                            <asp:FileUpload ID="fileJustifica" runat="server" Style="display: none;" />
                            <button type="button" onclick="document.getElementById('<%= fileJustifica.ClientID %>').click();">
                                <img src="<%= ResolveUrl("~/Imagenes/archivo.ico") %>" alt="Subir archivo" style="width: 24px; vertical-align: middle;" />
                                <span id="fileNameJustifica" style="margin-left: 10px; font-weight: bold;"></span>
                            </button>
                        </div>
                        <div class="col-md-3">
                            <asp:Label ID="lbAspectos" runat="server" Text="Adjuntar Aspectos Técnicos:"></asp:Label>
                            <asp:FileUpload ID="fileAspectos" runat="server" Style="display: none;" />
                            <button type="button" onclick="document.getElementById('<%= fileAspectos.ClientID %>').click();">
                                <img src="<%= ResolveUrl("~/Imagenes/archivo.ico") %>" alt="Subir archivo" style="width: 24px; vertical-align: middle;" />
                                <span id="fileNameAspectos" style="margin-left: 10px; font-weight: bold;"></span>
                            </button>
                        </div>
                        <div class="col-md-3">
                            <asp:Label ID="lbEquipos" runat="server" Text="Adjuntar Equipos/Servicios:"></asp:Label>
                            <asp:FileUpload ID="fileEquipos" runat="server" Style="display: none;" />
                            <button type="button" onclick="document.getElementById('<%= fileEquipos.ClientID %>').click();" onchange="validateFiles(this)">
                                <img src="<%= ResolveUrl("~/Imagenes/archivo.ico") %>" alt="Subir archivo" style="width: 24px; vertical-align: middle;" />
                                <span id="fileNameEquipos" style="margin-left: 10px; font-weight: bold;"></span>
                            </button>
                        </div>
                    </div>

                    <%--      <div class="col-md-3">
                        <asp:Label ID="Label1" runat="server" Text="Oficio de Obsolescencia:" Font-Bold="True" ToolTip="Subir el archivo del oficio de Obsolescencia"></asp:Label>
                        <asp:FileUpload ID="fileObsolescencia" runat="server" Style="display: none;" onchange="validateFile(this, 'fileObsolescencia', 'validationMsg1')" />
                        <button type="button" onclick="document.getElementById('<%= fileObsolescencia.ClientID %>').click();">
                            <img src="<%= ResolveUrl("~/Imagenes/archivo.ico") %>" alt="Subir archivo" style="width: 24px; vertical-align: middle;" />
                            <span id="fileNameObsolescencia" style="margin-left: 10px; font-weight: bold;"></span>
                        </button>
                    </div>--%>


                    <div class="row px-4 py-3">
                        <br />
                        <br />
                        <asp:Button ID="btnAgregarSolicitud" runat="server" Text="Enviar Solicitud" CssClass="btn btn-success centrado" OnClientClick="return handleUpload();" Width="400px" />
                        <br />
                        <asp:SqlDataSource ID="dataSolicitud" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" InsertCommand="INSERT INTO solicitud(folio, fecha_registro, dependencia_solicitante, usuario_elabora, planteamiento, justificacion, archivo_cotizacion_base, archivo_cotizacion_subasta1, archivo_cotizacion_subasta2, proveedor, costo, estatus_solicitud, observaciones_jdib, observaciones_jtel, motivo_rechazo, observacion_rechazo, titulo_proyecto, archivo_planteamiento, archivo_justificacion, aspectos_tecnicos, archivo_aspectos_tecnicos, equipos_servicios, archivo_equipos_servicios, archivo_oficio_obsolescencia, archivo_cotizacion_vobo) VALUES (@folio, GETDATE(), @dependencia_solicitante, @usuario_elabora, @planteamiento, @justificacion, @archivo_cotizacion_base, @archivo_cotizacion_subasta1, @archivo_cotizacion_subasta2, @proveedor, @costo, @estatus_solicitud, @observaciones_jdib, @observaciones_jtel, @motivo_rechazo, @observacion_rechazo, @titulo_proyecto, @archivo_planteamiento, @archivo_justificacion, @aspectos_tecnicos, @archivo_aspectos_tecnicos, @equipo_servicios, @archivo_equipos_servicios, @archivo_oficio_obsolescencia, @archivo_cotizacion_vobo)" SelectCommand="SELECT * FROM [solicitud]">
                            <InsertParameters>
                                <asp:ControlParameter ControlID="auxFolio" Name="folio" PropertyName="Text" />
                                <asp:ControlParameter ControlID="ddlDependencia" Name="dependencia_solicitante" PropertyName="SelectedValue" />
                                <asp:ControlParameter ControlID="lblNumRegistroUsuario" DefaultValue="2" Name="usuario_elabora" PropertyName="Text" />
                                <asp:ControlParameter ControlID="txtPlanteamiento" DefaultValue="" Name="planteamiento" PropertyName="Text" />
                                <asp:ControlParameter ControlID="txtJustifica" Name="justificacion" PropertyName="Text" />
                                <asp:ControlParameter ControlID="auxArchivoCotizacionBase" DefaultValue="" Name="archivo_cotizacion_base" PropertyName="Text" />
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
                                <asp:Parameter DefaultValue="-" Name="archivo_cotizacion_vobo" />
                            </InsertParameters>
                        </asp:SqlDataSource>
                        <asp:SqlDataSource ID="dataMovimientosSolicitud" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" InsertCommand="INSERT INTO bitacora_solicitud(folio, fecha_movimiento, tipo_movimiento, usuario, observaciones, id_usuario_solicitud) VALUES (@folio, GETDATE(), 1, @usuario, 'N/A', @id_usuario_solicitud)" SelectCommand="SELECT * FROM [bitacora_solicitud]">
                            <InsertParameters>
                                <asp:ControlParameter ControlID="auxFolio" Name="folio" PropertyName="Text" />
                                <asp:ControlParameter ControlID="lblNumRegistroUsuario" Name="usuario" PropertyName="Text" />
                                <asp:ControlParameter ControlID="lblNumRegistroUsuario" Name="id_usuario_solicitud" PropertyName="Text" />
                            </InsertParameters>
                        </asp:SqlDataSource>
                        <br />
                        <asp:SqlDataSource ID="dataCorreosJefes" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT num_registro, usuario, contrasena, dependencia, ap_paterno, ap_materno, nombre, tipo_usuario, firma, correo FROM usuarios WHERE (num_registro = @num_usuario_jdib) OR (num_registro = @num_usuario_jtel) ORDER BY num_registro">
                            <SelectParameters>
                                <asp:Parameter DefaultValue="0" Name="num_usuario_jdib" />
                                <asp:Parameter DefaultValue="1" Name="num_usuario_jtel" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                    </div>
                </asp:Panel>
      <%--      </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnAgregarSolicitud" />
            </Triggers>
        </asp:UpdatePanel>--%>


        <asp:Panel ID="pnlModal" runat="server" CssClass="modal-panel" Visible="False">
            <div class="modal-content">
                <br />
                <asp:Label ID="lblMensaje" runat="server" Font-Bold="True" CssClass="centrado" Font-Size="X-Large" Text=""></asp:Label>
                <br />
                <asp:Button ID="btnAceptarModal" runat="server" Text="Aceptar" CssClass="btn btn-success centrado" Width="400px" />
                <br />
                <br />
            </div>
        </asp:Panel>

        <asp:Panel ID="panelAuxiliares" runat="server" Visible="False">
            <asp:Label ID="lblUbicacionUsuario" runat="server"></asp:Label>
            <asp:Label ID="lblYear" runat="server"></asp:Label>
            <asp:Label ID="lblUsuarioElabora" runat="server"></asp:Label>
            <asp:Label ID="lblNumRegistroUsuario" runat="server"></asp:Label>
            <asp:Label ID="lblDependenciaUsuario" runat="server"></asp:Label>
            <asp:Label ID="auxArchivoObsolescencia" runat="server"></asp:Label>
            <asp:Label ID="auxArchivoCotizacionBase" runat="server"></asp:Label>
            <asp:Label ID="auxArchivoPlantea" runat="server"></asp:Label>
            <asp:Label ID="auxArchivoJustifica" runat="server"></asp:Label>
            <asp:Label ID="auxArchivoAspectos" runat="server"></asp:Label>
            <asp:Label ID="auxArchivoEquipos" runat="server"></asp:Label>
            <asp:Label ID="lblCorreoUsuario" runat="server"></asp:Label>
            <asp:Label ID="lblCorreoJefeDIB" runat="server"></asp:Label>
            <asp:Label ID="lblCorreoJefeTel" runat="server"></asp:Label>
        </asp:Panel>


    </asp:Panel>

    <script type="text/javascript">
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
    </script>
    <script>

        // Mostrar alerta a los 58 minutos (si timeout=60)
        setTimeout(function () {
            alert("La sesión está a punto de expirar. Guarda tus cambios.");
        }, 58 * 60 * 1000); // 58 minutos en milisegundos

        var countdownMinutes = 5;
        var countdownInterval = setInterval(function () {
            console.log("La sesión expirará en " + countdownMinutes + " minutos...");
            countdownMinutes--;
            if (countdownMinutes <= 0) {
                clearInterval(countdownInterval);
                alert("Favor de completar su información. La sesión expirará en 1 minuto.");
            }
        }, 60 * 1000); // Cada 1 minuto

    </script>

    <script>
        function uploadFile() {
            // Mostrar nombre del archivo
            var input = document.getElementById('<%= fileObsolescencia.ClientID %>');
        if (input.files.length > 0) {
            document.getElementById('fileNameObsolescencia').innerText = input.files[0].name;
        }
        
        // Disparar el postback para subir el archivo
        __doPostBack('<%= fileObsolescencia.UniqueID %>', '');
        }
    </script>





</asp:Content>
