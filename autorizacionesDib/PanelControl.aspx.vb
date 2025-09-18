Public Class PanelControl
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Session("Login") = Nothing Then
            Response.Redirect("Default.aspx")
        End If

        lblUsuario.Text = Session("Usuario")
        lblTipoUsuario.Text = Session("TipoUsuario")
        lblNumRegistroUsuario.Text = Session("NumRegistroUsuario")
        lblDependencia.Text = Session("Dependencia")
        lblCorreoUsuario.Text = Session("CorreoUsuario")

        If lblTipoUsuario.Text = 1 Then
            card_crear_solicitud.Visible = True
            card_bitacora_solicitud_usuarios.Visible = True
            card_verificacion_solicitudes.Visible = False

        ElseIf lblTipoUsuario.Text = 2 Then
            card_crear_solicitud.Visible = True
            card_bitacora_solicitud_usuarios.Visible = True
            card_verificacion_solicitudes.Visible = True

        ElseIf lblTipoUsuario.Text = 3 Then
            card_crear_solicitud.Visible = True
            card_bitacora_solicitud_usuarios.Visible = True
            card_verificacion_solicitudes.Visible = True
        End If


    End Sub

    Protected Sub btnCrearSolicitud_Click(sender As Object, e As ImageClickEventArgs) Handles btnCrearSolicitud.Click
        Response.Redirect("Solicitud.aspx")
    End Sub

    Protected Sub btnVerificacionSolicitudes_Click(sender As Object, e As ImageClickEventArgs) Handles btnVerificacionSolicitudes.Click
        'Response.Redirect("PanelSolicitudes.aspx")
        Response.Redirect("SolicitudesDependencias.aspx")
    End Sub

    Protected Sub btnBitacoraSolicitudes_Click(sender As Object, e As ImageClickEventArgs) Handles btnBitacoraSolicitudes.Click
        'Response.Redirect("Bitacora.aspx")
        Response.Redirect("PanelSolicitudes.aspx")
    End Sub
End Class