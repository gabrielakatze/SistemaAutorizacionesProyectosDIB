Imports System.Data.SqlClient
Imports System.IO
Imports System.Net.Mail
Imports System.Security.Authentication.ExtendedProtection
Imports System.Web.Services.Description

Public Class WebForm1
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        ScriptManager.GetCurrent(Me).RegisterPostBackControl(btnAgregarSolicitud)

        If Session("Login") = Nothing Then
            Response.Redirect("Default.aspx")
        End If

        Dim correosJefes As DataView = DirectCast(dataCorreosJefes.Select(DataSourceSelectArguments.Empty), DataView)
        lblCorreoJefeDIB.Text = correosJefes.Table.Rows(0)(9).ToString
        lblCorreoJefeTel.Text = correosJefes.Table.Rows(1)(9).ToString

        lblUsuarioElabora.Text = Session("Usuario")
        lblNumRegistroUsuario.Text = Session("NumRegistroUsuario")
        ddlDependencia.SelectedValue = Session("Dependencia")
        lblDependenciaUsuario.Text = Session("Dependencia")
        lblCorreoUsuario.Text = Session("CorreoUsuario")

        Dim ubicacion As DataView = DirectCast(dataDependenciaUbicacion.Select(DataSourceSelectArguments.Empty), DataView)
        ddlUbicacion.SelectedValue = ubicacion.Table.Rows(0)(5).ToString

        Dim dv As DataView = DirectCast(dataConsultaFolio.Select(DataSourceSelectArguments.Empty), DataView)
        Dim dvMax As DataView = DirectCast(dataConsultaFolioMax.Select(DataSourceSelectArguments.Empty), DataView)

        If dvMax.Count = 1 And IsDBNull(dvMax.Table.Rows(0)(0)) Then
            'MsgBox("Está vacía la tabla")
            auxFolio.Text = 1000
            'lbNumFolio.Text = 1000
        Else
            auxFolio.Text = dvMax.Table.Rows(0)(0).ToString + 1
            'lbNumFolio.Text = dvMax.Table.Rows(0)(0).ToString + 1
        End If

        If IsPostBack Then
            ' Verificar si hay archivos subidos y guardarlos temporalmente
            'SaveUploadedFiles()
        End If


    End Sub

    Public Function IsAlphaNumeric(ByVal NFile As String) As Boolean
        Dim sTemp As String
        Dim iLen As Integer
        Dim iCtr As Integer
        Dim sChar As String
        sTemp = NFile
        iLen = Len(sTemp)
        If iLen > 0 Then
            For iCtr = 1 To iLen
                sChar = Mid(sTemp, iCtr, 1)
                If Not sChar Like "[0-9A-Za-z._-]" Then
                    IsAlphaNumeric = False
                    Exit Function
                End If
            Next
            IsAlphaNumeric = True
        End If
        Return IsAlphaNumeric
    End Function

    Public Function IsValidFileName(ByVal fileName As String) As Boolean
        If String.IsNullOrEmpty(fileName) Then Return False

        For i As Integer = 0 To fileName.Length - 1
            Dim c As Char = fileName(i)

            ' Permitir: letras (a-z, A-Z), números (0-9), guión bajo (_), guión (-) y espacio
            If Not (Char.IsLetterOrDigit(c) OrElse c = "_"c OrElse c = "-"c OrElse c = " "c OrElse c = "."c) Then
                Return False
            End If
        Next

        Return True
    End Function

    Public Function Valida_Documentos() As Integer

        Dim todo_bien As Integer = 1

        Try
            '---------------------------------------- File Obsolescencia --------------------------------------------------
            If fileObsolescencia.HasFile Then
                'Obtiene la extencion
                Dim ext As String = fileObsolescencia.PostedFile.FileName
                ext = ext.Substring(ext.LastIndexOf(".") + 1).ToLower()
                'Obtiene el nombre del archivo
                Dim NFile As String = fileObsolescencia.PostedFile.FileName
                NFile = NFile.Substring(NFile.LastIndexOf("\") + 1).ToLower()

                'If IsAlphaNumeric(LCase(NFile)) = False Then
                If IsValidFileName(LCase(NFile)) = False Then
                    Response.Write("<script type='text/javascript'> alert('El nombre del archivo NO ES VÁLIDO, comillas dobles, acentos ni caracteres especiales (| ° ¬ !  # $ % & / ( ) = ? ¡ ’ ¿ \ ¨ * [] {} ` , ; : < >)  SOLO SE PERMITEN LETRAS MAYÚSCULAS Y/O MINÚSCULAS, NÚMEROS Y GUIONES BAJOS') </script>")
                    todo_bien = 0
                    Exit Function
                Else
                    Dim formatos As String() = New String() {"jpg", "jpeg", "tiff", "png", "gif", "pdf"}
                    If Array.IndexOf(formatos, ext) < 0 Then
                        Response.Write("<script type='text/javascript'> alert('Formato de imagen inválido. Solo puede agregar imagenes con terminaciones JPG, JPEG, TIFF, PNG, GIF, PDF') </script>")
                        todo_bien = 0
                        Exit Function
                    Else
                        ' Validación de tamaño (2 MB = 2,097,152 bytes)
                        Dim maxFileSize As Integer = 2 * 1024 * 1024 ' 2 MB en bytes
                        Dim fileSize As Long = fileObsolescencia.FileBytes.Length

                        If fileSize > maxFileSize Then
                            Response.Write("<script type='text/javascript'> alert('El archivo excede el tamaño permitido de 2 MB. Tamaño actual: ' + Math.round(" & (fileSize / (1024 * 1024)).ToString() & " * 100) / 100 + ' MB') </script>")
                            todo_bien = 0
                            Exit Function
                        Else
                            Try
                                ' 1. Obtener datos del archivo
                                Dim archivoObsolescencia As String = Path.GetFileName(fileObsolescencia.FileName)

                                Dim ruta As String = "~/Cotizaciones/" + lblUbicacionUsuario.Text + "/" + lblYear.Text + "/" + ddlDependencia.SelectedItem.Text + "/" + auxFolio.Text
                                Dim rutaCarpeta As String = Server.MapPath(ruta)

                                If Not Directory.Exists(rutaCarpeta) Then
                                    Directory.CreateDirectory(rutaCarpeta)
                                End If

                                Dim rutaArchivoObsolescencia As String = Path.Combine(rutaCarpeta, archivoObsolescencia)

                                ' 2. Guardar archivos en las carpetas
                                fileObsolescencia.SaveAs(rutaArchivoObsolescencia)

                                auxArchivoObsolescencia.Text = ruta + "/" + archivoObsolescencia
                            Catch ex As Exception
                                Response.Write("<script type='text/javascript'> alert('Error al guardar el archivo: ' + '" & ex.Message & "') </script>")
                                todo_bien = 0
                                Exit Function
                            End Try
                        End If
                    End If
                End If
            Else
                auxArchivoObsolescencia.Text = "-"

            End If

            '---------------------------------------- File Cotizacion Base --------------------------------------------------
            If fileCotizacionBase.HasFile Then
                'Obtiene la extencion
                Dim ext As String = fileCotizacionBase.PostedFile.FileName
                ext = ext.Substring(ext.LastIndexOf(".") + 1).ToLower()
                'Obtiene el nombre del archivo
                Dim NFile As String = fileCotizacionBase.PostedFile.FileName
                NFile = NFile.Substring(NFile.LastIndexOf("\") + 1).ToLower()

                If IsValidFileName(LCase(NFile)) = False Then
                    Response.Write("<script type='text/javascript'> alert('El nombre del archivo NO ES VÁLIDO, comillas dobles, acentos ni caracteres especiales (| ° ¬ !  # $ % & / ( ) = ? ¡ ’ ¿ \ ¨ * [] {} ` , ; : < >)  SOLO SE PERMITEN LETRAS MAYÚSCULAS Y/O MINÚSCULAS, NÚMEROS Y GUIONES BAJOS') </script>")
                    todo_bien = 0
                    Exit Function
                Else
                    Dim formatos As String() = New String() {"jpg", "jpeg", "tiff", "png", "gif", "pdf"}
                    If Array.IndexOf(formatos, ext) < 0 Then
                        Response.Write("<script type='text/javascript'> alert('Formato de imagen inválido. Solo puede agregar imagenes con terminaciones JPG, JPEG, TIFF, PNG, GIF, PDF') </script>")
                        todo_bien = 0
                        Exit Function
                    Else
                        ' Validación de tamaño (2 MB = 2,097,152 bytes)
                        Dim maxFileSize As Integer = 2 * 1024 * 1024 ' 2 MB en bytes
                        Dim fileSize As Long = fileCotizacionBase.FileBytes.Length

                        If fileSize > maxFileSize Then
                            'Response.Write("<script type='text/javascript'> alert('El archivo excede el tamaño permitido de 2 MB. Tamaño actual: ' + Math.round(" & (fileSize / (1024 * 1024)).ToString() & " * 100) / 100 + ' MB') </script>")
                            'Response.Write("<script type='text/javascript'> alert('El archivo excede el tamaño permitido de 2 MB. Tamaño actual: ' + " & ((fileSize / (1024 * 1024)).ToString() * 100) / 100 & "  + ' MB' ) </script>")

                            Dim tamanoEnMB As String = (Math.Round(fileSize / (1024 * 1024), 2)).ToString("0.00")
                            Response.Write("<script type='text/javascript'> alert('El archivo excede el tamaño permitido de 2 MB. Tamaño actual: " & tamanoEnMB & " MB'); </script>")

                            todo_bien = 0
                            Exit Function
                        Else
                            Try
                                ' 1. Obtener datos del archivo
                                Dim archivoCotizacionBase As String = Path.GetFileName(fileCotizacionBase.FileName)

                                Dim ruta As String = "~/Cotizaciones/" + lblUbicacionUsuario.Text + "/" + lblYear.Text + "/" + ddlDependencia.SelectedItem.Text + "/" + auxFolio.Text
                                Dim rutaCarpeta As String = Server.MapPath(ruta)

                                If Not Directory.Exists(rutaCarpeta) Then
                                    Directory.CreateDirectory(rutaCarpeta)
                                End If

                                Dim rutaArchivoCotizacionBase As String = Path.Combine(rutaCarpeta, archivoCotizacionBase)

                                ' 2. Guardar archivos en las carpetas
                                fileCotizacionBase.SaveAs(rutaArchivoCotizacionBase)

                                auxArchivoCotizacionBase.Text = ruta + "/" + archivoCotizacionBase

                            Catch ex As Exception
                                Response.Write("<script type='text/javascript'> alert('Error al guardar el archivo: ' + '" & ex.Message & "') </script>")
                                todo_bien = 0
                                Exit Function
                            End Try
                        End If
                    End If
                End If
            Else
                Response.Write("<script type='text/javascript'> alert('Error, favor de ingresar la cotización base.') </script>")
                todo_bien = 0
                lblArchivoCotizacionBase.Focus()
                Exit Function
            End If

            '---------------------------------------- File Planteamiento --------------------------------------------------
            If filePlantea.HasFile Then
                'Obtiene la extencion
                Dim ext As String = filePlantea.PostedFile.FileName
                ext = ext.Substring(ext.LastIndexOf(".") + 1).ToLower()
                'Obtiene el nombre del archivo
                Dim NFile As String = filePlantea.PostedFile.FileName
                NFile = NFile.Substring(NFile.LastIndexOf("\") + 1).ToLower()

                If IsValidFileName(LCase(NFile)) = False Then
                    Response.Write("<script type='text/javascript'> alert('El nombre del archivo NO ES VÁLIDO, comillas dobles, acentos ni caracteres especiales (| ° ¬ !  # $ % & / ( ) = ? ¡ ’ ¿ \ ¨ * [] {} ` , ; : < >)  SOLO SE PERMITEN LETRAS MAYÚSCULAS Y/O MINÚSCULAS, NÚMEROS Y GUIONES BAJOS') </script>")
                    todo_bien = 0
                    Exit Function
                Else
                    Dim formatos As String() = New String() {"jpg", "jpeg", "tiff", "png", "gif", "pdf"}
                    If Array.IndexOf(formatos, ext) < 0 Then
                        Response.Write("<script type='text/javascript'> alert('Formato de imagen inválido. Solo puede agregar imagenes con terminaciones JPG, JPEG, TIFF, PNG, GIF, PDF') </script>")
                        todo_bien = 0
                        Exit Function
                    Else
                        ' Validación de tamaño (2 MB = 2,097,152 bytes)
                        Dim maxFileSize As Integer = 2 * 1024 * 1024 ' 2 MB en bytes
                        Dim fileSize As Long = filePlantea.FileBytes.Length

                        If fileSize > maxFileSize Then
                            'Response.Write("<script type='text/javascript'> alert('El archivo excede el tamaño permitido de 2 MB. Tamaño actual: ' + Math.round(" & (fileSize / (1024 * 1024)).ToString() & " * 100) / 100 + ' MB') </script>")
                            Dim tamanoEnMB As String = (Math.Round(fileSize / (1024 * 1024), 2)).ToString("0.00")
                            Response.Write("<script type='text/javascript'> alert('El archivo excede el tamaño permitido de 2 MB. Tamaño actual: " & tamanoEnMB & " MB'); </script>")
                            todo_bien = 0
                            Exit Function
                        Else
                            Try
                                ' 1. Obtener datos del archivo
                                Dim archivoPlantea As String = Path.GetFileName(filePlantea.FileName)

                                Dim ruta As String = "~/Cotizaciones/" + lblUbicacionUsuario.Text + "/" + lblYear.Text + "/" + ddlDependencia.SelectedItem.Text + "/" + auxFolio.Text
                                Dim rutaCarpeta As String = Server.MapPath(ruta)

                                If Not Directory.Exists(rutaCarpeta) Then
                                    Directory.CreateDirectory(rutaCarpeta)
                                End If

                                Dim rutaArchivoPlantea As String = Path.Combine(rutaCarpeta, archivoPlantea)

                                ' 2. Guardar archivos en las carpetas
                                filePlantea.SaveAs(rutaArchivoPlantea)

                                auxArchivoPlantea.Text = ruta + "/" + archivoPlantea

                            Catch ex As Exception
                                Response.Write("<script type='text/javascript'> alert('Error al guardar el archivo: ' + '" & ex.Message & "') </script>")
                                todo_bien = 0
                                Exit Function
                            End Try
                        End If
                    End If
                End If
            Else
                auxArchivoPlantea.Text = "-"
            End If

            '------------------------------------------- File Justificacion ------------------------------------------------------------
            If fileJustifica.HasFile Then
                'Obtiene la extencion
                Dim ext As String = fileJustifica.PostedFile.FileName
                ext = ext.Substring(ext.LastIndexOf(".") + 1).ToLower()
                'Obtiene el nombre del archivo
                Dim NFile As String = fileJustifica.PostedFile.FileName
                NFile = NFile.Substring(NFile.LastIndexOf("\") + 1).ToLower()

                If IsValidFileName(LCase(NFile)) = False Then
                    Response.Write("<script type='text/javascript'> alert('El nombre del archivo NO ES VÁLIDO, comillas dobles, acentos ni caracteres especiales (| ° ¬ !  # $ % & / ( ) = ? ¡ ’ ¿ \ ¨ * [] {} ` , ; : < >)  SOLO SE PERMITEN LETRAS MAYÚSCULAS Y/O MINÚSCULAS, NÚMEROS Y GUIONES BAJOS') </script>")
                    todo_bien = 0
                    Exit Function
                Else
                    Dim formatos As String() = New String() {"jpg", "jpeg", "tiff", "png", "gif", "pdf"}
                    If Array.IndexOf(formatos, ext) < 0 Then
                        Response.Write("<script type='text/javascript'> alert('Formato de imagen inválido. Solo puede agregar imagenes con terminaciones JPG, JPEG, TIFF, PNG, GIF, PDF') </script>")
                        todo_bien = 0
                        Exit Function
                    Else
                        ' Validación de tamaño (2 MB = 2,097,152 bytes)
                        Dim maxFileSize As Integer = 2 * 1024 * 1024 ' 2 MB en bytes
                        Dim fileSize As Long = fileJustifica.FileBytes.Length

                        If fileSize > maxFileSize Then
                            'Response.Write("<script type='text/javascript'> alert('El archivo excede el tamaño permitido de 2 MB. Tamaño actual: ' + Math.round(" & (fileSize / (1024 * 1024)).ToString() & " * 100) / 100 + ' MB') </script>")
                            Dim tamanoEnMB As String = (Math.Round(fileSize / (1024 * 1024), 2)).ToString("0.00")
                            Response.Write("<script type='text/javascript'> alert('El archivo excede el tamaño permitido de 2 MB. Tamaño actual: " & tamanoEnMB & " MB'); </script>")
                            todo_bien = 0
                            Exit Function
                        Else
                            Try
                                ' 1. Obtener datos del archivo
                                Dim archivoJustifica As String = Path.GetFileName(fileJustifica.FileName)

                                Dim ruta As String = "~/Cotizaciones/" + lblUbicacionUsuario.Text + "/" + lblYear.Text + "/" + ddlDependencia.SelectedItem.Text + "/" + auxFolio.Text
                                Dim rutaCarpeta As String = Server.MapPath(ruta)

                                If Not Directory.Exists(rutaCarpeta) Then
                                    Directory.CreateDirectory(rutaCarpeta)
                                End If

                                Dim rutaArchivoJustifica As String = Path.Combine(rutaCarpeta, archivoJustifica)

                                ' 2. Guardar archivos en las carpetas
                                fileJustifica.SaveAs(rutaArchivoJustifica)

                                auxArchivoJustifica.Text = ruta + "/" + archivoJustifica

                            Catch ex As Exception
                                Response.Write("<script type='text/javascript'> alert('Error al guardar el archivo: ' + '" & ex.Message & "') </script>")
                                todo_bien = 0
                                Exit Function
                            End Try
                        End If
                    End If
                End If
            Else
                auxArchivoJustifica.Text = "-"

            End If

            '------------------------------------------- File Aspectos ------------------------------------------------------------

            If fileAspectos.HasFile Then
                'Obtiene la extencion
                Dim ext As String = fileAspectos.PostedFile.FileName
                ext = ext.Substring(ext.LastIndexOf(".") + 1).ToLower()
                'Obtiene el nombre del archivo
                Dim NFile As String = fileAspectos.PostedFile.FileName
                NFile = NFile.Substring(NFile.LastIndexOf("\") + 1).ToLower()

                If IsValidFileName(LCase(NFile)) = False Then
                    Response.Write("<script type='text/javascript'> alert('El nombre del archivo NO ES VÁLIDO, comillas dobles, acentos ni caracteres especiales (| ° ¬ !  # $ % & / ( ) = ? ¡ ’ ¿ \ ¨ * [] {} ` , ; : < >)  SOLO SE PERMITEN LETRAS MAYÚSCULAS Y/O MINÚSCULAS, NÚMEROS Y GUIONES BAJOS') </script>")
                    todo_bien = 0
                    Exit Function
                Else
                    Dim formatos As String() = New String() {"jpg", "jpeg", "tiff", "png", "gif", "pdf"}
                    If Array.IndexOf(formatos, ext) < 0 Then
                        Response.Write("<script type='text/javascript'> alert('Formato de imagen inválido. Solo puede agregar imagenes con terminaciones JPG, JPEG, TIFF, PNG, GIF, PDF') </script>")
                        todo_bien = 0
                        Exit Function
                    Else
                        ' Validación de tamaño (2 MB = 2,097,152 bytes)
                        Dim maxFileSize As Integer = 2 * 1024 * 1024 ' 2 MB en bytes
                        Dim fileSize As Long = fileAspectos.FileBytes.Length

                        If fileSize > maxFileSize Then
                            'Response.Write("<script type='text/javascript'> alert('El archivo excede el tamaño permitido de 2 MB. Tamaño actual: ' + Math.round(" & (fileSize / (1024 * 1024)).ToString() & " * 100) / 100 + ' MB') </script>")
                            Dim tamanoEnMB As String = (Math.Round(fileSize / (1024 * 1024), 2)).ToString("0.00")
                            Response.Write("<script type='text/javascript'> alert('El archivo excede el tamaño permitido de 2 MB. Tamaño actual: " & tamanoEnMB & " MB'); </script>")
                            todo_bien = 0
                            Exit Function
                        Else
                            Try
                                ' 1. Obtener datos del archivo
                                Dim archivoAspectos As String = Path.GetFileName(fileAspectos.FileName)

                                Dim ruta As String = "~/Cotizaciones/" + lblUbicacionUsuario.Text + "/" + lblYear.Text + "/" + ddlDependencia.SelectedItem.Text + "/" + auxFolio.Text
                                Dim rutaCarpeta As String = Server.MapPath(ruta)

                                If Not Directory.Exists(rutaCarpeta) Then
                                    Directory.CreateDirectory(rutaCarpeta)
                                End If

                                Dim rutaArchivoAspectos As String = Path.Combine(rutaCarpeta, archivoAspectos)

                                ' 2. Guardar archivos en las carpetas
                                fileAspectos.SaveAs(rutaArchivoAspectos)

                                auxArchivoAspectos.Text = ruta + "/" + archivoAspectos

                            Catch ex As Exception
                                Response.Write("<script type='text/javascript'> alert('Error al guardar el archivo: ' + '" & ex.Message & "') </script>")
                                todo_bien = 0
                                Exit Function
                            End Try
                        End If
                    End If
                End If
            Else
                auxArchivoAspectos.Text = "-"

            End If

            '------------------------------------------- File Equipos ------------------------------------------------------------

            If fileEquipos.HasFile Then
                'Obtiene la extencion
                Dim ext As String = fileEquipos.PostedFile.FileName
                ext = ext.Substring(ext.LastIndexOf(".") + 1).ToLower()
                'Obtiene el nombre del archivo
                Dim NFile As String = fileEquipos.PostedFile.FileName
                NFile = NFile.Substring(NFile.LastIndexOf("\") + 1).ToLower()
                If IsValidFileName(LCase(NFile)) = False Then
                    Response.Write("<script type='text/javascript'> alert('El nombre del archivo NO ES VÁLIDO, comillas dobles, acentos ni caracteres especiales (| ° ¬ !  # $ % & / ( ) = ? ¡ ’ ¿ \ ¨ * [] {} ` , ; : < >)  SOLO SE PERMITEN LETRAS MAYÚSCULAS Y/O MINÚSCULAS, NÚMEROS Y GUIONES BAJOS') </script>")
                    todo_bien = 0
                    Exit Function
                Else
                    Dim formatos As String() = New String() {"jpg", "jpeg", "tiff", "png", "gif", "pdf"}
                    If Array.IndexOf(formatos, ext) < 0 Then
                        Response.Write("<script type='text/javascript'> alert('Formato de imagen inválido. Solo puede agregar imágenes con terminaciones JPG, JPEG, TIFF, PNG, GIF, PDF') </script>")
                        todo_bien = 0
                        Exit Function
                    Else
                        ' Validación de tamaño (2 MB = 2,097,152 bytes)
                        Dim maxFileSize As Integer = 2 * 1024 * 1024 ' 2 MB en bytes
                        Dim fileSize As Long = fileEquipos.FileBytes.Length

                        If fileSize > maxFileSize Then
                            'Response.Write("<script type='text/javascript'> alert('El archivo excede el tamaño permitido de 2 MB. Tamaño actual: ' + Math.round(" & (fileSize / (1024 * 1024)).ToString() & " * 100) / 100 + ' MB') </script>")
                            Dim tamanoEnMB As String = (Math.Round(fileSize / (1024 * 1024), 2)).ToString("0.00")
                            Response.Write("<script type='text/javascript'> alert('El archivo excede el tamaño permitido de 2 MB. Tamaño actual: " & tamanoEnMB & " MB'); </script>")
                            todo_bien = 0
                            Exit Function
                        Else
                            Try
                                ' 1. Obtener datos del archivo
                                Dim archivoEquipos As String = Path.GetFileName(fileEquipos.FileName)

                                Dim ruta As String = "~/Cotizaciones/" + lblUbicacionUsuario.Text + "/" + lblYear.Text + "/" + ddlDependencia.SelectedItem.Text + "/" + auxFolio.Text
                                Dim rutaCarpeta As String = Server.MapPath(ruta)

                                If Not Directory.Exists(rutaCarpeta) Then
                                    Directory.CreateDirectory(rutaCarpeta)
                                End If

                                Dim rutaArchivoEquipos As String = Path.Combine(rutaCarpeta, archivoEquipos)

                                ' 2. Guardar archivos en las carpetas
                                fileEquipos.SaveAs(rutaArchivoEquipos)

                                auxArchivoEquipos.Text = ruta + "/" + archivoEquipos

                            Catch ex As Exception
                                Response.Write("<script type='text/javascript'> alert('Error al guardar el archivo: ' + '" & ex.Message & "') </script>")
                                todo_bien = 0
                                Exit Function
                            End Try
                        End If
                    End If
                End If

            Else

                auxArchivoEquipos.Text = "-"

            End If

        Catch ex As Exception
            Response.Write("<script type='text/javascript'> alert(ex.Message) </script>")
            todo_bien = 0
            Exit Function

        End Try

        Return todo_bien

    End Function

    Protected Sub btnAgregarSolicitud_Click(sender As Object, e As EventArgs) Handles btnAgregarSolicitud.Click

        'lblUbicacionUsuario.Text = "Campus 2"
        lblYear.Text = "2025-1"
        'lblDependencia.Text = "Enfermeria"

        If Valida_Documentos() = 1 Then

            If txtDescripcion.Text = "" Then
                Response.Write("<script type='text/javascript'> alert('Por favor, ingrese una descripción completa del proyecto') </script>")
                'Response.Write("Por favor, ingrese una descripción completa del proyecto")
                txtDescripcion.Focus()

            ElseIf txtProveedor.Text = "" Then
                Response.Write("<script type='text/javascript'> alert('El campo Proveedor es obligatorio. Indique el nombre del proveedor o la empresa que suministrará los bienes/servicios') </script>")
                'Response.Write("El campo Proveedor es obligatorio. Indique el nombre del proveedor o la empresa que suministrará los bienes/servicios")
                txtProveedor.Focus()

            ElseIf txtCosto.Text = "" Then
                Response.Write("<script type='text/javascript'> alert('Error. Debe especificar el costo estimado del proyecto.') </script>")
                'Response.Write("Error. Debe especificar el costo estimado del proyecto.")
                txtCosto.Focus()

            ElseIf txtPlanteamiento.Text = "" And chkPlanteamiento.Checked = True Then
                Response.Write("<script type='text/javascript'> alert('Error, escriba el planteamiento del proyecto ó deseleccione la casilla') </script>")
                'Response.Write("Error, describa el planteamiento del proyecto")
                txtPlanteamiento.Focus()

            ElseIf txtJustifica.Text = "" And chkJustifica.Checked = True Then
                Response.Write("<script type='text/javascript'> alert('Error, justificación requerida ó deseleccione la casilla') </script>")
                'Response.Write("Error, Justificación requerida.Explique por qué es necesario este proyecto y cómo beneficiará a su dependencia")
                txtJustifica.Focus()

            ElseIf txtAspectos.Text = "" And chkAspectos.Checked = True Then
                    Response.Write("<script type='text/javascript'> alert('Error, detalle los aspectos técnicos del proyecto ó deseleccione la casilla.') </script>")
                'Response.Write("Error, detalle los aspectos técnicos del proyecto. Incluya especificaciones técnicas, requerimientos especiales o consideraciones importantes.")
                txtAspectos.Focus()

            ElseIf txtEquipos.Text = "" And chkEquipos.Checked = True Then
                    Response.Write("<script type='text/javascript'> alert('Error, Listado de equipos/servicios requerido ó deseleccione la casilla') </script>")
                'Response.Write("Error, Listado de equipos/servicios requerido. Enumere los principales equipos, software o servicios contemplados en el proyecto con sus cantidades")
                txtEquipos.Focus()
            Else

                If txtPlanteamiento.Text = "" And chkPlanteamiento.Checked = False Then
                    txtPlanteamiento.Text = "N/A"
                End If
                If txtJustifica.Text = "" And chkJustifica.Checked = False Then
                    txtJustifica.Text = "N/A"
                End If
                If txtAspectos.Text = "" And chkAspectos.Checked = False Then
                    txtAspectos.Text = "N/A"
                End If
                If txtEquipos.Text = "" And chkEquipos.Checked = False Then
                    txtEquipos.Text = "N/A"
                End If

                'Valida_Documentos()
                dataSolicitud.Insert()
                dataMovimientosSolicitud.Insert()
                enviarCorreo()
                lblMensaje.Text = "Archivos subidos y solicitud enviada correctamente"
                pnlModal.Visible = True
                limpiarPantalla()
            End If

        Else

            'Response.Write("Verifique los documentos que subió")

        End If

        'If fileObsolescencia.HasFile And fileCotizacionBase.HasFiles And filePlantea.HasFiles And fileJustifica.HasFiles And fileAspectos.HasFile And fileEquipos.HasFiles Then
        '    Try
        '        ' 1. Obtener datos del archivo
        '        Dim archivoObsolescencia As String = Path.GetFileName(fileObsolescencia.FileName)
        '        'MsgBox(archivoObsolescencia)
        '        Dim archivoCotizacionBase As String = Path.GetFileName(fileCotizacionBase.FileName)
        '        Dim archivoPlantea As String = Path.GetFileName(filePlantea.FileName)
        '        Dim archivoJustifica As String = Path.GetFileName(fileJustifica.FileName)
        '        Dim archivoAspectos As String = Path.GetFileName(fileAspectos.FileName)
        '        Dim archivoEquipos As String = Path.GetFileName(fileEquipos.FileName)


        '        Dim ruta As String = "~/Cotizaciones/" + lblUbicacionUsuario.Text + "/" + lblYear.Text + "/" + ddlDependencia.SelectedItem.Text + "/" + auxFolio.Text
        '        Dim rutaCarpeta As String = Server.MapPath(ruta)
        '        'MsgBox(rutaCarpeta)
        '        'Dim rutaCarpeta As String = Server.MapPath("~/Cotizaciones/Campus 2/2025-1/FACULTAD DE INGENIERIA/" + auxFolio.Text)

        '        If Not Directory.Exists(rutaCarpeta) Then
        '            Directory.CreateDirectory(rutaCarpeta)
        '        End If

        '        Dim rutaArchivoObsolescencia As String = Path.Combine(rutaCarpeta, archivoObsolescencia)
        '        Dim rutaArchivoCotizacionBase As String = Path.Combine(rutaCarpeta, archivoCotizacionBase)
        '        Dim rutaArchivoPlantea As String = Path.Combine(rutaCarpeta, archivoPlantea)
        '        Dim rutaArchivoJustifica As String = Path.Combine(rutaCarpeta, archivoJustifica)
        '        Dim rutaArchivoAspectos As String = Path.Combine(rutaCarpeta, archivoAspectos)
        '        Dim rutaArchivoEquipos As String = Path.Combine(rutaCarpeta, archivoEquipos)

        '        ' 2. Guardar archivos en las carpetas
        '        fileObsolescencia.SaveAs(rutaArchivoObsolescencia)
        '        fileCotizacionBase.SaveAs(rutaArchivoCotizacionBase)
        '        filePlantea.SaveAs(rutaArchivoPlantea)
        '        fileJustifica.SaveAs(rutaArchivoJustifica)
        '        fileAspectos.SaveAs(rutaArchivoAspectos)
        '        fileEquipos.SaveAs(rutaArchivoEquipos)

        '        'auxArchivoObsolescencia.Text = archivoObsolescencia
        '        'auxArchivoCotizacionBase.Text = archivoCotizacionBase
        '        'auxArchivoPlantea.Text = archivoPlantea
        '        'auxArchivoJustifica.Text = archivoJustifica
        '        'auxArchivoAspectos.Text = archivoAspectos
        '        'auxArchivoEquipos.Text = archivoEquipos

        '        auxArchivoObsolescencia.Text = ruta + "/" + archivoObsolescencia
        '        auxArchivoCotizacionBase.Text = ruta + "/" + archivoCotizacionBase
        '        auxArchivoPlantea.Text = ruta + "/" + archivoPlantea
        '        auxArchivoJustifica.Text = ruta + "/" + archivoJustifica
        '        auxArchivoAspectos.Text = ruta + "/" + archivoAspectos
        '        auxArchivoEquipos.Text = ruta + "/" + archivoEquipos

        '        'auxArchivoObsolescencia.Text = rutaArchivoObsolescencia
        '        'auxArchivoPlantea.Text = rutaArchivoPlantea
        '        'auxArchivoJustifica.Text = rutaArchivoJustifica
        '        'auxArchivoAspectos.Text = rutaArchivoAspectos
        '        'auxArchivoEquipos.Text = rutaArchivoEquipos


        '        ' 3. Guardar ruta en la base de datos
        '        dataSolicitud.Insert()
        '        dataMovimientosSolicitud.Insert()
        '        lblMensaje.Text = "Archivos subidos y solicitud enviada correctamente"
        '        pnlModal.Visible = True
        '        limpiarPantalla()


        '    Catch ex As Exception
        '        lblMensaje.Text = "Error: " & ex.Message
        '    End Try
        'Else
        '    lblMensaje.Text = "Por favor, selecciona un archivo."
        'End If

    End Sub

    Protected Sub btn_regresar_Click(sender As Object, e As EventArgs) Handles btn_regresar.Click
        Response.Redirect("PanelControl.aspx")
    End Sub

    Protected Sub btnAceptarModal_Click(sender As Object, e As EventArgs) Handles btnAceptarModal.Click
        pnlModal.Visible = False
    End Sub

    Function limpiarPantalla()

        'lblUsuarioSolicitud.Text = ""
        txtDescripcion.Text = ""
        txtProveedor.Text = ""
        txtCosto.Text = ""

        auxArchivoObsolescencia.Text = ""
        auxArchivoCotizacionBase.Text = ""

        txtPlanteamiento.Text = ""
        txtJustifica.Text = ""
        txtAspectos.Text = ""
        txtEquipos.Text = ""

        auxArchivoPlantea.Text = ""
        auxArchivoJustifica.Text = ""
        auxArchivoAspectos.Text = ""
        auxArchivoEquipos.Text = ""

    End Function

    Function enviarCorreo()

        Try
            Using sw2 As New StringWriter()
                Using hw2 As New HtmlTextWriter(sw2)
                    Dim sr2 As New StringReader(sw2.ToString())
                    Dim mm As New MailMessage()
                    'el correo que va enviar el reporte
                    mm.From = New MailAddress("dib.salas.mxl@uabc.edu.mx", "Solicitud de Compra (Sistema de Revisión de Proyectos) (Depto. Informática y Bibliotecas Mexicali) - " + Date.Today + "", Encoding.UTF8)
                    mm.To.Add(lblCorreoUsuario.Text) 'AQUI SE AGREGA EL CORREO AL QUE SE VA A ENVIAR
                    mm.CC.Add(lblCorreoJefeDIB.Text)
                    'mm.To.Add(lblCorreoJefeTel.Text)
                    'mm.CC.Add("pollete.cadenas.gonzalez@uabc.edu.mx")
                    mm.SubjectEncoding = Encoding.UTF8
                    mm.Subject = "Solicitud de Compra (Sistema de Revisión de Proyectos) Folio - " + auxFolio.Text + " (" + Date.Today + ")"
                    mm.Body = "<h2>Estimado(a) usuario:</h2>

<p>
    Le informamos que se ha generado exitosamente su solicitud de compra con Folio: <strong>" + auxFolio.Text + "</strong>, con fecha <strong>" + DateAndTime.Today.ToString("dd/MM/yyyy") + "</strong>.
</p>

<h3>Proceso de seguimiento:</h3>
<ul>
    <li>Su solicitud ha sido registrada en nuestro sistema y está en proceso de revisión</li>
    <li>Recibirá actualizaciones por este mismo medio conforme avance el proceso</li>
    <li>Puede consultar el estado de su solicitud ingresando al sistema en cualquier momento</li>
</ul>

<p>
    <strong>Importante:</strong> Este correo es una notificación automática, favor de no responder.<br>
    Para cualquier aclaración, por favor contacte al departamento correspondiente.
</p>

<p style=""text-align: center; margin: 10px 0;"" >Atentamente,<br>
Departamento de Informática y Bibliotecas<br>
Universidad Autónoma de Baja California</p>"
                    mm.IsBodyHtml = True
                    mm.Priority = MailPriority.High
                    mm.Attachments.Add(New Attachment(Server.MapPath(auxArchivoCotizacionBase.Text))) 'AQUI SE AGREGA UN ADJUNTO AL CORREO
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

    Protected Sub chkPlanteamiento_CheckedChanged(sender As Object, e As EventArgs) Handles chkPlanteamiento.CheckedChanged

        If chkPlanteamiento.Checked = True Then
            txtPlanteamiento.Enabled = True
            txtPlanteamiento.Focus()
        Else
            txtPlanteamiento.Enabled = False
            txtPlanteamiento.Text = ""
        End If

    End Sub

    Protected Sub chkJustifica_CheckedChanged(sender As Object, e As EventArgs) Handles chkJustifica.CheckedChanged
        If chkJustifica.Checked = True Then
            txtJustifica.Enabled = True
            txtJustifica.Focus()
        Else
            txtJustifica.Enabled = False
            txtJustifica.Text = ""
        End If
    End Sub

    Protected Sub chkAspectos_CheckedChanged(sender As Object, e As EventArgs) Handles chkAspectos.CheckedChanged
        If chkAspectos.Checked = True Then
            txtAspectos.Enabled = True
            txtAspectos.Focus()
        Else
            txtAspectos.Enabled = False
            txtAspectos.Text = ""
        End If
    End Sub

    Protected Sub chkEquipos_CheckedChanged(sender As Object, e As EventArgs) Handles chkEquipos.CheckedChanged
        If chkEquipos.Checked = True Then
            txtEquipos.Enabled = True
            txtEquipos.Focus()
        Else
            txtEquipos.Enabled = False
            txtEquipos.Text = ""
        End If
    End Sub


    'Private Sub SaveUploadedFiles()
    '    ' Para cada FileUpload, verificar si tiene archivo y guardarlo

    '    ' Archivo de Planteamiento
    '    If filePlantea.HasFile Then
    '        Dim tempPath As String = Server.MapPath("~/TempUploads/")
    '        If Not Directory.Exists(tempPath) Then
    '            Directory.CreateDirectory(tempPath)
    '        End If
    '        Dim fileName As String = Path.GetFileName(filePlantea.FileName)
    '        Dim filePath As String = Path.Combine(tempPath, fileName)
    '        filePlantea.SaveAs(filePath)
    '        ViewState("PlanteaFile") = filePath
    '    End If

    '    ' Archivo de Justificación
    '    If fileJustifica.HasFile Then
    '        Dim tempPath As String = Server.MapPath("~/TempUploads/")
    '        Dim fileName As String = Path.GetFileName(fileJustifica.FileName)
    '        Dim filePath As String = Path.Combine(tempPath, fileName)
    '        fileJustifica.SaveAs(filePath)
    '        ViewState("JustificaFile") = filePath
    '    End If

    '    ' Archivo de Aspectos Técnicos
    '    If fileAspectos.HasFile Then
    '        Dim tempPath As String = Server.MapPath("~/TempUploads/")
    '        Dim fileName As String = Path.GetFileName(fileAspectos.FileName)
    '        Dim filePath As String = Path.Combine(tempPath, fileName)
    '        fileAspectos.SaveAs(filePath)
    '        ViewState("AspectosFile") = filePath
    '    End If

    '    ' Archivo de Equipos/Servicios
    '    If fileEquipos.HasFile Then
    '        Dim tempPath As String = Server.MapPath("~/TempUploads/")
    '        Dim fileName As String = Path.GetFileName(fileEquipos.FileName)
    '        Dim filePath As String = Path.Combine(tempPath, fileName)
    '        fileEquipos.SaveAs(filePath)
    '        ViewState("EquiposFile") = filePath
    '    End If
    'End Sub

    'Protected Sub Page_Unload(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Unload
    '    ' Opcional: Limpiar archivos temporales al salir
    '    'CleanTempFiles()
    'End Sub

    '' Método opcional para limpiar archivos temporales
    'Private Sub CleanTempFiles()
    '    Try
    '        Dim tempPath As String = Server.MapPath("~/TempUploads/")
    '        If Directory.Exists(tempPath) Then
    '            For Each filePath As String In Directory.GetFiles(tempPath)
    '                File.Delete(filePath)
    '            Next
    '        End If
    '    Catch ex As Exception
    '        ' Manejar error de limpieza
    '    End Try
    'End Sub

    'Protected Sub Page_PreRender(ByVal sender As Object, ByVal e As EventArgs) Handles Me.PreRender
    '    ' Mostrar nombres de archivos después del PostBack
    '    If ViewState("PlanteaFile") IsNot Nothing Then
    '        fileNamePlantea.InnerText = Path.GetFileName(ViewState("PlanteaFile").ToString())
    '    End If
    '    If ViewState("JustificaFile") IsNot Nothing Then
    '        fileNameJustifica.InnerText = Path.GetFileName(ViewState("JustificaFile").ToString())
    '    End If
    '    If ViewState("AspectosFile") IsNot Nothing Then
    '        fileNameAspectos.InnerText = Path.GetFileName(ViewState("AspectosFile").ToString())
    '    End If
    '    If ViewState("EquiposFile") IsNot Nothing Then
    '        fileNameEquipos.InnerText = Path.GetFileName(ViewState("EquiposFile").ToString())
    '    End If
    'End Sub

End Class