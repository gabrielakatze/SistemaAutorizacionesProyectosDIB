Imports System.Data.SqlClient
Imports System.Drawing
Imports System.IO
Imports System.Net
Imports System.Net.Mail
Imports System.Net.NetworkInformation
Imports System.Security.Authentication.ExtendedProtection
Imports System.Security.Cryptography
Imports System.Web.UI.WebControls.Expressions
Imports System.Xml
Imports iTextSharp.text.pdf
Imports ZXing
Imports ZXing.QrCode
Imports ZXing.Rendering

Public Class EditarSolicitud
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        If Session("Login") = Nothing Then
            Response.Redirect("Default.aspx")
        End If

        auxFolio.Text = Session("Folio")
        'auxFolio.Text = 1007
        lblUsuarioElabora.Text = Session("Usuario")
        lblNumRegistroUsuario.Text = Session("NumRegistroUsuario")
        lblTipoUsuario.Text = Session("TipoUsuario")
        Dim correoJefeDIB As DataView = DirectCast(dataConsultaJefeDIB.Select(DataSourceSelectArguments.Empty), DataView)
        lblCorreoJefeDIB.Text = correoJefeDIB.Table.Rows(0)(9)
        Dim correoJefeTel As DataView = DirectCast(dataConsultaJefeTel.Select(DataSourceSelectArguments.Empty), DataView)
        lblCorreoJefeTel.Text = correoJefeTel.Table.Rows(0)(9)

        Dim verificarParaFirmaVobo As DataView = DirectCast(dataSolicitud.Select(DataSourceSelectArguments.Empty), DataView)

        '' Solamente el Jefe de Departamento puede aceptar el VoBo de la Solicitud
        'If lblTipoUsuario.Text = 3 And verificarParaFirmaVobo.Table.Rows(0)(11) = 4 Then
        '    btnFirmarSolicitud.Visible = True
        'Else
        '    btnFirmarSolicitud.Visible = False
        'End If

        'ddlDependencia.SelectedValue = Session("Dependencia")
        'lblDependenciaUsuario.Text = Session("Dependencia")
        'lblUbicacionUsuario.Text = "Campus 2"
        'lblYear.Text = "2025-1"
        'auxFolio.Text = 1008

        If Not IsPostBack Then

            Dim dv As DataView = DirectCast(dataSolicitud.Select(DataSourceSelectArguments.Empty), DataView)

            lblUsuarioQueHizoLaSolicitud.Text = dv.Table.Rows(0)(3).ToString
            lblUsuarioSolicitud.Text = dv.Table.Rows(0)(3).ToString
            Dim correo As DataView = DirectCast(dataInformacionUsuarioSolicitud.Select(DataSourceSelectArguments.Empty), DataView)
            lblCorreoUsuarioSolicitud.Text = correo.Table.Rows(0)(9).ToString

            txtDescripcion.Text = dv.Table.Rows(0)(16).ToString
            txtProveedor.Text = dv.Table.Rows(0)(9).ToString
            txtCosto.Text = dv.Table.Rows(0)(10)
            ddlDependencia.SelectedValue = dv.Table.Rows(0)(2).ToString
            lblDependenciaUsuario.Text = dv.Table.Rows(0)(2).ToString
            Dim ubicacion As DataView = DirectCast(dataDependenciaUbicacion.Select(DataSourceSelectArguments.Empty), DataView)
            ddlUbicacion.SelectedValue = ubicacion.Table.Rows(0)(5).ToString
            auxArchivoObsolescencia.Text = dv.Table.Rows(0)(23).ToString
            auxArchivoCotizacionBase.Text = dv.Table.Rows(0)(6).ToString

            ddlEstatus.Text = dv.Table.Rows(0)(11).ToString
            auxEstatusAnterior.Text = dv.Table.Rows(0)(11).ToString

            ' Jefe de Departamento para editar estatus '
            If dv.Table.Rows(0)(11).ToString = 2 Or dv.Table.Rows(0)(11).ToString = 4 Or dv.Table.Rows(0)(11).ToString = 6 Or dv.Table.Rows(0)(11).ToString = 7 Then
                ddlEstatus.Visible = False
                ddlEstatusJD.Visible = True
                ddlEstatusJT.Visible = False
                ddlEstatusJD.SelectedValue = dv.Table.Rows(0)(11).ToString

                ' Jefe de Telemática para editar estatus '
            ElseIf dv.Table.Rows(0)(11).ToString = 1 Or dv.Table.Rows(0)(11).ToString = 3 Or dv.Table.Rows(0)(11).ToString = 5 Then
                ddlEstatus.Visible = False
                ddlEstatusJD.Visible = False
                ddlEstatusJT.Visible = True
                ddlEstatusJT.SelectedValue = dv.Table.Rows(0)(11).ToString
            End If

            txtPlanteamiento.Text = dv.Table.Rows(0)(4).ToString
            txtJustifica.Text = dv.Table.Rows(0)(5).ToString
            txtAspectos.Text = dv.Table.Rows(0)(19).ToString
            txtEquipos.Text = dv.Table.Rows(0)(21).ToString

            auxArchivoPlantea.Text = dv.Table.Rows(0)(17).ToString
            auxArchivoJustifica.Text = dv.Table.Rows(0)(18).ToString
            auxArchivoAspectos.Text = dv.Table.Rows(0)(20).ToString
            auxArchivoEquipos.Text = dv.Table.Rows(0)(22).ToString

        End If

    End Sub

    Protected Sub btn_regresar_Click(sender As Object, e As EventArgs) Handles btn_regresar.Click
        Response.Redirect("SolicitudesDependencias.aspx")
    End Sub

    'Protected Sub btnGuardarSolicitud_Click(sender As Object, e As EventArgs) Handles btnGuardarSolicitud.Click

    '    'lblUbicacionUsuario.Text = "Campus 2"
    '    'lblYear.Text = "2025-1"

    '    Dim dv As DataView = DirectCast(dataSolicitud.Select(DataSourceSelectArguments.Empty), DataView)

    '    '-------------------------------------------------------------
    '    ' Jefe de Departamento para editar estatus '
    '    If lblTipoUsuario.Text = 3 Then

    '        lblEstatusSeleccionado.Text = ddlEstatusJD.SelectedValue

    '        If lblEstatusSeleccionado.Text = 4 Then

    '            dataUpdateSolicitud.Update()
    '            dataMovimientosSolicitud.Insert()
    '            lblMensaje.Text = "Se guardó exitosamente la solicitud"
    '            pnlMensaje.Visible = True
    '            btnFirmarSolicitud.Visible = True
    '            Exit Sub

    '        ElseIf lblEstatusSeleccionado.Text = 6 Then

    '            If txtObservaciones.Text = "" Then
    '                lblMensaje.Text = "Escriba sus observaciones por favor"
    '                txtObservaciones.Focus()
    '                pnlMensaje.Visible = True
    '                Exit Sub
    '            Else
    '                dataMovimientosSolicitud.Insert()
    '                dataUpdateSolicitud.Update()
    '                lblMensaje.Text = "Se guardó exitosamente la solicitud selección"
    '                pnlMensaje.Visible = True
    '                Exit Sub

    '            End If

    '        ElseIf lblEstatusSeleccionado.Text = 7 Then

    '            If txtObservaciones.Text = "" Then
    '                lblMensaje.Text = "Escriba sus observaciones por favor de rechazo"
    '                txtObservaciones.Focus()
    '                pnlMensaje.Visible = True
    '                Exit Sub
    '            Else
    '                dataMovimientosSolicitud.Insert()
    '                dataUpdateSolicitud.Update()
    '                lblMensaje.Text = "Se guardó exitosamente la solicitud"
    '                pnlMensaje.Visible = True
    '                Exit Sub

    '            End If

    '        End If

    '        dataUpdateSolicitud.Update()
    '        dataMovimientosSolicitud.Insert()
    '        lblMensaje.Text = "Se guardó exitosamente la solicitud"
    '        pnlMensaje.Visible = True

    '        '-------------------------------------------------------------
    '        ' Jefe de Telemática para editar estatus '

    '    ElseIf dv.Table.Rows(0)(11).ToString = 1 Or dv.Table.Rows(0)(11).ToString = 3 Or dv.Table.Rows(0)(11).ToString = 5 Then

    '        lblEstatusSeleccionado.Text = ddlEstatusJT.SelectedValue

    '        '--- Opcion 3 - Aprobado por Jefe de Telemática
    '        If lblEstatusSeleccionado.Text = 3 Then
    '            dataMovimientosSolicitud.Insert()
    '            '--- Opcion 2 - En Revision por Jefe de DIB
    '            lblEstatusSeleccionado.Text = 2
    '            dataMovimientosSolicitud.Insert()
    '            dataUpdateSolicitud.Update()
    '            lblMensaje.Text = "Se guardó exitosamente la solicitud"
    '            pnlMensaje.Visible = True
    '            Exit Sub
    '            'End If

    '            '--- Opcion 5 - Observaciones - Jefe Telemática
    '        ElseIf lblEstatusSeleccionado.Text = 5 Then

    '            If txtObservaciones.Text = "" Then
    '                lblMensaje.Text = "Escriba una Observación por favor"
    '                txtObservaciones.Focus()
    '                pnlMensaje.Visible = True
    '                Exit Sub
    '            Else
    '                dataMovimientosSolicitud.Insert()
    '                dataUpdateSolicitud.Update()
    '                lblMensaje.Text = "Se guardó exitosamente la solicitud, se enviara correo con observaciones"
    '                enviarCorreoObservacionJT()
    '                pnlMensaje.Visible = True
    '                Exit Sub

    '            End If

    '            'dataMovimientosSolicitud.Insert()
    '            'dataUpdateSolicitud.Update()
    '            'lblMensaje.Text = "Se guardó exitosamente la solicitud selección de 3 (Aprobado por Jefe Tel, se cambia a Revision por Jefe DIB"
    '            'pnlMensaje.Visible = True

    '        End If

    '        dataUpdateSolicitud.Update()
    '        dataMovimientosSolicitud.Insert()
    '        lblMensaje.Text = "Se guardó exitosamente la solicitud"
    '        pnlMensaje.Visible = True

    '    End If

    '    'dataUpdateSolicitud.Update()
    '    'dataMovimientosSolicitud.Insert()
    '    'lblMensaje.Text = "Se guardó exitosamente la solicitud"
    '    'pnlMensaje.Visible = True
    '    ''MsgBox("Se modificó la información")

    'End Sub

    Protected Sub btnArchivoObsolescencia_Click(sender As Object, e As ImageClickEventArgs) Handles btnArchivoObsolescencia.Click
        pnlModal.Visible = True
        'pdfViewer.Src = ResolveUrl("\Cotizaciones\Campus 2\2025-1\FACULTAD DE INGENIERIA\1003\tickets.pdf")
        'pdfViewer.Src = auxArchivoPlantea.Text
        Dim ruta As String = auxArchivoObsolescencia.Text.Replace(" ", "%20")
        pdfViewer.Src = ResolveUrl(ruta)
    End Sub

    Protected Sub btnArchivoCotizacionBase_Click(sender As Object, e As ImageClickEventArgs) Handles btnArchivoCotizacionBase.Click
        pnlModal.Visible = True
        'pdfViewer.Src = ResolveUrl("\Cotizaciones\Campus 2\2025-1\FACULTAD DE INGENIERIA\1003\tickets.pdf")
        'pdfViewer.Src = auxArchivoPlantea.Text
        Dim ruta As String = auxArchivoCotizacionBase.Text.Replace(" ", "%20")
        pdfViewer.Src = ResolveUrl(ruta)
    End Sub

    Protected Sub btnArchivoPlantea_Click(sender As Object, e As ImageClickEventArgs) Handles btnArchivoPlantea.Click

        pnlModal.Visible = True
        'pdfViewer.Src = ResolveUrl("\Cotizaciones\Campus 2\2025-1\FACULTAD DE INGENIERIA\1003\tickets.pdf")
        'pdfViewer.Src = auxArchivoPlantea.Text
        Dim ruta As String = auxArchivoPlantea.Text.Replace(" ", "%20")
        pdfViewer.Src = ResolveUrl(ruta)

    End Sub

    Protected Sub btnJustificacion_Click(sender As Object, e As ImageClickEventArgs) Handles btnJustificacion.Click

        pnlModal.Visible = True
        'pdfViewer.Src = ResolveUrl("\Cotizaciones\Campus 2\2025-1\FACULTAD DE INGENIERIA\1003\tickets.pdf")
        'pdfViewer.Src = auxArchivoPlantea.Text
        Dim ruta As String = auxArchivoJustifica.Text.Replace(" ", "%20")
        pdfViewer.Src = ResolveUrl(ruta)
    End Sub

    Protected Sub btnAspectos_Click(sender As Object, e As ImageClickEventArgs) Handles btnAspectos.Click
        pnlModal.Visible = True
        'pdfViewer.Src = ResolveUrl("\Cotizaciones\Campus 2\2025-1\FACULTAD DE INGENIERIA\1003\tickets.pdf")
        'pdfViewer.Src = auxArchivoPlantea.Text
        Dim ruta As String = auxArchivoAspectos.Text.Replace(" ", "%20")
        pdfViewer.Src = ResolveUrl(ruta)
    End Sub

    Protected Sub btnEquipos_Click(sender As Object, e As ImageClickEventArgs) Handles btnEquipos.Click
        pnlModal.Visible = True
        'pdfViewer.Src = ResolveUrl("\Cotizaciones\Campus 2\2025-1\FACULTAD DE INGENIERIA\1003\tickets.pdf")
        'pdfViewer.Src = auxArchivoPlantea.Text
        Dim ruta As String = auxArchivoEquipos.Text.Replace(" ", "%20")
        pdfViewer.Src = ResolveUrl(ruta)
    End Sub

    '---------------------------------------------- Codigo anterior ----------------------------------------------
    'Protected Sub btnFirmarSolicitud_Click(sender As Object, e As EventArgs) Handles btnFirmarSolicitud.Click

    '    Dim ruta As String = auxArchivoCotizacionBase.Text.Replace(" ", "%20")
    '    pdfViewer.Src = ResolveUrl(ruta)
    '    pdfViewer.Visible = True
    '    DireccionIPPriv.Text = HttpContext.Current.Request.UserHostAddress
    '    PCName.Text = My.Computer.Name.ToString 'Obtiene el nombre de la PC
    '    Date_Time.Text = DateTime.Now() 'Muestra hora y fecha
    '    MacAddress.Text = GetMacAddress() 'obtiene la Mac Adress
    '    Pais.Text = GetCountryByIP(DireccionIPPriv.Text) 'Obtiene el Pais donde se esta generando el tramite
    '    Ciudad.Text = GetCityByIP(DireccionIPPriv.Text) 'Obtiene el Ciudad y estado donde se esta generando el tramite
    '    'Pais.Text = "Mexico"
    '    'Ciudad.Text = "Mexicali"
    '    'Dim RutaArchivo2 As String = Server.MapPath("~/Docs/" + Session("NoEmpleado").ToString + "/SRF/" + "FIEL_PREDEPA.pdf")
    '    'Dim RutaArchivo2 As String = Server.MapPath("~/Cotizaciones/" + lblUbicacionUsuario.Text + "/" + lblYear.Text + "/" + ddlDependencia.SelectedItem.ToString + "/" + "cotizacion-vobo-" + auxFolio.Text + ".pdf")

    '    Dim RutaArchivo2 As String = Server.MapPath(auxArchivoCotizacionBase.Text)

    '    Cadena_Firma.Text = auxFolio.Text + " " + ddlDependencia.SelectedValue + " " + DireccionIPPriv.Text + " " + PCName.Text + " " + MacAddress.Text + " " + Date_Time.Text + " " + Pais.Text + " " + Ciudad.Text
    '    'Cadena_Mostrar.Text = dv.Table.Rows(0)(0).ToString() + " " + dv.Table.Rows(0)(1).ToString() + " " + dv.Table.Rows(0)(2).ToString() + " " + dv.Table.Rows(0)(3).ToString() + " " + dv.Table.Rows(0)(10).ToString() + " " + dv.Table.Rows(0)(8).ToString() + " " + dv.Table.Rows(0)(25).ToString() + " " + dv.Table.Rows(0)(9).ToString() + " " + dv.Table.Rows(0)(26).ToString() + " " + Date_Time.Text + " " + Pais.Text + " " + Ciudad.Text

    '    MD5Cadena.Text = generarMD5(Cadena_Firma.Text)
    '    SHACadena.Text = generarSHA(Cadena_Firma.Text)


    '    Dim cadenaMD5 As String = ""
    '    Dim cadenaFichero As FileStream
    '    Dim bytesFichero As [Byte]()
    '    Dim MD5Crypto As New MD5CryptoServiceProvider
    '    cadenaFichero = File.Open(RutaArchivo2, FileMode.Open, FileAccess.Read)
    '    bytesFichero = MD5Crypto.ComputeHash(cadenaFichero)
    '    cadenaFichero.Close()
    '    cadenaMD5 = BitConverter.ToString(bytesFichero)
    '    cadenaMD5 = cadenaMD5.Replace("-", "")
    '    MD5_Archivo.Text = cadenaMD5
    '    '///////////////////SHA1 Archivo//////////////////////////////////////////
    '    Dim hash As Object
    '    hash = SHA1.Create()
    '    Dim hashValue() As Byte
    '    Dim fileStream As FileStream = File.OpenRead(RutaArchivo2)
    '    fileStream.Position = 0
    '    hashValue = hash.ComputeHash(fileStream)
    '    Dim hash_hex = PrintByteArray(hashValue)
    '    fileStream.Close()
    '    SHA_Archivo.Text = hash_hex
    '    'SqlDataSource2.Update()
    '    ' pdfvisor.Src = "~/Docs/" + Session("NoEmpleado").ToString + "/SRF/" + "FIEL_PREDEPA.pdf"

    '    'CargarDocumento(auxFolio.Text, ruta)

    '    CargarDocumento(auxFolio.Text, RutaArchivo2)

    'End Sub

    'Private Sub CargarDocumento(documentoId As Integer, documentoPath As String)
    '    ' Obtener información del documento desde la base de datos
    '    'Dim documentoNombre As String = "tesis.pdf" ' Reemplazar con consulta real
    '    'Dim documentoPath As String = Server.MapPath($"~/Documentos/{documentoNombre}")

    '    ViewState("DocumentoId") = documentoId
    '    ViewState("DocumentoPath") = documentoPath
    '    'lblNombreDocumento.Text = documentoNombre

    '    documentoId = CInt(ViewState("DocumentoId"))
    '    documentoPath = CStr(ViewState("DocumentoPath"))
    '    'Dim usuarioId As Integer = CInt(Session("UsuarioId")) ' Asegúrate de tener el ID en sesión
    '    Dim usuarioId As Integer = lblUsuarioSolicitud.Text
    '    'Dim usuarioNombre As String = Session("UsuarioNombre").ToString()
    '    Dim dv As DataView = DirectCast(dataConsultaInformacionJDIB.Select(DataSourceSelectArguments.Empty), DataView)
    '    Dim usuarioNombre As String = dv.Table.Rows(0)(8).ToString
    '    'Dim usuarioNombre As String = "ANA GABRIELA"
    '    Dim fechaFirma As DateTime = DateTime.Now

    '    ' Generar cadena de firma
    '    'Dim cadenaFirma As String = FirmaHelper.GenerarCadenaFirma(usuarioId, documentoId, fechaFirma)
    '    Dim cadenaFirma As String = SHA_Archivo.Text
    '    ' Generar documento con visto bueno
    '    Dim documentoFirmado As Byte() = FirmaHelper.GenerarVistoBuenoConQR(documentoPath, cadenaFirma, usuarioNombre)

    '    ' Guardar en base de datos
    '    GuardarFirmaEnBD(usuarioId, documentoId, cadenaFirma, fechaFirma, documentoFirmado)

    '    ' Descargar el documento firmado
    '    Response.Clear()
    '    Response.ContentType = "application/pdf"
    '    Response.AddHeader("Content-Disposition", "attachment; filename=DocumentoFirmado.pdf")
    '    Response.BinaryWrite(documentoFirmado)
    '    Response.End()

    'End Sub

    'Private Sub GuardarFirmaEnBD(usuarioId As Integer, documentoId As Integer,
    '                       cadenaFirma As String, fechaFirma As DateTime,
    '                       documentoFirmado As Byte())
    '    ' Generar nombre único para el archivo
    '    Dim nombreArchivo As String = $"DocVoBo_{documentoId}_{usuarioId}_{DateTime.Now:yyyyMMddHHmmss}.pdf"
    '    'Dim rutaCompleta As String = Server.MapPath($"~/DocumentosFirmados/{nombreArchivo}")
    '    Dim rutaCompleta As String = Server.MapPath("$" + auxArchivoCotizacionBase.Text.Replace(" ", "%20") + "/{nombreArchivo}")

    '    ' Asegurar que existe el directorio
    '    Directory.CreateDirectory(Path.GetDirectoryName(rutaCompleta))

    '    ' Guardar archivo en el sistema
    '    File.WriteAllBytes(rutaCompleta, documentoFirmado)

    '    ' Guardar metadatos en BD
    '    Dim query As String = "INSERT INTO FirmasElectronicas " &
    '                         "(UsuarioId, DocumentoId, CadenaFirma, FechaFirma, HashDocumento, RutaDocumento) " &
    '                         "VALUES (@UsuarioId, @DocumentoId, @CadenaFirma, @FechaFirma, @HashDocumento, @RutaDocumento)"

    '    Using conn As New SqlConnection(ConfigurationManager.ConnectionStrings("cs_bd_sistema_voz_datos").ConnectionString)
    '        Using cmd As New SqlCommand(query, conn)
    '            cmd.Parameters.AddWithValue("@UsuarioId", usuarioId)
    '            cmd.Parameters.AddWithValue("@DocumentoId", documentoId)
    '            cmd.Parameters.AddWithValue("@CadenaFirma", cadenaFirma)
    '            cmd.Parameters.AddWithValue("@FechaFirma", fechaFirma)
    '            cmd.Parameters.AddWithValue("@HashDocumento", FirmaHelper.GenerarHash(Convert.ToBase64String(documentoFirmado)))
    '            cmd.Parameters.AddWithValue("@RutaDocumento", $"/DocumentosFirmados/{nombreArchivo}")

    '            conn.Open()
    '            cmd.ExecuteNonQuery()
    '        End Using
    '    End Using
    'End Sub
    '---------------------------------------------- Fin Codigo anterior ----------------------------------------------

    Protected Sub btnFirmarSolicitud_Click(sender As Object, e As EventArgs) Handles btnFirmarSolicitud.Click

        Try
            ' Obtener información del sistema y usuario
            DireccionIPPriv.Text = HttpContext.Current.Request.UserHostAddress
            PCName.Text = My.Computer.Name.ToString
            Date_Time.Text = DateTime.Now()
            MacAddress.Text = GetMacAddress()
            Pais.Text = GetCountryByIP(DireccionIPPriv.Text)
            Ciudad.Text = GetCityByIP(DireccionIPPriv.Text)

            ' Mostrar el PDF original
            Dim ruta As String = auxArchivoCotizacionBase.Text.Replace(" ", "%20")
            pdfViewer.Src = ResolveUrl(ruta)
            pdfViewer.Visible = True

            ' Obtener ruta física del archivo
            Dim RutaArchivo2 As String = Server.MapPath(auxArchivoCotizacionBase.Text)

            ' Generar cadenas de firma
            Cadena_Firma.Text = auxFolio.Text + " " + ddlDependencia.SelectedValue + " " + DireccionIPPriv.Text + " " +
                           PCName.Text + " " + MacAddress.Text + " " + Date_Time.Text + " " + Pais.Text + " " + Ciudad.Text

            MD5Cadena.Text = generarMD5(Cadena_Firma.Text)
            SHACadena.Text = generarSHA(Cadena_Firma.Text)

            ' Calcular hash MD5 del archivo
            Dim cadenaMD5 As String = ""
            Using cadenaFichero As FileStream = File.Open(RutaArchivo2, FileMode.Open, FileAccess.Read)
                Dim MD5Crypto As New MD5CryptoServiceProvider
                Dim bytesFichero As Byte() = MD5Crypto.ComputeHash(cadenaFichero)
                cadenaMD5 = BitConverter.ToString(bytesFichero).Replace("-", "")
            End Using
            MD5_Archivo.Text = cadenaMD5

            ' Calcular hash SHA1 del archivo
            Dim hash As Object = SHA1.Create()
            Dim hashValue() As Byte
            Using fileStream As FileStream = File.OpenRead(RutaArchivo2)
                fileStream.Position = 0
                hashValue = hash.ComputeHash(fileStream)
            End Using
            Dim hash_hex As String = PrintByteArray(hashValue)
            SHA_Archivo.Text = hash_hex

            ' Procesar firma del documento
            CargarDocumento(auxFolio.Text, RutaArchivo2)


        Catch ex As Exception
            lblMensaje.Text = "Error al firmar documento: " & ex.Message
            pnlMensaje.Visible = True
            'lblMensaje.ForeColor = Drawing.Color.Red
        End Try

    End Sub

    Private Shared Function GenerarQRCode(content As String, width As Integer, height As Integer) As System.Drawing.Bitmap
        Dim options As New QrCodeEncodingOptions With {
        .DisableECI = True,
.CharacterSet = "UTF-8",
        .Width = width,
        .Height = height
    }

        Dim writer As New BarcodeWriterPixelData() With {
        .Format = BarcodeFormat.QR_CODE,
        .Options = options
    }

        Dim pixelData As PixelData = writer.Write(content)

        ' Convertir a Bitmap
        Dim bitmap As New System.Drawing.Bitmap(pixelData.Width, pixelData.Height,
                                          System.Drawing.Imaging.PixelFormat.Format32bppRgb)
        Dim bitmapData As System.Drawing.Imaging.BitmapData = bitmap.LockBits(
        New System.Drawing.Rectangle(0, 0, pixelData.Width, pixelData.Height),
        System.Drawing.Imaging.ImageLockMode.WriteOnly,
        System.Drawing.Imaging.PixelFormat.Format32bppRgb)

        Try
            System.Runtime.InteropServices.Marshal.Copy(
            pixelData.Pixels,
            0,
            bitmapData.Scan0,
            pixelData.Pixels.Length)
        Finally
            bitmap.UnlockBits(bitmapData)
        End Try

        Return bitmap
    End Function

    Private Shared Sub RegistrarFirmaEnBD(usuarioId As Integer, documentoId As Integer, cadenaFirma As String, hashDocumento As String, rutaDocumento As String)
        Dim connectionString As String = ConfigurationManager.ConnectionStrings("cs_bd_sistema_voz_datos").ConnectionString
        Dim query As String = "INSERT INTO FirmasElectronicas (UsuarioID, DocumentoId, CadenaFirma, FechaFirma, HashDocumento, RutaDocumento) " &
                         "VALUES (@UsuarioID, @DocumentoId, @CadenaFirma, GETDATE(), @HashDocumento, @RutaDocumento)"

        Using connection As New SqlConnection(connectionString)
            Using command As New SqlCommand(query, connection)
                command.Parameters.AddWithValue("@UsuarioID", usuarioId)
                command.Parameters.AddWithValue("@DocumentoId", documentoId)
                command.Parameters.AddWithValue("@CadenaFirma", cadenaFirma)
                command.Parameters.AddWithValue("@HashDocumento", hashDocumento)
                command.Parameters.AddWithValue("@RutaDocumento", rutaDocumento)

                connection.Open()
                command.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Private Sub CargarDocumento(documentoId As Integer, documentoPath As String)
        Try
            ' Verificar que el documento existe
            If Not File.Exists(documentoPath) Then
                Throw New FileNotFoundException("El documento a firmar no existe en la ruta especificada")
            End If

            ' Obtener información del usuario
            'Dim usuarioId As Integer = lblUsuarioSolicitud.Text
            Dim usuarioId As Integer = lblNumRegistroUsuario.Text
            Dim dv As DataView = DirectCast(dataConsultaInformacionJDIB.Select(DataSourceSelectArguments.Empty), DataView)
            Dim usuarioNombre As String = dv.Table.Rows(0)(1).ToString
            Dim firma As String = dv.Table.Rows(0)(6).ToString
            Dim nom As String = dv.Table.Rows(0)(6).ToString
            Dim ap_mat As String = dv.Table.Rows(0)(5).ToString
            Dim ap_pat As String = dv.Table.Rows(0)(4).ToString

            Dim fechaFirma As DateTime = DateTime.Now

            ' Generar cadena de firma (usamos el hash SHA del archivo)
            Dim cadenaFirma As String = SHA_Archivo.Text

            ' Generar documento con visto bueno y QR
            Dim documentoFirmado As Byte() = FirmaHelper.GenerarVistoBuenoConQR(usuarioNombre, documentoPath, cadenaFirma, usuarioId, documentoId, nom, ap_pat, ap_mat, firma, "")

            ' Guardar en sistema de archivos y base de datos
            GuardarFirmaEnBD(usuarioId, documentoId, cadenaFirma, fechaFirma, documentoFirmado)
            Dim rutaVoBo As DataView = DirectCast(dataRutaVoBo.Select(DataSourceSelectArguments.Empty), DataView)
            lblRutaVoBo.Text = rutaVoBo.Table.Rows(0)(6).ToString()
            dataUpdateSolicitudVoBo.Update()
            lblEstatusSeleccionado.Text = ddlEstatusJD.SelectedValue
            dataUpdateSolicitud.Update()
            'dataGuardarObservacionJD.Update()
            dataMovimientosSolicitud.Insert()

            enviarCorreoVoBo()

            lblMensaje.Text = "Se guardó exitosamente la solicitud, se enviará un correo con el VoBo de la solicitud"
            pnlMensaje.Visible = True

            ' Descargar el documento firmado
            Response.Clear()
            Response.ContentType = "application/pdf"
            Response.AddHeader("Content-Disposition", $"attachment; filename=DocumentoFirmado_{documentoId}.pdf")
            Response.BinaryWrite(documentoFirmado)

            Response.End()

        Catch ex As Exception
            Throw New ApplicationException("Error en CargarDocumento: " & ex.Message, ex)
        End Try
    End Sub

    Private Sub GuardarFirmaEnBD(usuarioId As Integer, documentoId As Integer,
                           cadenaFirma As String, fechaFirma As DateTime,
                           documentoFirmado As Byte())
        Try
            ' 1. Crear carpeta DocumentosFirmados si no existe
            Dim carpetaFirmados As String = Server.MapPath("~/DocumentosFirmados/")
            If Not Directory.Exists(carpetaFirmados) Then
                Directory.CreateDirectory(carpetaFirmados)
            End If

            ' 2. Generar nombre único para el archivo firmado
            Dim nombreArchivo As String = $"DocVoBo_{documentoId}_{usuarioId}_{DateTime.Now:yyyyMMddHHmmss}.pdf"
            Dim rutaCompleta As String = Path.Combine(carpetaFirmados, nombreArchivo)

            ' 3. Guardar archivo en el sistema
            File.WriteAllBytes(rutaCompleta, documentoFirmado)

            ' 4. Guardar metadatos en BD (ruta relativa)
            Dim query As String = "INSERT INTO FirmasElectronicas " &
                             "(UsuarioId, DocumentoId, CadenaFirma, FechaFirma, HashDocumento, RutaDocumento, SiVoBo) " &
                             "VALUES (@UsuarioId, @DocumentoId, @CadenaFirma, @FechaFirma, @HashDocumento, @RutaDocumento, @SiVoBo)"

            Using conn As New SqlConnection(ConfigurationManager.ConnectionStrings("cs_bd_sistema_voz_datos").ConnectionString),
              cmd As New SqlCommand(query, conn)

                cmd.Parameters.AddWithValue("@UsuarioId", usuarioId)
                cmd.Parameters.AddWithValue("@DocumentoId", documentoId)
                cmd.Parameters.AddWithValue("@CadenaFirma", cadenaFirma)
                cmd.Parameters.AddWithValue("@FechaFirma", fechaFirma)
                cmd.Parameters.AddWithValue("@HashDocumento", FirmaHelper.GenerarHash(Convert.ToBase64String(documentoFirmado)))
                cmd.Parameters.AddWithValue("@RutaDocumento", $"~/DocumentosFirmados/{nombreArchivo}")
                cmd.Parameters.AddWithValue("@SiVoBo", 1)

                conn.Open()
                cmd.ExecuteNonQuery()
            End Using

        Catch ex As Exception
            Throw New ApplicationException("Error al guardar firma en BD: " & ex.Message, ex)
        End Try
    End Sub

    Public Function PrintByteArray(array() As Byte)
        Dim hex_value As String = ""
        Dim i As Integer
        For i = 0 To array.Length - 1
            hex_value += array(i).ToString("X2")
        Next i
        Return hex_value.ToLower
    End Function

    Public Function generarSHA(sCadena As String) As String
        ' Objeto de codificación
        Dim ueCodigo As New UnicodeEncoding()
        ' Objeto para instanciar las codificación
        Dim SHA As New SHA512Managed
        ' Calcula el valor hash de la cadena recibida
        Dim bHash() As Byte = SHA.ComputeHash(ueCodigo.GetBytes(sCadena))
        ' Convierte el hash en una cadena y lo devuelve
        Return Convert.ToBase64String(bHash)
    End Function

    Public Function generarMD5(sCadena As String) As String
        ' Objeto de codificación
        Dim ueCodigo As New UnicodeEncoding()
        ' Objeto para instanciar las codificación
        Dim Md5 As New MD5CryptoServiceProvider()
        ' Calcula el valor hash de la cadena recibida
        Dim bHash() As Byte = Md5.ComputeHash(ueCodigo.GetBytes(sCadena))
        ' Convierte el hash en una cadena y lo devuelve
        Return Convert.ToBase64String(bHash)
    End Function

    Public Function IPRequestHelper(url As String) As String
        Dim objRequest As HttpWebRequest = DirectCast(WebRequest.Create(url), HttpWebRequest)
        Dim objResponse As HttpWebResponse = DirectCast(objRequest.GetResponse(), HttpWebResponse)
        Dim responseStream As New StreamReader(objResponse.GetResponseStream())
        Dim responseRead As String = responseStream.ReadToEnd()
        responseStream.Close()
        responseStream.Dispose()
        Return responseRead
    End Function

    Public Function GetCityByIP(ipAddress As String) As String
        Dim strReturnVal As String
        Dim ipResponse As String = IPRequestHelper(Convert.ToString("http://ip-api.com/xml/") & ipAddress)
        'return ipResponse;
        Dim ipInfoXML As New XmlDocument()
        ipInfoXML.LoadXml(ipResponse)
        Dim responseXML As XmlNodeList = ipInfoXML.GetElementsByTagName("query")
        Dim dataXML As New NameValueCollection()
        dataXML.Add(responseXML.Item(0).ChildNodes(2).InnerText, responseXML.Item(0).ChildNodes(2).Value)
        'Ciudad
        Try
            strReturnVal = responseXML.Item(0).ChildNodes(5).InnerText.ToString()
            'Codigo Estado
            strReturnVal += "(" + responseXML.Item(0).ChildNodes(3).InnerText.ToString() + ")"
        Catch ex As Exception
            strReturnVal = "Mexicali(BCN)"
        End Try

        Return strReturnVal
    End Function

    Public Function GetCountryByIP(ipAddress As String) As String
        Dim strReturnVal As String
        Dim ipResponse As String = IPRequestHelper(Convert.ToString("http://ip-api.com/xml/") & ipAddress)
        'return ipResponse;
        Dim ipInfoXML As New XmlDocument()
        ipInfoXML.LoadXml(ipResponse)
        Dim responseXML As XmlNodeList = ipInfoXML.GetElementsByTagName("query")
        Dim dataXML As New NameValueCollection()
        dataXML.Add(responseXML.Item(0).ChildNodes(2).InnerText, responseXML.Item(0).ChildNodes(2).Value)
        'Pais
        strReturnVal = responseXML.Item(0).ChildNodes(1).InnerText.ToString()
        'Codigo pais
        strReturnVal += "(" + responseXML.Item(0).ChildNodes(2).InnerText.ToString() + ")"
        Return strReturnVal
    End Function

    Function GetMacAddress()
        Dim nics() As NetworkInterface = NetworkInterface.GetAllNetworkInterfaces
        Return nics(0).GetPhysicalAddress.ToString
    End Function

    Protected Sub btnGuardarObservacion_Click(sender As Object, e As EventArgs) Handles btnGuardarObservacion.Click

        '--------------------------------------------------------
        '----- Jefe de Departamento es el tipo 3 de usuario -----
        '--------------------------------------------------------

        If lblTipoUsuario.Text = 3 Then

            If txtObservaciones.Text = "" Then
                lblMensajeObservaciones.ForeColor = Color.Red
                lblMensajeObservaciones.Text = "Error, favor de escribir una observación. Este campo no puede quedar vacío"
                lblMensajeObservaciones.Visible = True
                txtObservaciones.Focus()

            ElseIf txtObservaciones.Text.Length < 50 Then
                lblMensajeObservaciones.ForeColor = Color.Red
                lblMensajeObservaciones.Text = "Error, la redacción del motivo de rechazo es demasiado breve. Favor de ingresar al menos 50 caracteres para describirlo con mayor detalle"
                lblMensajeObservaciones.Visible = True
                txtObservaciones.Focus()

            Else

                dataGuardarObservacionJD.Insert()
                dataGuardarObservacionJD.Update()
                'dataMovimientosSolicitud.Insert()
                dataUpdateSolicitud.Update()
                pnlEnviarObservacion.Visible = False
                lblMensajeObservaciones.ForeColor = Color.Black
                lblMensajeObservaciones.Visible = True
                lblObservaciones.Visible = False
                txtObservaciones.Visible = False
                btnGuardarObservacion.Visible = False
                lblMensaje.Text = "Se guardó exitosamente la solicitud, se enviará un correo con las observaciones (Jefe Departamento)"
                pnlMensaje.Visible = True
                enviarCorreoObservacionJD()

            End If
            '--------------------------------------------------------
            '----- Jefe de Telemática es el tipo 2 de usuario ------
            '--------------------------------------------------------

        ElseIf lblTipoUsuario.Text = 2 Then
            If txtObservaciones.Text = "" Then
                lblMensajeObservaciones.ForeColor = Color.Red
                lblMensajeObservaciones.Text = "Error, favor de escribir una observación. Este campo no puede quedar vacío"
                lblMensajeObservaciones.Visible = True
                txtObservaciones.Focus()

            ElseIf txtObservaciones.Text.Length < 50 Then
                lblMensajeObservaciones.ForeColor = Color.Red
                lblMensajeObservaciones.Text = "Error, la redacción del motivo de rechazo es demasiado breve. Favor de ingresar al menos 50 caracteres para describirlo con mayor detalle"
                lblMensajeObservaciones.Visible = True
                txtObservaciones.Focus()
            Else
                lblMensajeObservaciones.Visible = False
                dataGuardarObservacionJT.Insert()
                dataGuardarObservacionJT.Update()
                'dataMovimientosSolicitud.Insert()
                dataUpdateSolicitud.Update()
                pnlEnviarObservacion.Visible = False
                lblMensajeObservaciones.ForeColor = Color.Black
                lblMensajeObservaciones.Visible = True
                lblObservaciones.Visible = False
                txtObservaciones.Visible = False
                btnGuardarObservacion.Visible = False
                lblMensaje.Text = "Se guardó exitosamente la solicitud, se enviará un correo con las observaciones (Jefe Telemática)"
                pnlMensaje.Visible = True
                enviarCorreoObservacionJT()

            End If

        End If

    End Sub

    Protected Sub btnAceptarModal_Click(sender As Object, e As EventArgs) Handles btnAceptarModal.Click
        pnlMensaje.Visible = False
    End Sub

    Function enviarCorreoVoBo()

        Try
            Using sw2 As New StringWriter()
                Using hw2 As New HtmlTextWriter(sw2)
                    Dim sr2 As New StringReader(sw2.ToString())
                    Dim mm As New MailMessage()
                    'el correo que va enviar el reporte
                    mm.From = New MailAddress("dib.salas.mxl@uabc.edu.mx", "VoBo Solicitud de Compra (Sistema de Revisión de Proyectos) (Depto. Informática y Bibliotecas Mexicali) - " + Date.Today + "", Encoding.UTF8)
                    mm.To.Add(lblCorreoUsuarioSolicitud.Text) 'AQUI SE AGREGA EL CORREO AL QUE SE VA A ENVIAR

                    mm.CC.Add(lblCorreoJefeDIB.Text)
                    'mm.To.Add(lblCorreoJefeTel.Text)
                    mm.SubjectEncoding = Encoding.UTF8
                    mm.Subject = "VoBo de Solicitud de Compra (Sistema de Revisión de Proyectos) Folio - " + auxFolio.Text + " (" + Date.Today + ")"
                    mm.Body = "<h2>Estimado(a) usuario:</h2>

