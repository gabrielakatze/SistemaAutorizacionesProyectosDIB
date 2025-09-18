<%@ Page Title="Panel Control" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="PanelControl.aspx.vb" Inherits="autorizacionesDib.PanelControl" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <asp:Panel ID="panelAuxiliares" runat="server" Visible="False">
    <asp:Label ID="lblUsuario" runat="server"></asp:Label>
    <asp:Label ID="lblTipoUsuario" runat="server"></asp:Label>
    <asp:Label ID="lblNumRegistroUsuario" runat="server"></asp:Label>
    <asp:Label ID="lblDependencia" runat="server"></asp:Label>
        <asp:Label ID="lblCorreoUsuario" runat="server"></asp:Label>
    </asp:Panel>

    <asp:Panel ID="panel_presupuestos" runat="server" CssClass="PanelAdministrador" Visible="True">
        <asp:Panel ID="card_crear_solicitud" runat="server" Visible="False">
            <div class="card card-custom" style="width: 180px">
                <div class="card-body centrar">
                    <h5 class="card-title">Crear Solicitud </h5>
                    <br />
                    <asp:ImageButton ID="btnCrearSolicitud" runat="server" ImageUrl="~/Imagenes/tratado.png" Width="150px" />
                </div>
            </div>
        </asp:Panel>
        <br />
        <asp:Panel ID="card_verificacion_solicitudes" runat="server" Visible="False">
            <div class="card card-custom" style="width: 180px">
                <div class="card-body centrar">
                    <h5 class="card-title">Verificación de Solicitudes</h5>
                    <br />
                    <asp:ImageButton ID="btnVerificacionSolicitudes" runat="server" ImageUrl="~/Imagenes/documentos.png" Width="150px" />
                </div>
            </div>
        </asp:Panel>
        <br />

        <asp:Panel ID="card_bitacora_solicitud_usuarios" runat="server" Visible="False">
            <div class="card card-custom" style="width: 180px">
                <div class="card-body centrar">
                    <h5 class="card-title">Bitacora de Solicitudes</h5>
                    <br />
                    <asp:ImageButton ID="btnBitacoraSolicitudes" runat="server" ImageUrl="~/Imagenes/lista-de-verificacion.png" Width="150px" />
                </div>
            </div>
        </asp:Panel>
        <br />

        <%--<asp:Panel ID="card_verificacion_solicitudes" runat="server">
            <div class="card card-custom" style="width: 180px">
                <div class="card-body centrar">
                    <h5 class="card-title">Verificación de Solicitudes</h5>
                    <br />
                    <asp:ImageButton ID="btnVerificacionSolicitudes" runat="server" ImageUrl="~/Imagenes/lista-de-verificacion.png" Width="150px" />
                </div>
            </div>
        </asp:Panel>--%>

    </asp:Panel>

</asp:Content>
