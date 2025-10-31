<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="TrackingMeasurementsApp.Index" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Welcome</title>
    <!-- Bootstrap -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>

    <link href="styles.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="welcome-container">
            <div class="welcome-box">
                <h1 class="mb-3">Welcome</h1>
                <asp:Button class="btn btn-primary" ID="loginBtn" runat="server" Text="Login" OnClick="loginBtn_Click" />

                <asp:Button class="btn btn-primary" ID="registerBtn" runat="server" Text="Register" OnClick="registerBtn_Click" />
            </div>
        </div>
    </form>
</body>
</html>
