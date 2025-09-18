<%@ Page Title="Login" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.vb" Inherits="autorizacionesDib._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <main>
        <div class="cajalogin">

            <div class="row mb-4" style="justify-content: center">
                <div class="col-md-12">
                    <h3>Bienvenido(a)</h3>
                </div>
            </div>

                <div class="row mb-3" style="justify-content:center">
                    <div class="col-md-12">
                        <asp:TextBox ID="txtUsuario" runat="server" placeholder="Usuario" CssClass="form-control"></asp:TextBox>
                    </div>
                </div>
                
                <div class="row mb-4" style="text-align:center">
                    <div class="col-md-12">
                        <asp:TextBox ID="txtContra" runat="server" placeholder="Contraseña" CssClass="form-control" TextMode="Password"></asp:TextBox>
                    </div>
                </div>
                <div class="row" style="text-align:center">
                    <div class="col-md-12">
                        <asp:Button ID="btnAcceder" runat="server" Text="Acceder" CssClass="btn btn-warning" />
                        <br />
                        <asp:SqlDataSource ID="dataValidacion" runat="server" ConnectionString="<%$ ConnectionStrings:cs_bd_sistema_voz_datos %>" SelectCommand="SELECT num_registro, usuario, contrasena, dependencia, ap_paterno, ap_materno, nombre, tipo_usuario, firma, correo FROM usuarios WHERE (usuario = @usuario) AND (contrasena = @contrasena)">
                            <SelectParameters>
                                <asp:ControlParameter ControlID="txtUsuario" Name="usuario" PropertyName="Text" />
                                <asp:ControlParameter ControlID="txtContra" Name="contrasena" PropertyName="Text" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                    </div>
                </div>
        
      </div>
    </main>

</asp:Content>
