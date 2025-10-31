<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="TrackingMeasurementsApp.Register" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Register</title>
    
     <!-- Bootstrap -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>

    <link href="styles.css" rel="stylesheet" type="text/css" />
</head>
<body style="font-family: Arial, Helvetica, sans-serif; font-size: small">
    <form id="form1" runat="server">
        <div class="register-container">
            <div class="register-box">
                <h1 class="text-center mb-3">Register a new user</h1>
                <hr />

                <asp:PlaceHolder runat="server" ID="StatusMessagePlaceHolder">
                    <div class="alert alert-info">
                        <asp:Literal runat="server" ID="StatusMessage" />
                    </div>
                </asp:PlaceHolder>

                <!-- UserName field -->
                <div class="mb-3">
                    <asp:Label runat="server" AssociatedControlID="UserName" CssClass="form-label">User name</asp:Label>
                    <asp:TextBox runat="server" ID="UserName" CssClass="form-control" />
                </div>

                <!-- Email field -->
                <div class="mb-3">
                    <asp:Label runat="server" AssociatedControlID="Email" CssClass="form-label">Email</asp:Label>
                    <asp:TextBox runat="server" ID="Email" CssClass="form-control" />
                </div>

                <!-- Password field -->
                <div class="mb-3">
                    <asp:Label runat="server" AssociatedControlID="Password" CssClass="form-label">Password</asp:Label>
                    <asp:TextBox runat="server" ID="Password" TextMode="Password" CssClass="form-control" />
                </div>

                <!-- Confirm Password field -->
                <div class="mb-3">
                    <asp:Label runat="server" AssociatedControlID="ConfirmPassword" CssClass="form-label">Confirm password</asp:Label>
                    <asp:TextBox runat="server" ID="ConfirmPassword" TextMode="Password" CssClass="form-control" />
                </div>

                <!-- Register button -->
                <div class="d-grid">
                    <asp:Button runat="server" OnClick="CreateUser_Click" Text="Register" CssClass="btn btn-primary" />
                </div>

                <!-- Login link -->
                <a href="Login.aspx" class="login-link text-decoration-none">Already have an account? Log in</a>

            </div>
        </div>
    </form>
</body>
</html>
