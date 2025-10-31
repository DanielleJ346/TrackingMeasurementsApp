<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="TrackingMeasurementsApp.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
   <title>Login</title>
    <!-- Bootstrap -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet"/>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>

    <link href="styles.css" rel="stylesheet" type="text/css" />
</head>
<body style="font-family: Arial, Helvetica, sans-serif; font-size: small">
   <form id="form1" runat="server">
        <div class="login-container">
            <div class="login-box">
                <h1 class="text-center mb-3">Log In</h1>
                <hr />

                <asp:PlaceHolder runat="server" ID="LoginStatus" Visible="false">
                    <div class="alert alert-danger">
                        <asp:Literal runat="server" ID="StatusText" />
                    </div>
                </asp:PlaceHolder>

                <asp:PlaceHolder runat="server" ID="LoginForm" Visible="false">
                    <!-- UserName field -->
                    <div class="mb-3">
                        <asp:Label runat="server" AssociatedControlID="UserName" CssClass="form-label">User name</asp:Label>
                        <asp:TextBox runat="server" ID="UserName" CssClass="form-control" />
                    </div>

                    <!-- Password field -->
                    <div class="mb-3">
                        <asp:Label runat="server" AssociatedControlID="Password" CssClass="form-label">Password</asp:Label>
                        <asp:TextBox runat="server" ID="Password" TextMode="Password" CssClass="form-control" />
                    </div>

                    <!-- Login button -->
                    <div class="d-grid">
                        <asp:Button runat="server" OnClick="SignIn" Text="Log in" CssClass="btn btn-primary" />
                    </div>

                    <!-- Register link -->
                    <a href="Register.aspx" class="register-link text-decoration-none">Don't have an account? Create one</a>
                </asp:PlaceHolder>
            </div>
        </div>
    </form>
</body>
</html>
