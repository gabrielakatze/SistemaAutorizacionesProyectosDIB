Public Class Bitacora
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Session("Folio") = 1012

        If Not IsPostBack Then
            ' Cargar datos de prueba
            Dim dt As New DataTable()
            dt.Columns.Add("folio")
            dt.Columns.Add("titulo_proyecto")
            dt.Columns.Add("dependencia_solicitante")
            dt.Columns.Add("costo")
            dt.Columns.Add("estatus_solicitud")

            dt.Rows.Add("1001", "Pruebaaaaaaaaaaaaaaaaaasao", "FACULTAD DE INGENIERIA", "20,000", "EN REVISION POR JEFE DIB")
            dt.Rows.Add("1002", "Prueba", "FACULTAD DE CIENCIAS POLITICAS", "20,000", "EN REVISION POR JEFE DIB")
            dt.Rows.Add("1003", "Prueba", "FACULTAD DE CIENCIAS HUMANAS", "20,000", "RECHAZADA POR JEFE DIB")
            dt.Rows.Add("1004", "Prueba", "FACULTAD DE INGENIERIA", "20,000", "EN REVISION POR JEFE DIB")

            GridView1.DataSource = dt
            GridView1.DataBind()
        End If

    End Sub

    Protected Sub GridView1_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles GridView1.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            ' Por ejemplo: aplicar clase form-control a cada TextBox en las filas
            Dim txt As TextBox = CType(e.Row.FindControl("txtCosto"), TextBox)
            If txt IsNot Nothing Then
                txt.CssClass = "form-control"
            End If
        End If
    End Sub

    Protected Sub btn_regresar_Click(sender As Object, e As EventArgs) Handles btn_regresar.Click
        Response.Redirect("PanelControl.aspx")
    End Sub
End Class