<p>
    Le informamos que se ha aceptado su solicitud de compra con Folio: <strong>" + auxFolio.Text + "</strong>, con fecha <strong>" + DateAndTime.Today.ToString("dd/MM/yyyy") + "</strong>.
</p>

<h3>Se adjunta el documento con el visto bueno por el Departamento de Informática y Bibliotecas.</h3>

<p>Puede consultar el estatus de su solicitud en el siguiente enlace:<br>
    <a href='https://dib.mxl.uabc.mx/SistemaVD/' style='color: #0056b3;'>https://dib.mxl.uabc.mx/SistemaVD/</a></p>

<p>
    <strong>Importante:</strong> Este correo es una notificación automática, favor de no responder.<br>
    Para cualquier aclaración, por favor contacte al departamento correspondiente.
</p>

<p style=""text-align: center; margin: 10px 0;"" >Atentamente,<br>
Departamento de Informática y Bibliotecas<br>
Universidad Autónoma de Baja California</p>"
                    mm.IsBodyHtml = True
                    mm.Priority = MailPriority.High
                    mm.Attachments.Add(New Attachment(Server.MapPath(lblRutaVoBo.Text))) 'AQUI SE AGREGA UN ADJUNTO AL CORREO
                    'mm.Attachments.Add(New Attachment("~/PresupuestosM/" & Session("folioProvisional").ToString & "/" & "Presupuesto" & Session("folioProvisional").ToString & ".pdf"))
                    Dim smtp As New SmtpClient()
                    smtp.Credentials = New System.Net.NetworkCredential("dib.salas.mxl@uabc.edu.mx", "uwho vhyp mkby fewj")
                    smtp.Port = 587
                    smtp.Host = "smtp.gmail.com"
                    smtp.EnableSsl = True
                    smtp.Send(mm)
                    smtp.Dispose()
                    mm.Dispose()
                    'enviado = True
                End Using
            End Using
        Catch ex As Exception
            Response.Write("<script type='text/javascript'> alert ('No se pudo enviar el correo, deje un correo con su información a dib.sistemas.mxl@uabc.edu.mx') </script>")
        End Try
    End Function

    Function enviarCorreoObservacionJT()

        Dim textoCortado As String = txtObservaciones.Text.Substring(0, 60) + "..."

        Try
            Using sw2 As New StringWriter()
                Using hw2 As New HtmlTextWriter(sw2)
                    Dim sr2 As New StringReader(sw2.ToString())
                    Dim mm As New MailMessage()
                    'el correo que va enviar el reporte
                    mm.From = New MailAddress("dib.salas.mxl@uabc.edu.mx", "Observaciones Solicitud de Compra (Sistema de Revisión de Proyectos) (Depto. Informática y Bibliotecas Mexicali) - " + Date.Today + "", Encoding.UTF8)
                    mm.To.Add(lblCorreoUsuarioSolicitud.Text) 'AQUI SE AGREGA EL CORREO AL QUE SE VA A ENVIAR

                    mm.CC.Add(lblCorreoJefeDIB.Text)
                    'mm.To.Add(lblCorreoJefeTel.Text)
                    mm.SubjectEncoding = Encoding.UTF8
                    mm.Subject = "Observaciones de Solicitud de Compra (Sistema de Revisión de Proyectos) Folio - " + auxFolio.Text + " (" + Date.Today + ")"
                    mm.Body = "<h2>Estimado(a) usuario:</h2>

