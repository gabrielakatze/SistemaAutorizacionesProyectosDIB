Public Class SolicitudesDependencias
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Session("Login") = Nothing Then
            Response.Redirect("Default.aspx")
        End If

        lblUsuario.Text = Session("Usuario")
        lblTipoUsuario.Text = Session("TipoUsuario")
        lblNumRegistroUsuario.Text = Session("NumRegistroUsuario")

        If lblTipoUsuario.Text = 2 Then
            gvSolicitudesTelematica.Visible = True
            gvSolicitudesJefeDIB.Visible = False

        ElseIf lblTipoUsuario.Text = 3 Then
            gvSolicitudesTelematica.Visible = False
            gvSolicitudesJefeDIB.Visible = True

        End If

        'gvSolicitudesJefeDIB.Visible = True
        'gvSolicitudesTelematica.Visible = True

    End Sub

    Protected Sub btn_regresar_Click(sender As Object, e As EventArgs) Handles btn_regresar.Click
        Response.Redirect("PanelControl.aspx")
    End Sub

    Protected Sub gvSolicitudes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles gvSolicitudesTelematica.SelectedIndexChanged
        Session("Folio") = gvSolicitudesTelematica.SelectedRow.Cells(0).Text
        Response.Redirect("EditarSolicitud.aspx")
    End Sub

    Protected Sub gvSolicitudesJefeDIB_SelectedIndexChanged(sender As Object, e As EventArgs) Handles gvSolicitudesJefeDIB.SelectedIndexChanged
        Session("Folio") = gvSolicitudesJefeDIB.SelectedRow.Cells(0).Text
        Response.Redirect("EditarSolicitud.aspx")
    End Sub

    Protected Sub gvSolicitudesTelematica_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvSolicitudesTelematica.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim estatusValue As Object = DataBinder.Eval(e.Row.DataItem, "Estatus")
            Dim estatus As String = If(estatusValue IsNot Nothing, estatusValue.ToString().Trim(), String.Empty)

            ' Depuración - verifica en la ventana Output
            Debug.WriteLine($"Fila {e.Row.RowIndex} - Estatus: '{estatus}'")

            ' Asignar color según estatus (con estilos inline como respaldo)
            Select Case True
                Case estatus.StartsWith("E"), estatus.StartsWith("E")
                    e.Row.CssClass &= " table-warning"
                    e.Row.Style.Add("background-color", "#fff3cd") ' Amarillo claro

                Case estatus.StartsWith("A"), estatus.StartsWith("A")
                    e.Row.CssClass &= " table-success"
                    e.Row.Style.Add("background-color", "#d4edda") ' Verde claro

                Case estatus.StartsWith("O"), estatus.StartsWith("O")
                    e.Row.CssClass &= " table-info"
                    e.Row.Style.Add("background-color", "#d1ecf1") ' Azul claro

                Case estatus.StartsWith("R")
                    e.Row.CssClass &= " table-danger"
                    e.Row.Style.Add("background-color", "#f8d7da") ' Rojo claro
            End Select

            ' Verificación adicional
            Debug.WriteLine($"Fila {e.Row.RowIndex} - Clase CSS aplicada: '{e.Row.CssClass}'")
        End If
    End Sub

    Protected Sub gvSolicitudesJefeDIB_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvSolicitudesJefeDIB.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim estatusValue As Object = DataBinder.Eval(e.Row.DataItem, "Estatus")
            Dim estatus As String = If(estatusValue IsNot Nothing, estatusValue.ToString().Trim(), String.Empty)

            ' Depuración - verifica en la ventana Output
            Debug.WriteLine($"Fila {e.Row.RowIndex} - Estatus: '{estatus}'")

            ' Asignar color según estatus (con estilos inline como respaldo)
            Select Case True
                Case estatus.StartsWith("E"), estatus.StartsWith("E")
                    e.Row.CssClass &= " table-warning"
                    e.Row.Style.Add("background-color", "#fff3cd") ' Amarillo claro

                Case estatus.StartsWith("A"), estatus.StartsWith("A")
                    e.Row.CssClass &= " table-success"
                    e.Row.Style.Add("background-color", "#d4edda") ' Verde claro

                Case estatus.StartsWith("O"), estatus.StartsWith("O")
                    e.Row.CssClass &= " table-info"
                    e.Row.Style.Add("background-color", "#d1ecf1") ' Azul claro

                Case estatus.StartsWith("R")
                    e.Row.CssClass &= " table-danger"
                    e.Row.Style.Add("background-color", "#f8d7da") ' Rojo claro
            End Select

            ' Verificación adicional
            Debug.WriteLine($"Fila {e.Row.RowIndex} - Clase CSS aplicada: '{e.Row.CssClass}'")
        End If
    End Sub

    'Protected Sub gvSolicitudes_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvSolicitudesTelematica.RowDataBound, gvSolicitudesJefeDIB.RowDataBound
    '    If e.Row.RowType = DataControlRowType.DataRow Then
    '        Dim gridView As GridView = CType(sender, GridView)
    '        Dim estatus As String = DataBinder.Eval(e.Row.DataItem, "Estatus").ToString()

    '        ' Opción 1: Si el campo Estatus contiene el texto completo
    '        Select Case estatus
    '            Case "1", "En revisión - Jefe Telemática"
    '                e.Row.CssClass &= " estatus-1"
    '            Case "2", "En revisión- Jefe DIB"
    '                e.Row.CssClass &= " estatus-2"
    '            Case "3", "Aprobado - Jefe Telemática"
    '                e.Row.CssClass &= " estatus-3"
    '            Case "4", "Aprobado - Jefe DIB"
    '                e.Row.CssClass &= " estatus-4"
    '            Case "5", "Observaciones - Jefe Telemática"
    '                e.Row.CssClass &= " estatus-5"
    '            Case "6", "Observaciones - Jefe DIB"
    '                e.Row.CssClass &= " estatus-6"
    '            Case "7", "Rechazada - Jefe DIB"
    '                e.Row.CssClass &= " estatus-7"
    '        End Select

    '        ' Opción 2: Si el campo Estatus contiene solo el número
    '        ' (necesitarías incluir el campo num_estatus en tu SELECT)
    '        ' Dim numEstatus As Integer = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "num_estatus"))
    '        ' e.Row.CssClass &= " estatus-" & numEstatus.ToString()
    '    End If
    'End Sub

End Class
