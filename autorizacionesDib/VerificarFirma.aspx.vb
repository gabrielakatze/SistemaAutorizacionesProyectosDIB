Imports System.Xml.Linq
Imports System.Globalization
Imports System.IO
Imports System.Data.SqlClient

Partial Class VerificarFirma
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not IsPostBack Then
            Dim documentoId As Integer
            Dim usuarioId As Integer
            Dim firmaId As String = Request.QueryString("firmaId")

            Dim firma As DataView = DirectCast(dataInformacionFirma.Select(DataSourceSelectArguments.Empty), DataView)
            Dim usuarioQueFirmo As String = firma.Table.Rows(0)(8).ToString


            If Not Integer.TryParse(Request.QueryString("docId"), documentoId) OrElse
           Not Integer.TryParse(Request.QueryString("userId"), usuarioId) OrElse
           String.IsNullOrEmpty(firmaId) Then
                MostrarError("Parámetros de verificación incompletos o inválidos.")
                Return
            End If

            ' Verificar en base de datos
            Dim resultado = VerificarFirmaEnBD(documentoId, usuarioId, firmaId)

            ' Mostrar información básica
            lblDocumentoId.Text = documentoId.ToString()
            'lblUsuarioId.Text = usuarioId.ToString()
            lblUsuarioId.Text = usuarioQueFirmo.ToString()
            lblFirmaId.Text = firmaId

            ' Mostrar resultados
            If resultado.Item1 Then
                h2Estado.InnerText = "Firma válida por el Departamento de Informática y Bibliotecas"
                divResultado.Attributes("class") = "result-card valid"
                lblUsuarioId.Text = "Jefe de Departamento de Informática y Bibliotecas"
                Dim infoSolicitud As DataView = DirectCast(dataInformacionSolicitud.Select(DataSourceSelectArguments.Empty), DataView)
                lbDep.Visible = True
                lblDependencia.Text = infoSolicitud.Table.Rows(0)(2).ToString
                'hlDocumento.Text = Server.MapPath(infoSolicitud.Table.Rows(0)(2).ToString)
                hlDocumento.NavigateUrl = ResolveUrl(infoSolicitud.Table.Rows(0)(24).ToString)

                hlDocumento.Visible = True
                pMensaje.InnerHtml = resultado.Item2
            Else
                h2Estado.InnerText = "Firma no válida por el Departamento de Informática y Bibliotecas"
                divResultado.Attributes("class") = "result-card invalid"
                pMensaje.InnerHtml = resultado.Item2
            End If

            divResultado.Visible = True
        End If
    End Sub

    'Private Function VerificarFirmaEnDB(usuario As String, fecha As String, idFirma As String) As Boolean
    '    Dim dbPath As String = Server.MapPath("~/Firmas/Firmas.xml")

    '    If Not File.Exists(dbPath) Then Return False

    '    Dim doc As XDocument = XDocument.Load(dbPath)

    '    For Each firma In doc.Descendants("Firma")
    '        If firma.Element("Usuario").Value = usuario AndAlso
    '           firma.Element("Fecha").Value = fecha AndAlso
    '           firma.Element("ID").Value = idFirma Then
    '            Return True
    '        End If
    '    Next

    '    Return False
    'End Function

    'Private Function VerificarFirmaEnDB(usuario As String, fecha As String, idFirma As String) As Boolean
    '    Try
    '        Dim dbPath As String = Server.MapPath("~/App_Data/Firmas.xml")

    '        If Not File.Exists(dbPath) Then Return False

    '        Dim doc As XDocument = XDocument.Load(dbPath)

    '        For Each firma In doc.Descendants("Firma")
    '            If firma.Element("Usuario").Value = usuario AndAlso
    '                       firma.Element("Fecha").Value = fecha AndAlso
    '                       firma.Element("ID").Value = idFirma Then
    '                Return True
    '            End If
    '        Next

    '    Catch ex As Exception
    '        ' Registrar el error (opcional)
    '        System.Diagnostics.Trace.TraceError("Error al verificar firma: " & ex.Message)
    '        Return False
    '    End Try
    'End Function

    Private Function VerificarFirmaEnBD(documentoId As Integer, usuarioId As Integer, firmaId As String) As Tuple(Of Boolean, String)
        Dim connectionString As String = ConfigurationManager.ConnectionStrings("cs_bd_sistema_voz_datos").ConnectionString
        Dim query As String = "SELECT TOP 1 CadenaFirma, FechaFirma, HashDocumento, RutaDocumento " &
                         "FROM FirmasElectronicas " &
                         "WHERE DocumentoId = @DocumentoId AND UsuarioID = @UsuarioId AND CadenaFirma LIKE @FirmaId + '%' " &
                         "ORDER BY FechaFirma DESC"

        Try
            Using connection As New SqlConnection(connectionString)
                Using command As New SqlCommand(query, connection)
                    command.Parameters.AddWithValue("@DocumentoId", documentoId)
                    command.Parameters.AddWithValue("@UsuarioId", usuarioId)
                    command.Parameters.AddWithValue("@FirmaId", firmaId)

                    connection.Open()
                    Using reader As SqlDataReader = command.ExecuteReader()
                        If reader.HasRows Then
                            reader.Read()

                            ' Verificar que la firma coincida
                            Dim cadenaFirmaDB As String = reader("CadenaFirma").ToString()
                            If Not cadenaFirmaDB.StartsWith(firmaId) Then
                                Return Tuple.Create(False, "La firma no coincide completamente")
                            End If

                            ' Verificar hash del documento (opcional)
                            Dim rutaDocumento As String = reader("RutaDocumento").ToString()
                            Dim hashAlmacenado As String = reader("HashDocumento").ToString()
                            Dim hashCalculado As String = CalcularHashDocumento(rutaDocumento)

                            If hashAlmacenado <> hashCalculado Then
                                Return Tuple.Create(False, "El documento ha sido modificado después de la firma")
                            End If

                            Dim fechaFirma As DateTime = Convert.ToDateTime(reader("FechaFirma"))
                            Return Tuple.Create(True, $"<strong>Fecha de firma: </strong>{fechaFirma.ToString("dd/MM/yyyy HH:mm")}")
                        Else
                            Return Tuple.Create(False, "No se encontró registro de esta firma")
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            ' Registrar el error
            System.Diagnostics.Trace.TraceError("Error al verificar firma en BD: " & ex.Message)
            Return Tuple.Create(False, "Error al verificar la firma: " & ex.Message)
        End Try
    End Function

    Private Shared Function CalcularHashDocumento(rutaDocumento As String) As String
        Using sha256 As Security.Cryptography.SHA256 = Security.Cryptography.SHA256.Create()
            Using stream As FileStream = File.OpenRead(rutaDocumento)
                Dim hashBytes As Byte() = sha256.ComputeHash(stream)
                Return BitConverter.ToString(hashBytes).Replace("-", "").ToLower()
            End Using
        End Using
    End Function

    Private Sub MostrarError(mensaje As String)
        lblError.Text = mensaje
        divError.Visible = True
        divResultado.Visible = False
    End Sub
End Class