Public Class SiteMaster
    Inherits MasterPage
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load

        If Session("Login") = 1 Then
            btn_cerrar_sesion.Visible = False
        End If

        If Session("Usuario") = Nothing Then
            btn_cerrar_sesion.Visible = False
        Else
            btn_cerrar_sesion.Visible = True
        End If

    End Sub

    Protected Sub btn_cerrar_sesion_Click(sender As Object, e As EventArgs) Handles btn_cerrar_sesion.Click

        Session("Login") = 1
        Session("Usuario") = Nothing
        btn_cerrar_sesion.Visible = False
        Response.Redirect("Default.aspx")

    End Sub
End Class