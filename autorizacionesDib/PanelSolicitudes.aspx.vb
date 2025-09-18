Imports System.Reflection
Imports System.Web.UI.WebControls.Expressions

Public Class PanelSolicitudes
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Session("Login") = Nothing Then
            Response.Redirect("Default.aspx")
        End If

        lblUsuario.Text = Session("Usuario")
        lblNumRegistroUsuario.Text = Session("NumRegistroUsuario")
        lblTipoUsuario.Text = Session("TipoUsuario")

        If lblTipoUsuario.Text = 2 Or lblTipoUsuario.Text = 3 Then
            gvSolicitudes.Visible = False
            gvSolicitudesGeneral.Visible = True
        Else
            gvSolicitudes.Visible = True
            gvSolicitudesGeneral.Visible = False
        End If


    End Sub

    Protected Sub btn_regresar_Click(sender As Object, e As EventArgs) Handles btn_regresar.Click
        Response.Redirect("PanelControl.aspx")
    End Sub


    Protected Sub gridPrincipal_SelectedIndexChanged(sender As Object, e As EventArgs) Handles gvSolicitudes.SelectedIndexChanged

        'Dim selectedId As String = gvSolicitudes.SelectedValue.ToString()
        Dim selectedId As String = gvSolicitudes.SelectedRow.Cells(0).Text
        lblFolioSeleccionado.Text = gvSolicitudes.SelectedRow.Cells(0).Text

        ' Llena la segunda GridView con datos basados en el ID seleccionado
        CargarSegundaGridView(lblFolioSeleccionado.Text)

        ' Muestra el modal
        'pnlModal.Style("display") = "block"

    End Sub

    Protected Sub gvSolicitudesGeneral_SelectedIndexChanged(sender As Object, e As EventArgs) Handles gvSolicitudesGeneral.SelectedIndexChanged

        'Dim selectedId As String = gvSolicitudes.SelectedValue.ToString()
        Dim selectedId As String = gvSolicitudesGeneral.SelectedRow.Cells(0).Text
        lblFolioSeleccionado.Text = gvSolicitudesGeneral.SelectedRow.Cells(0).Text

        ' Llena la segunda GridView con datos basados en el ID seleccionado
        CargarSegundaGridView(lblFolioSeleccionado.Text)

    End Sub

    Private Sub CargarSegundaGridView(id As String)
        pnlModal.Visible = True
        gvSolicitudSeleccionada.Visible = True
        Dim infoSolicitud As DataView = DirectCast(dataInformacionSolicitud.Select(DataSourceSelectArguments.Empty), DataView)
        Dim vobo As String = infoSolicitud.Table.Rows(0)(24).ToString
        If vobo.ToString = "-" Then
            hlDocumento.Visible = False
        Else
            hlDocumento.NavigateUrl = ResolveUrl(infoSolicitud.Table.Rows(0)(24).ToString)
            hlDocumento.Visible = True
        End If
        gvSolicitudSeleccionada.DataBind()

    End Sub

    Protected Sub gvSolicitudes_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvSolicitudes.RowDataBound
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

    Protected Sub gvSolicitudesGeneral_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvSolicitudesGeneral.RowDataBound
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

    Protected Sub gvSolicitudSeleccionada_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvSolicitudSeleccionada.RowDataBound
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
End Class