<p>
    Le informamos que se han registrado observaciones en su solicitud con Folio: <strong>" + auxFolio.Text + "</strong>, con fecha <strong>" + DateAndTime.Today.ToString("dd/MM/yyyy") + "</strong>.
</p>

<h3>Observaciones: </h3>
<p style=""text-align: center; width: 100%;"" ><h3>
" + textoCortado + "
</h3></p>
<p>Puede consultar la observacion completa de su solicitud favor de ingresar al sistema en el siguiente enlace:<br>
    <a href='https://dib.mxl.uabc.mx/SistemaVD/' style='color: #0056b3;'>https://dib.mxl.uabc.mx/SistemaVD/</a></p>

<p>
    <strong>Importante:</strong> Este correo es una notificación automática, favor de no responder.<br>
    Para cualquier aclaración, por favor contacte al departamento correspondiente.
</p>

<p style=""text-align: center; margin: 10px 0;"" >Atentamente,<br>
Departamento de Informática y Bibliotecas<br>
Universidad Autónoma de Baja California</p>"
                    mm.IsBodyHtml = True
                    mm.Priority = MailPriority.High
                    'mm.Attachments.Add(New Attachment(Server.MapPath(lblRutaVoBo.Text))) 'AQUI SE AGREGA UN ADJUNTO AL CORREO
                    'mm.Attachments.Add(New Attachment("~/PresupuestosM/" & Session("folioProvisional").ToString & "/" & "Presupuesto" & Session("folioProvisional").ToString & ".pdf"))
                    Dim smtp As New SmtpClient()
                    smtp.Credentials = New System.Net.NetworkCredential("dib.salas.mxl@uabc.edu.mx", "uwho vhyp mkby fewj")
                    smtp.Port = 587
                    smtp.Host = "smtp.gmail.com"
                    smtp.EnableSsl = True
                    smtp.Send(mm)
                    smtp.Dispose()
                    mm.Dispose()
                    'enviado = True
                End Using
            End Using
        Catch ex As Exception
            Response.Write("<script type='text/javascript'> alert ('No se pudo enviar el correo, deje un correo con su información a dib.sistemas.mxl@uabc.edu.mx') </script>")
        End Try
    End Function

    Function enviarCorreoObservacionJD()

        Dim textoCortado As String = txtObservaciones.Text.Substring(0, 60) + "..."

        Try
            Using sw2 As New StringWriter()
                Using hw2 As New HtmlTextWriter(sw2)
                    Dim sr2 As New StringReader(sw2.ToString())
                    Dim mm As New MailMessage()
                    'el correo que va enviar el reporte
                    mm.From = New MailAddress("dib.salas.mxl@uabc.edu.mx", "Observaciones Solicitud de Compra (Sistema de Revisión de Proyectos) (Depto. Informática y Bibliotecas Mexicali) - " + Date.Today + "", Encoding.UTF8)
                    mm.To.Add(lblCorreoUsuarioSolicitud.Text) 'AQUI SE AGREGA EL CORREO AL QUE SE VA A ENVIAR

                    mm.To.Add(lblCorreoJefeDIB.Text)
                    'mm.To.Add(lblCorreoJefeTel.Text)
                    mm.SubjectEncoding = Encoding.UTF8
                    mm.Subject = "Observaciones de Solicitud de Compra (Sistema de Revisión de Proyectos) Folio - " + auxFolio.Text + " (" + Date.Today + ")"
                    mm.Body = "<h2>Estimado(a) usuario:</h2>

