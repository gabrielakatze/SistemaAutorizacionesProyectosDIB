Imports System.Security.Cryptography
Imports System.Text
Imports System.IO
Imports iTextSharp.text
Imports iTextSharp.text.pdf
Imports System.Drawing
Imports ZXing.Common
Imports ZXing
Imports ZXing.QrCode
Imports ZXing.Rendering
Imports System.Data.SqlClient

Public Class FirmaHelper
    Public Shared Function GenerarCadenaFirma(usuarioId As Integer, documentoId As Integer, fecha As DateTime) As String
        Dim cadenaBase = $"{usuarioId}|{documentoId}|{fecha:yyyyMMddHHmmss}"
        Return GenerarHash(cadenaBase)
    End Function

    Public Shared Function GenerarHash(texto As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = sha256.ComputeHash(Encoding.UTF8.GetBytes(texto))
            Dim builder As New StringBuilder()

            For i As Integer = 0 To bytes.Length - 1
                builder.Append(bytes(i).ToString("x2"))
            Next

            Return builder.ToString()
        End Using
    End Function

    ''Prueba antes del 25 este se comento este dia
    'Public Shared Function GenerarVistoBuenoConQR(documentoPath As String, cadenaFirma As String, usuarioNombre As String) As Byte()
    '    Try
    '        Using ms As New MemoryStream()
    '            Dim documentoBytes As Byte() = File.ReadAllBytes(documentoPath)

    '            Using reader As New PdfReader(documentoBytes)
    '                Using stamper As New PdfStamper(reader, ms)
    '                    ' Configuración común
    '                    Dim baseFont As iTextSharp.text.pdf.BaseFont = iTextSharp.text.pdf.BaseFont.CreateFont(
    '                    iTextSharp.text.pdf.BaseFont.HELVETICA,
    '                    iTextSharp.text.pdf.BaseFont.CP1252,
    '                    iTextSharp.text.pdf.BaseFont.NOT_EMBEDDED)

    '                    Dim fontSize As Single = 8
    '                    Dim marginBottom As Single = 20

    '                    ' Generar QR
    '                    Dim qrContent As String = $"FIRMA ELECTRÓNICA|Usuario:{usuarioNombre}|Fecha:{DateTime.Now:yyyyMMddHHmmss}|ID:{cadenaFirma.Substring(0, 12)}"
    '                    Dim qrBitmap As System.Drawing.Bitmap = GenerarQRCode(qrContent, 150, 150)
    '                    Dim qrImage As iTextSharp.text.Image = iTextSharp.text.Image.GetInstance(qrBitmap, System.Drawing.Imaging.ImageFormat.Png)
    '                    qrImage.ScaleAbsolute(50, 50)

    '                    For pageNum As Integer = 1 To reader.NumberOfPages
    '                        Dim pagina As iTextSharp.text.pdf.PdfContentByte = stamper.GetOverContent(pageNum)
    '                        Dim pageSize As iTextSharp.text.Rectangle = reader.GetPageSize(pageNum)

    '                        ' Posición (esquina inferior derecha)
    '                        Dim blockWidth As Single = 180
    '                        Dim x As Single = pageSize.Width - blockWidth - 20
    '                        Dim y As Single = marginBottom

    '                        ' Agregar QR
    '                        qrImage.SetAbsolutePosition(x + blockWidth - 60, y + 10)
    '                        pagina.AddImage(qrImage)

    '                        ' Texto de firma
    '                        pagina.BeginText()
    '                        pagina.SetFontAndSize(baseFont, fontSize)
    '                        pagina.SetColorFill(iTextSharp.text.BaseColor.DARK_GRAY)

    '                        pagina.ShowTextAligned(iTextSharp.text.pdf.PdfContentByte.ALIGN_LEFT, "FIRMA ELECTRÓNICA", x, y + 40, 0)
    '                        pagina.ShowTextAligned(iTextSharp.text.pdf.PdfContentByte.ALIGN_LEFT, $"Usuario: {usuarioNombre}", x, y + 30, 0)
    '                        pagina.ShowTextAligned(iTextSharp.text.pdf.PdfContentByte.ALIGN_LEFT, $"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}", x, y + 20, 0)
    '                        pagina.ShowTextAligned(iTextSharp.text.pdf.PdfContentByte.ALIGN_LEFT, $"ID: {cadenaFirma.Substring(0, 10)}...", x, y + 10, 0)

    '                        pagina.EndText()

    '                        ' Marco decorativo
    '                        pagina.RoundRectangle(x - 2, y - 2, blockWidth + 4, 60, 3)
    '                        pagina.SetColorStroke(iTextSharp.text.BaseColor.LIGHT_GRAY)
    '                        pagina.Stroke()
    '                    Next
    '                End Using
    '            End Using

    '            Return ms.ToArray()
    '        End Using
    '    Catch ex As Exception
    '        Throw New ApplicationException("Error al generar documento con QR: " & ex.Message, ex)
    '    End Try
    'End Function

    '.-----------Anterior al nuevo
    'Public Shared Function GenerarVistoBuenoConQR(documentoPath As String, cadenaFirma As String, usuarioNombre As String, Optional baseUrl As String = "") As Byte()
    '    Try
    '        ' Si no se proporciona baseUrl, usar la del sitio actual
    '        If String.IsNullOrEmpty(baseUrl) Then
    '            baseUrl = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority)
    '        End If

    '        Using ms As New MemoryStream()
    '            Dim documentoBytes As Byte() = File.ReadAllBytes(documentoPath)

    '            Using reader As New PdfReader(documentoBytes)
    '                Using stamper As New PdfStamper(reader, ms)
    '                    ' Configuración común
    '                    Dim baseFont As iTextSharp.text.pdf.BaseFont = iTextSharp.text.pdf.BaseFont.CreateFont(
    '                    iTextSharp.text.pdf.BaseFont.HELVETICA,
    '                    iTextSharp.text.pdf.BaseFont.CP1252,
    '                    iTextSharp.text.pdf.BaseFont.NOT_EMBEDDED)

    '                    Dim fontSize As Single = 8
    '                    Dim marginBottom As Single = 20

    '                    ' Generar URL de verificación
    '                    Dim fechaHora As String = DateTime.Now.ToString("yyyyMMddHHmmss")
    '                    Dim idFirma As String = cadenaFirma.Substring(0, 12)
    '                    Dim qrContent As String = $"{baseUrl}/VerificarFirma.aspx?user={HttpUtility.UrlEncode(usuarioNombre)}&date={fechaHora}&id={idFirma}"

    '                    ' Generar QR
    '                    Dim qrBitmap As System.Drawing.Bitmap = GenerarQRCode(qrContent, 150, 150)
    '                    Dim qrImage As iTextSharp.text.Image = iTextSharp.text.Image.GetInstance(qrBitmap, System.Drawing.Imaging.ImageFormat.Png)
    '                    qrImage.ScaleAbsolute(50, 50)

    '                    For pageNum As Integer = 1 To reader.NumberOfPages
    '                        Dim pagina As iTextSharp.text.pdf.PdfContentByte = stamper.GetOverContent(pageNum)
    '                        Dim pageSize As iTextSharp.text.Rectangle = reader.GetPageSize(pageNum)

    '                        ' Posición (esquina inferior derecha)
    '                        Dim blockWidth As Single = 180
    '                        Dim x As Single = pageSize.Width - blockWidth - 20
    '                        Dim y As Single = marginBottom

    '                        ' Agregar QR
    '                        qrImage.SetAbsolutePosition(x + blockWidth - 60, y + 10)
    '                        pagina.AddImage(qrImage)

    '                        ' Texto de firma
    '                        pagina.BeginText()
    '                        pagina.SetFontAndSize(baseFont, fontSize)
    '                        pagina.SetColorFill(iTextSharp.text.BaseColor.DARK_GRAY)

    '                        pagina.ShowTextAligned(iTextSharp.text.pdf.PdfContentByte.ALIGN_LEFT, "FIRMA ELECTRÓNICA", x, y + 40, 0)
    '                        pagina.ShowTextAligned(iTextSharp.text.pdf.PdfContentByte.ALIGN_LEFT, $"Usuario: {usuarioNombre}", x, y + 30, 0)
    '                        pagina.ShowTextAligned(iTextSharp.text.pdf.PdfContentByte.ALIGN_LEFT, $"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}", x, y + 20, 0)
    '                        pagina.ShowTextAligned(iTextSharp.text.pdf.PdfContentByte.ALIGN_LEFT, $"ID: {idFirma}", x, y + 10, 0)

    '                        pagina.EndText()

    '                        ' Marco decorativo
    '                        pagina.RoundRectangle(x - 2, y - 2, blockWidth + 4, 60, 3)
    '                        pagina.SetColorStroke(iTextSharp.text.BaseColor.LIGHT_GRAY)
    '                        pagina.Stroke()
    '                    Next
    '                End Using
    '            End Using

    '            ' Registrar la firma en tu base de datos
    '            RegistrarFirma(usuarioNombre, DateTime.Now, cadenaFirma.Substring(0, 12))

    '            Return ms.ToArray()
    '        End Using
    '    Catch ex As Exception
    '        Throw New ApplicationException("Error al generar documento con QR: " & ex.Message, ex)
    '    End Try
    'End Function


    'Private Shared Sub RegistrarFirma(usuario As String, fecha As String, idFirma As String)
    '    ' Implementación de registro en base de datos
    '    ' Puedes usar SQL Server, XML, o cualquier otro método
    '    Dim dbPath As String = HttpContext.Current.Server.MapPath("~/Firmas/Firmas.xml")
    '    Dim doc As XDocument

    '    If File.Exists(dbPath) Then
    '        doc = XDocument.Load(dbPath)
    '    Else
    '        doc = New XDocument(New XElement("Firmas"))
    '    End If

    '    doc.Root.Add(New XElement("Firma",
    '                New XElement("Usuario", usuario),
    '                New XElement("Fecha", fecha),
    '                New XElement("ID", idFirma)))

    '    doc.Save(dbPath)
    'End Sub
    '------------------------

    'Public Shared Function GenerarVistoBuenoConQR(nombreUsuario As String, documentoPath As String, cadenaFirma As String, usuarioId As Integer, documentoId As Integer, Optional baseUrl As String = "") As Byte()
    '    Try
    '        ' Si no se proporciona baseUrl, usar la del sitio actual
    '        If String.IsNullOrEmpty(baseUrl) Then
    '            baseUrl = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority)
    '        End If

    '        ' Calcular hash del documento
    '        Dim hashDocumento As String = CalcularHashDocumento(documentoPath)

    '        Using ms As New MemoryStream()
    '            Dim documentoBytes As Byte() = File.ReadAllBytes(documentoPath)

    '            Using reader As New PdfReader(documentoBytes)
    '                Using stamper As New PdfStamper(reader, ms)
    '                    ' Configuración común
    '                    Dim baseFont As iTextSharp.text.pdf.BaseFont = iTextSharp.text.pdf.BaseFont.CreateFont(
    '                    iTextSharp.text.pdf.BaseFont.HELVETICA,
    '                    iTextSharp.text.pdf.BaseFont.CP1252,
    '                    iTextSharp.text.pdf.BaseFont.NOT_EMBEDDED)

    '                    Dim fontSize As Single = 8
    '                    Dim marginBottom As Single = 20

    '                    ' Generar URL de verificación
    '                    Dim fechaHora As String = DateTime.Now.ToString("yyyyMMddHHmmss")
    '                    Dim idFirma As String = cadenaFirma.Substring(0, 12)
    '                    'Dim qrContent As String = $"~/VerificarFirma.aspx?docId={documentoId}&userId={usuarioId}&firmaId={idFirma}"
    '                    Dim qrContent As String = $"{HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority)}{VirtualPathUtility.ToAbsolute("~/VerificarFirma.aspx")}?docId={documentoId}&userId={usuarioId}&firmaId={idFirma}"


    '                    ' Generar QR
    '                    Dim qrBitmap As System.Drawing.Bitmap = GenerarQRCode(qrContent, 150, 150)
    '                    Dim qrImage As iTextSharp.text.Image = iTextSharp.text.Image.GetInstance(qrBitmap, System.Drawing.Imaging.ImageFormat.Png)
    '                    qrImage.ScaleAbsolute(50, 50)

    '                    For pageNum As Integer = 1 To reader.NumberOfPages
    '                        Dim pagina As iTextSharp.text.pdf.PdfContentByte = stamper.GetOverContent(pageNum)
    '                        Dim pageSize As iTextSharp.text.Rectangle = reader.GetPageSize(pageNum)

    '                        ' Posición (esquina inferior derecha)
    '                        Dim blockWidth As Single = 180
    '                        Dim x As Single = pageSize.Width - blockWidth - 20
    '                        Dim y As Single = marginBottom

    '                        ' Agregar QR
    '                        qrImage.SetAbsolutePosition(x + blockWidth - 60, y + 10)
    '                        pagina.AddImage(qrImage)

    '                        ' Texto de firma
    '                        pagina.BeginText()
    '                        pagina.SetFontAndSize(baseFont, fontSize)
    '                        pagina.SetColorFill(iTextSharp.text.BaseColor.DARK_GRAY)

    '                        pagina.ShowTextAligned(iTextSharp.text.pdf.PdfContentByte.ALIGN_LEFT, "Visto Bueno", x, y + 40, 0)
    '                        pagina.ShowTextAligned(iTextSharp.text.pdf.PdfContentByte.ALIGN_LEFT, $"Usuario: {nombreUsuario}", x, y + 30, 0)
    '                        pagina.ShowTextAligned(iTextSharp.text.pdf.PdfContentByte.ALIGN_LEFT, $"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}", x, y + 20, 0)
    '                        'pagina.ShowTextAligned(iTextSharp.text.pdf.PdfContentByte.ALIGN_LEFT, $"ID Doc: {documentoId}", x, y + 10, 0)
    '                        pagina.ShowTextAligned(iTextSharp.text.pdf.PdfContentByte.ALIGN_LEFT, $"Cadena Firma: {idFirma}", x, y + 10, 0)

    '                        pagina.EndText()

    '                        ' Marco decorativo
    '                        pagina.RoundRectangle(x - 2, y - 2, blockWidth + 4, 60, 3)
    '                        pagina.SetColorStroke(iTextSharp.text.BaseColor.LIGHT_GRAY)
    '                        pagina.Stroke()
    '                    Next
    '                End Using
    '            End Using

    '            ' Registrar la firma en la base de datos
    '            RegistrarFirmaEnBD(usuarioId, documentoId, cadenaFirma, hashDocumento, documentoPath)

    '            Return ms.ToArray()
    '        End Using
    '    Catch ex As Exception
    '        Throw New ApplicationException("Error al generar documento con QR: " & ex.Message, ex)
    '    End Try
    'End Function



    Public Shared Function GenerarVistoBuenoConQR(nombreUsuario As String, documentoPath As String, cadenaFirma As String, usuarioId As Integer, documentoId As Integer, nom As String, ap_pat As String, ap_mat As String, firma As String, Optional baseUrl As String = "") As Byte()
        Try
            ' Configuración inicial
            If String.IsNullOrEmpty(baseUrl) Then
                baseUrl = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority)
            End If

            Dim hashDocumento As String = CalcularHashDocumento(documentoPath)
            Dim contraseñaPropietario As String = $"D18U@8C{usuarioId}{documentoId}"
            Dim documentoBytes As Byte() = File.ReadAllBytes(documentoPath)

            Using msOutput As New MemoryStream()
                ' PRIMERA PASADA: Añadir contenido (firmas y QR)
                Using msTemporal As New MemoryStream()
                    Using reader As New PdfReader(documentoBytes)
                        Using stamper As New PdfStamper(reader, msTemporal)
                            ' Configuración común
                            Dim baseFont As BaseFont = BaseFont.CreateFont(
                            BaseFont.HELVETICA,
                            BaseFont.CP1252,
                            BaseFont.NOT_EMBEDDED)

                            ' Generar QR
                            Dim idFirma As String = cadenaFirma.Substring(0, 12)
                            Dim qrContent As String = $"{baseUrl}{VirtualPathUtility.ToAbsolute("~/VerificarFirma.aspx")}?docId={documentoId}&userId={usuarioId}&firmaId={idFirma}"
                            Dim qrBitmap As System.Drawing.Bitmap = GenerarQRCode(qrContent, 150, 150)

                            Dim qrImage As iTextSharp.text.Image = iTextSharp.text.Image.GetInstance(qrBitmap, System.Drawing.Imaging.ImageFormat.Png)
                            qrImage.ScaleAbsolute(70, 70)

                            ' Añadir contenido a cada página
                            For pageNum As Integer = 1 To reader.NumberOfPages
                                Dim pagina As iTextSharp.text.pdf.PdfContentByte = stamper.GetOverContent(pageNum)
                                Dim pageSize As iTextSharp.text.Rectangle = reader.GetPageSize(pageNum)
                                Dim blockWidth As Single = 200
                                Dim x As Single = pageSize.Width - blockWidth - 30
                                Dim y As Single = 12 ' marginBottom

                                ' Agregar QR
                                qrImage.SetAbsolutePosition(x + blockWidth - 60, y + 5)
                                pagina.AddImage(qrImage)

                                ' Texto de firma
                                pagina.BeginText()
                                pagina.SetFontAndSize(baseFont, 7) ' fontSize
                                'pagina.SetColorFill(BaseColor.DARK_GRAY)
                                Dim boldFont As BaseFont = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.WINANSI, BaseFont.NOT_EMBEDDED)
                                pagina.SetFontAndSize(boldFont, 12) ' Tamaño 12 y negrita
                                pagina.ShowTextAligned(PdfContentByte.ALIGN_LEFT, "DIB VoBo", x, y + 60, 0)

                                pagina.SetFontAndSize(baseFont, 7) ' fontSize
                                pagina.ShowTextAligned(PdfContentByte.ALIGN_LEFT, $"Usuario: {nombreUsuario}", x, y + 50, 0)
                                pagina.ShowTextAligned(PdfContentByte.ALIGN_LEFT, $"Nombre: {nom}", x, y + 40, 0)
                                pagina.ShowTextAligned(PdfContentByte.ALIGN_LEFT, $"Apellidos:{ap_pat} {ap_mat}", x, y + 30, 0)
                                pagina.ShowTextAligned(PdfContentByte.ALIGN_LEFT, $"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}", x, y + 20, 0)
                                pagina.ShowTextAligned(PdfContentByte.ALIGN_LEFT, $"Cadena Firma: {idFirma}", x, y + 10, 0)
                                pagina.EndText()

                                ' Marco decorativo
                                pagina.RoundRectangle(x - 5, y - 3, blockWidth + 10, 80, 4)
                                pagina.SetColorStroke(BaseColor.LIGHT_GRAY)
                                pagina.Stroke()
                            Next
                        End Using
                    End Using
                    documentoBytes = msTemporal.ToArray()
                End Using

                ' SEGUNDA PASADA: Aplicar protección
                Using readerProtegido As New PdfReader(documentoBytes)
                    ' Configurar para mantener la estructura original
                    readerProtegido.RemoveUsageRights()

                    Using stamperProtegido As New PdfStamper(readerProtegido, msOutput)
                        ' Aplicar protección
                        stamperProtegido.SetEncryption(
                        Nothing, ' Sin contraseña de usuario
                        Encoding.UTF8.GetBytes(contraseñaPropietario), ' Contraseña propietario
                        PdfWriter.ALLOW_PRINTING Or PdfWriter.ALLOW_COPY,
                        PdfWriter.ENCRYPTION_AES_256
                    )
                    End Using
                End Using

                ' Registrar en BD
                RegistrarFirmaEnBD(usuarioId, documentoId, cadenaFirma, hashDocumento, documentoPath)

                Return msOutput.ToArray()
            End Using
        Catch ex As Exception
            Throw New ApplicationException("Error al generar documento con QR: " & ex.Message, ex)
        End Try
    End Function



    Private Shared Sub RegistrarFirmaEnBD(usuarioId As Integer, documentoId As Integer, cadenaFirma As String, hashDocumento As String, rutaDocumento As String)

        Dim connectionString As String = ConfigurationManager.ConnectionStrings("cs_bd_sistema_voz_datos").ConnectionString
        Dim query As String = "INSERT INTO FirmasElectronicas (UsuarioID, DocumentoId, CadenaFirma, FechaFirma, HashDocumento, RutaDocumento,SiVoBo) " &
                         "VALUES (@UsuarioID, @DocumentoId, @CadenaFirma, GETDATE(), @HashDocumento, @RutaDocumento, @SiVoBo)"

        Using connection As New SqlConnection(connectionString)
            Using command As New SqlCommand(query, connection)
                command.Parameters.AddWithValue("@UsuarioID", usuarioId)
                command.Parameters.AddWithValue("@DocumentoId", documentoId)
                command.Parameters.AddWithValue("@CadenaFirma", cadenaFirma)
                command.Parameters.AddWithValue("@HashDocumento", hashDocumento)
                command.Parameters.AddWithValue("@RutaDocumento", rutaDocumento)
                command.Parameters.AddWithValue("@SiVoBo", 0)
                connection.Open()
                command.ExecuteNonQuery()
            End Using
        End Using


    End Sub

    Private Shared Function CalcularHashDocumento(rutaDocumento As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Using stream As FileStream = File.OpenRead(rutaDocumento)
                Dim hashBytes As Byte() = sha256.ComputeHash(stream)
                Return BitConverter.ToString(hashBytes).Replace("-", "").ToLower()
            End Using
        End Using
    End Function

    Private Function VerificarFirmaEnBD(documentoId As Integer, usuarioId As Integer, firmaId As String) As Tuple(Of Boolean, String)
        Dim connectionString As String = ConfigurationManager.ConnectionStrings("cs_bd_sistema_voz_datos").ConnectionString
        Dim query As String = "SELECT TOP 1 CadenaFirma, FechaFirma, HashDocumento, RutaDocumento " &
                         "FROM TuTablaFirmas " &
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
                            Return Tuple.Create(True, $"Documento firmado válido. Fecha de firma: {fechaFirma.ToString("dd/MM/yyyy HH:mm")}")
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

    Private Shared Function GenerarQRCode(content As String, width As Integer, height As Integer) As System.Drawing.Bitmap
        Dim options As New QrCodeEncodingOptions With {
        .DisableECI = True,
.CharacterSet = "UTF-8",
        .Width = width,
        .Height = height
    }

        Dim writer As New BarcodeWriterPixelData() With {
        .Format = BarcodeFormat.QR_CODE,
        .options = options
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

    'Public Shared Function GenerarVistoBueno(documentoPath As String, cadenaFirma As String, usuarioNombre As String) As Byte()
    '    ' Leer el documento original
    '    Dim documentoBytes As Byte() = File.ReadAllBytes(documentoPath)
    '    Dim documentoHash As String = GenerarHash(Convert.ToBase64String(documentoBytes))

    '    ' Crear un PDF con el visto bueno (requiere iTextSharp)
    '    ' Nota: Necesitarás agregar la referencia a iTextSharp (NuGet Package)
    '    Using ms As New MemoryStream()
    '        Using reader As New iTextSharp.text.pdf.PdfReader(documentoBytes)
    '            Using stamper As New iTextSharp.text.pdf.PdfStamper(reader, ms)
    '                Dim canvas As iTextSharp.text.pdf.PdfContentByte = stamper.GetOverContent(reader.NumberOfPages)

    '                ' Agregar texto del visto bueno
    '                canvas.BeginText()
    '                canvas.SetFontAndSize(iTextSharp.text.pdf.BaseFont.CreateFont(), 10)
    '                canvas.SetRGBColorFill(0, 0, 0)
    '                canvas.ShowTextAligned(iTextSharp.text.pdf.PdfContentByte.ALIGN_LEFT,
    '                                      $"VISTO BUENO", 50, 50, 0)
    '                canvas.ShowTextAligned(iTextSharp.text.pdf.PdfContentByte.ALIGN_LEFT,
    '                                      $"Usuario: {usuarioNombre}", 50, 40, 0)
    '                canvas.ShowTextAligned(iTextSharp.text.pdf.PdfContentByte.ALIGN_LEFT,
    '                                      $"Fecha: {DateTime.Now.ToString("dd/MM/yyyy HH:mm")}", 50, 30, 0)
    '                canvas.ShowTextAligned(iTextSharp.text.pdf.PdfContentByte.ALIGN_LEFT,
    '                                      $"Firma electrónica: {cadenaFirma.Substring(0, 12)}...", 50, 20, 0)
    '                canvas.EndText()
    '            End Using
    '        End Using

    '        Return ms.ToArray()
    '    End Using
    'End Function

    'Public Shared Function ValidarFirma(usuarioId As Integer, documentoId As Integer, fechaFirma As DateTime, cadenaFirma As String) As Boolean
    '    Dim cadenaGenerada = GenerarCadenaFirma(usuarioId, documentoId, fechaFirma)
    '    Return cadenaGenerada = cadenaFirma
    'End Function
End Class

