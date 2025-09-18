Imports System.Reflection

Public Class _Default
    Inherits Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Session("Login") = 1
        If Not Page.IsPostBack Then
            Session("Login") = 1
        End If

    End Sub

    Protected Sub btnAcceder_Click(sender As Object, e As EventArgs) Handles btnAcceder.Click

        Dim dvLogin As DataView = DirectCast(dataValidacion.Select(DataSourceSelectArguments.Empty), DataView)

        If dvLogin IsNot Nothing AndAlso dvLogin.Count <> 0 Then

            If String.Equals(txtUsuario.Text, dvLogin.Table.Rows(0)(1), StringComparison.OrdinalIgnoreCase) AndAlso String.Equals(txtContra.Text, dvLogin.Table.Rows(0)(2)) Then

                Session("Usuario") = txtUsuario.Text
                Session("TipoUsuario") = dvLogin.Table.Rows(0)(7)
                Session("NumRegistroUsuario") = dvLogin.Table.Rows(0)(0)
                Session("Dependencia") = dvLogin.Table.Rows(0)(3)
                Session("CorreoUsuario") = dvLogin.Table.Rows(0)(9)

                Response.Redirect("PanelControl.aspx")
            Else

                'No se pudo entrar

            End If
        Else

            'No se pudo entrar, verificar nuevamente

        End If



    End Sub
End Class