<p>
    Le informamos que se han registrado observaciones en su solicitud con Folio: <strong>" + auxFolio.Text + "</strong>, con fecha <strong>" + DateAndTime.Today.ToString("dd/MM/yyyy") + "</strong>.
</p>

<h3>Observaciones: </h3>
<p style=""text-align: center; width: 100%;"" ><h3>
" + textoCortado + "
</h3></p>
<p>Puede consultar la observacion completa de su solicitud favor de ingresar al sistema en el siguiente enlace:<br>
    <a href='https://dib.mxl.uabc.mx/SistemaVD/' style='color: #0056b3;'>https://dib.mxl.uabc.mx/SistemaVD/</a></p>

<p>
    <strong>Importante:</strong> Este correo es una notificación automática, favor de no responder.<br>
    Para cualquier aclaración, por favor contacte al departamento correspondiente.
</p>

<p style=""text-align: center; margin: 10px 0;"" >Atentamente,<br>
Departamento de Informática y Bibliotecas<br>
Universidad Autónoma de Baja California</p>"
                    mm.IsBodyHtml = True
                    mm.Priority = MailPriority.High
                    'mm.Attachments.Add(New Attachment(Server.MapPath(lblRutaVoBo.Text))) 'AQUI SE AGREGA UN ADJUNTO AL CORREO
                    'mm.Attachments.Add(New Attachment("~/PresupuestosM/" & Session("folioProvisional").ToString & "/" & "Presupuesto" & Session("folioProvisional").ToString & ".pdf"))
                    Dim smtp As New SmtpClient()
                    smtp.Credentials = New System.Net.NetworkCredential("dib.salas.mxl@uabc.edu.mx", "uwho vhyp mkby fewj")
                    smtp.Port = 587
                    smtp.Host = "smtp.gmail.com"
                    smtp.EnableSsl = True
                    smtp.Send(mm)
                    smtp.Dispose()
                    mm.Dispose()
                    'enviado = True
                End Using
            End Using
        Catch ex As Exception
            Response.Write("<script type='text/javascript'> alert ('No se pudo enviar el correo, deje un correo con su información a dib.sistemas.mxl@uabc.edu.mx') </script>")
        End Try
    End Function

    Function enviarCorreoRechazoJD()

        Dim textoCortado As String = txtMotivoRechazo.Text.Substring(0, 60) + "..."

        Try
            Using sw2 As New StringWriter()
                Using hw2 As New HtmlTextWriter(sw2)
                    Dim sr2 As New StringReader(sw2.ToString())
                    Dim mm As New MailMessage()
                    'el correo que va enviar el reporte
                    mm.From = New MailAddress("dib.salas.mxl@uabc.edu.mx", "Rechazo de Solicitud de Compra (Sistema de Revisión de Proyectos) (Depto. Informática y Bibliotecas Mexicali) - " + Date.Today + "", Encoding.UTF8)
                    mm.To.Add(lblCorreoUsuarioSolicitud.Text) 'AQUI SE AGREGA EL CORREO AL QUE SE VA A ENVIAR
                    mm.CC.Add(lblCorreoJefeDIB.Text)
                    'mm.To.Add(lblCorreoJefeTel.Text)
                    mm.SubjectEncoding = Encoding.UTF8
                    mm.Subject = "Rechazo de Solicitud de Compra (Sistema de voz y datos) Folio - " + auxFolio.Text + " (" + Date.Today + ")"
                    mm.Body = "<h2>Estimado(a) usuario:</h2>

