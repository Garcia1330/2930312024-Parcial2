<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="OrdersByMonth.aspx.cs" Inherits="_2930312024_Parcial2.OrdersByMonth" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Total de Órdenes por Mes y Año</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-9ndCyUaIbzAi2FUVXJi0CjmCapSmO7SnpJef0486qhLnuZ2cdeRhO02iuK6FUUVM" crossorigin="anonymous">
</head>
<body>
    <form id="form1" runat="server">
        <div class="container mt-5">
            <h1 class="mb-4">Total de Órdenes por Mes y Año</h1>

            <asp:GridView ID="gvOrders" runat="server" AutoGenerateColumns="true" CssClass="table table-striped table-bordered table-hover">
            </asp:GridView>

            <asp:Label ID="lblError" runat="server" ForeColor="Red" Visible="false" CssClass="alert alert-danger"></asp:Label>
        </div>
    </form>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js" integrity="sha384-geWF76RCwLtnZ8qwWowxYpGjFce9x2C/K5yC2i3p1l9jT7nK6U6wX8P8S0u8h" crossorigin="anonymous"></script>
</body>
</html>