<p>
    Por medio del presente le informamos que su solicitud de compra con folio <strong>" + auxFolio.Text + "</strong>, registrada el <strong>" + DateAndTime.Today.ToString("dd/MM/yyyy") + "</strong>, ha sido <span style='color: #e74c3c;'>rechazada</span> por los siguientes motivos:
</p>

<h3 style='color: #2c3e50; border-bottom: 1px solid #eee; padding-bottom: 5px;'>Motivos del rechazo:</h3>
<p style=""text-align: center; width: 100%;"" ><h3>
" + textoCortado + "
</h3></p>


<p>Puede consultar los detalles de esta decisión puede acceder al sistema a través del siguiente enlace:<br>
    <a href='https://dib.mxl.uabc.mx/SistemaVD/' style='color: #0056b3;'>https://dib.mxl.uabc.mx/SistemaVD/</a></p>

<p>
    <strong>Importante:</strong> Este correo es una notificación automática, favor de no responder.<br>
    Para cualquier aclaración, por favor contacte al departamento correspondiente.
</p>

<p style=""text-align: center; margin: 10px 0;"" >Atentamente,<br>
Departamento de Informática y Bibliotecas<br>
Universidad Autónoma de Baja California</p>"
                    mm.IsBodyHtml = True
                    mm.Priority = MailPriority.High
                    'mm.Attachments.Add(New Attachment(Server.MapPath(lblRutaVoBo.Text))) 'AQUI SE AGREGA UN ADJUNTO AL CORREO
                    'mm.Attachments.Add(New Attachment("~/PresupuestosM/" & Session("folioProvisional").ToString & "/" & "Presupuesto" & Session("folioProvisional").ToString & ".pdf"))
                    Dim smtp As New SmtpClient()
                    smtp.Credentials = New System.Net.NetworkCredential("dib.salas.mxl@uabc.edu.mx", "uwho vhyp mkby fewj")
                    smtp.Port = 587
                    smtp.Host = "smtp.gmail.com"
                    smtp.EnableSsl = True
                    smtp.Send(mm)
                    smtp.Dispose()
                    mm.Dispose()
                    'enviado = True
                End Using
            End Using
        Catch ex As Exception
            Response.Write("<script type='text/javascript'> alert ('No se pudo enviar el correo, deje un correo con su información a dib.sistemas.mxl@uabc.edu.mx') </script>")
        End Try
    End Function

    Function enviarCorreoEstatus()

        Try
            Using sw2 As New StringWriter()
                Using hw2 As New HtmlTextWriter(sw2)
                    Dim sr2 As New StringReader(sw2.ToString())
                    Dim mm As New MailMessage()
                    'el correo que va enviar el reporte
                    mm.From = New MailAddress("dib.salas.mxl@uabc.edu.mx", "Actualización de Solicitud de Compra (Sistema de Revisión de Proyectos) (Depto. Informática y Bibliotecas Mexicali) - " + Date.Today + "", Encoding.UTF8)
                    mm.To.Add(lblCorreoUsuarioSolicitud.Text) 'AQUI SE AGREGA EL CORREO AL QUE SE VA A ENVIAR
                    mm.CC.Add(lblCorreoJefeDIB.Text)
                    'mm.To.Add(lblCorreoJefeTel.Text)
                    mm.SubjectEncoding = Encoding.UTF8
                    mm.Subject = "Actualización de Solicitud de Compra (Sistema de voz y datos) Folio - " + auxFolio.Text + " (" + Date.Today + ")"
                    mm.Body = "<h2>Estimado(a) usuario:</h2>

<p>
    Le informamos que se ha cambiado el estado de su solicitud de compra con Folio: <strong>" + auxFolio.Text + "</strong>, con fecha <strong>" + DateAndTime.Today.ToString("dd/MM/yyyy") + "</strong>.
</p>

<p>Puede consultar el estatus de su solicitud en el siguiente enlace:<br>
    <a href='https://dib.mxl.uabc.mx/SistemaVD/' style='color: #0056b3;'>https://dib.mxl.uabc.mx/SistemaVD/</a></p>

<p>
    <strong>Importante:</strong> Este correo es una notificación automática, favor de no responder.<br>
    Para cualquier aclaración, por favor contacte al departamento correspondiente.
</p>

<p style=""text-align: center; margin: 10px 0;"" >Atentamente,<br>
Departamento de Informática y Bibliotecas<br>
Universidad Autónoma de Baja California</p>"
                    mm.IsBodyHtml = True
                    mm.Priority = MailPriority.High
                    'mm.Attachments.Add(New Attachment(Server.MapPath(lblRutaVoBo.Text))) 'AQUI SE AGREGA UN ADJUNTO AL CORREO
                    'mm.Attachments.Add(New Attachment("~/PresupuestosM/" & Session("folioProvisional").ToString & "/" & "Presupuesto" & Session("folioProvisional").ToString & ".pdf"))
                    Dim smtp As New SmtpClient()
                    smtp.Credentials = New System.Net.NetworkCredential("dib.salas.mxl@uabc.edu.mx", "uwho vhyp mkby fewj")
                    smtp.Port = 587
                    smtp.Host = "smtp.gmail.com"
                    smtp.EnableSsl = True
                    smtp.Send(mm)
                    smtp.Dispose()
                    mm.Dispose()
                    'enviado = True
                End Using
            End Using
        Catch ex As Exception
            Response.Write("<script type='text/javascript'> alert ('No se pudo enviar el correo, deje un correo con su información a dib.sistemas.mxl@uabc.edu.mx') </script>")
        End Try
    End Function

    Protected Sub ddlEstatusJT_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlEstatusJT.SelectedIndexChanged

        '--------------------------------------------------------
        '---- El estatus 5 significa que hay una observación ----
        '--------------------------------------------------------
        If ddlEstatusJT.SelectedValue = 5 Then
            pnlEnviarObservacion.Visible = True
            lblObservaciones.Visible = True
            txtObservaciones.Visible = True
            lblEstatusSeleccionado.Text = 5
        End If

    End Sub

    Protected Sub ddlEstatusJD_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlEstatusJD.SelectedIndexChanged

        '--------------------------------------------------------
        '---- El estatus 6 significa que hay una observación ----
        '---- por parte del jefe de departamento ----------------
        '--------------------------------------------------------
        If ddlEstatusJD.SelectedValue = 6 Then
            pnlEnviarObservacion.Visible = True
            lblObservaciones.Visible = True
            txtObservaciones.Visible = True
            lblEstatusSeleccionado.Text = 6
            '---------------------------------------------------
            '---- El estatus 7 significa que fue un rechazo ----
            '---- por parte del jefe de departamento -----------
            '---------------------------------------------------
        ElseIf ddlEstatusJD.SelectedValue = 7 Then
            pnlRechazo.Visible = True
            lblMensajeRechazo.Visible = True
            txtMotivoRechazo.Visible = True
            lblEstatusSeleccionado.Text = 7

        End If
    End Sub

    Protected Sub btnCerrarModalObservacion_Click(sender As Object, e As EventArgs) Handles btnCerrarModalObservacion.Click
        pnlEnviarObservacion.Visible = False
        txtObservaciones.Text = ""
    End Sub

    Protected Sub btnCerrarModalPdf_Click(sender As Object, e As EventArgs) Handles btnCerrarModalPdf.Click
        pnlModal.Visible = False
    End Sub

    Protected Sub btnGuardarSolicitudRechazo_Click(sender As Object, e As EventArgs) Handles btnGuardarSolicitudRechazo.Click

        If lblTipoUsuario.Text = 3 Then

            If txtMotivoRechazo.Text = "" Then
                lblMensajeRechazo.ForeColor = Color.Red
                lblMensajeRechazo.Text = "Error, favor de ingresar el motivo del rechazo. Este campo no puede quedar vacío"
                lblMensajeObservaciones.Visible = True
                txtMotivoRechazo.Focus()
            ElseIf txtMotivoRechazo.Text.Length < 50 Then
                lblMensajeRechazo.ForeColor = Color.Red
                lblMensajeRechazo.Text = "Error, la redacción del motivo de rechazo es demasiado breve. Favor de ingresar al menos 50 caracteres para describirlo con mayor detalle"
                lblMensajeObservaciones.Visible = True
                txtMotivoRechazo.Focus()
            Else

                dataGuardarMotivoRechazoJD.Insert()
                dataGuardarMotivoRechazoJD.Update()
                'dataMovimientosSolicitud.Insert()
                dataUpdateSolicitud.Update()
                pnlModal.Visible = False
                pnlRechazo.Visible = False
                lblMensajeRechazo.Text = ""
                lblMensaje.ForeColor = Color.Black
                lblMensaje.Visible = True
                lblRechazo.Visible = False
                txtMotivoRechazo.Visible = False
                btnGuardarSolicitudRechazo.Visible = False
                lblMensaje.Text = "Se guardó exitosamente la solicitud, se enviará un correo con el motivo de rechazo de la solicitud (Jefe Departamento)"
                enviarCorreoRechazoJD()
                pnlMensaje.Visible = True
            End If
        Else


        End If

    End Sub

    Protected Sub btnCerrarModalRechazo_Click(sender As Object, e As EventArgs) Handles btnCerrarModalRechazo.Click
        pnlRechazo.Visible = False
        txtMotivoRechazo.Text = ""
    End Sub

    Protected Sub btnGuardarSolicitud_Click(sender As Object, e As EventArgs) Handles btnGuardarSolicitud.Click

        If lblTipoUsuario.Text = 2 Then

            If ddlEstatusJT.SelectedValue = 1 Then

                lblMensaje.Text = "Se guardó exitosamente la solicitud, se enviará un correo con el nuevo estatus de la solicitud"
                pnlMensaje.Visible = True

            ElseIf ddlEstatusJT.SelectedValue = 3 Then

                lblEstatusSeleccionado.Text = ddlEstatusJT.SelectedValue
                'lblEstatusSeleccionado.Text = ddlEstatus.SelectedValue
                dataUpdateSolicitud.Update()
                'dataGuardarObservacionJD.Update()
                dataMovimientosSolicitud.Insert()
                lblEstatusSeleccionado.Text = 2
                dataUpdateSolicitud.Update()
                dataMovimientosSolicitud.Insert()
                lblMensajeObservaciones.ForeColor = Color.Black
                lblMensajeObservaciones.Visible = True
                lblObservaciones.Visible = False
                txtObservaciones.Visible = False
                btnGuardarObservacion.Visible = False
                lblMensaje.Text = "Se guardó exitosamente la solicitud, se enviará un correo con el nuevo estatus de la solicitud"
                pnlMensaje.Visible = True
                enviarCorreoEstatus()

            End If

        ElseIf lblTipoUsuario.Text = 3 Then

            If ddlEstatusJD.SelectedValue = 4 Then

                Try
                    ' Obtener información del sistema y usuario
                    DireccionIPPriv.Text = HttpContext.Current.Request.UserHostAddress
                    PCName.Text = My.Computer.Name.ToString
                    Date_Time.Text = DateTime.Now()
                    MacAddress.Text = GetMacAddress()
                    Pais.Text = GetCountryByIP(DireccionIPPriv.Text)
                    Ciudad.Text = GetCityByIP(DireccionIPPriv.Text)

                    ' Mostrar el PDF original
                    Dim ruta As String = auxArchivoCotizacionBase.Text.Replace(" ", "%20")
                    pdfViewer.Src = ResolveUrl(ruta)
                    pdfViewer.Visible = True

                    ' Obtener ruta física del archivo
                    Dim RutaArchivo2 As String = Server.MapPath(auxArchivoCotizacionBase.Text)

                    ' Generar cadenas de firma
                    Cadena_Firma.Text = auxFolio.Text + " " + ddlDependencia.SelectedValue + " " + DireccionIPPriv.Text + " " +
                           PCName.Text + " " + MacAddress.Text + " " + Date_Time.Text + " " + Pais.Text + " " + Ciudad.Text

                    MD5Cadena.Text = generarMD5(Cadena_Firma.Text)
                    SHACadena.Text = generarSHA(Cadena_Firma.Text)

                    ' Calcular hash MD5 del archivo
                    Dim cadenaMD5 As String = ""
                    Using cadenaFichero As FileStream = File.Open(RutaArchivo2, FileMode.Open, FileAccess.Read)
                        Dim MD5Crypto As New MD5CryptoServiceProvider
                        Dim bytesFichero As Byte() = MD5Crypto.ComputeHash(cadenaFichero)
                        cadenaMD5 = BitConverter.ToString(bytesFichero).Replace("-", "")
                    End Using
                    MD5_Archivo.Text = cadenaMD5

                    ' Calcular hash SHA1 del archivo
                    Dim hash As Object = SHA1.Create()
                    Dim hashValue() As Byte
                    Using fileStream As FileStream = File.OpenRead(RutaArchivo2)
                        fileStream.Position = 0
                        hashValue = hash.ComputeHash(fileStream)
                    End Using
                    Dim hash_hex As String = PrintByteArray(hashValue)
                    SHA_Archivo.Text = hash_hex

                    ' Procesar firma del documento
                    CargarDocumento(auxFolio.Text, RutaArchivo2)


                Catch ex As Exception
                    lblMensaje.Text = "Error al firmar documento: " & ex.Message
                    pnlMensaje.Visible = True
                    'lblMensaje.ForeColor = Drawing.Color.Red
                End Try



            ElseIf ddlEstatusJT.SelectedValue = 3 Then

                lblEstatusSeleccionado.Text = ddlEstatusJT.SelectedValue
                'lblEstatusSeleccionado.Text = ddlEstatus.SelectedValue
                dataUpdateSolicitud.Update()
                'dataGuardarObservacionJD.Update()
                dataMovimientosSolicitud.Insert()
                lblEstatusSeleccionado.Text = 2
                dataUpdateSolicitud.Update()
                dataMovimientosSolicitud.Insert()
                lblMensajeObservaciones.ForeColor = Color.Black
                lblMensajeObservaciones.Visible = True
                lblObservaciones.Visible = False
                txtObservaciones.Visible = False
                btnGuardarObservacion.Visible = False
                lblMensaje.Text = "Se guardó exitosamente la solicitud, se enviará un correo con el nuevo estatus de la solicitud"
                pnlMensaje.Visible = True
                enviarCorreoEstatus()

            End If
        End If

        ''lblEstatusSeleccionado.Text = ddlEstatus.SelectedValue
        'dataUpdateSolicitud.Update()
        ''dataGuardarObservacionJD.Update()
        'dataMovimientosSolicitud.Insert()
        'lblEstatusSeleccionado.Text = 2
        'dataUpdateSolicitud.Update()
        'dataMovimientosSolicitud.Insert()
        'lblMensajeObservaciones.ForeColor = Color.Black
        'lblMensajeObservaciones.Visible = True
        'lblObservaciones.Visible = False
        'txtObservaciones.Visible = False
        'btnGuardarObservacion.Visible = False
        'lblMensaje.Text = "Se guardó exitosamente la solicitud, se enviará un correo con el nuevo estatus de la solicitud"
        'pnlMensaje.Visible = True
        'enviarCorreoEstatus()

    End Sub

End Class