<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ProductDetails.aspx.cs" Inherits="_2930312024_Parcial2.ProductDetails" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Detalles del Producto</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-9ndCyUaIbzAi2FUVXJi0CjmCapSmO7SnpJef0486qhLnuZ2cdeRhO02iuK6FUUVM" crossorigin="anonymous">
</head>
<body>
    <form id="form1" runat="server">
        <div class="container mt-5">
            <h1 class="mb-4">Detalles del Producto</h1>

            <asp:Label ID="lblProductName" runat="server" CssClass="h3 text-primary"></asp:Label>

            <div class="mt-4">
                <asp:Button ID="btnToggleView" runat="server" Text="Cambiar a Precios" OnClick="btnToggleView_Click" CssClass="btn btn-primary" />
            </div>

            <asp:MultiView ID="MultiView1" runat="server" ActiveViewIndex="0">
                <asp:View ID="View1" runat="server">
                    <h2 class="mt-4">Detalles Básicos</h2>
                    <asp:GridView ID="gvBasicDetails" runat="server" AutoGenerateColumns="true" CssClass="table table-striped table-bordered">
                    </asp:GridView>
                </asp:View>

                <asp:View ID="View2" runat="server">
                    <h2 class="mt-4">Detalles de Precios</h2>
                    <asp:GridView ID="gvPriceDetails" runat="server" AutoGenerateColumns="true" CssClass="table table-striped table-bordered">
                    </asp:GridView>
                </asp:View>
            </asp:MultiView>
            <br />
            <asp:Label ID="lblError" runat="server" ForeColor="Red" Visible="false" CssClass="alert alert-danger"></asp:Label>
        </div>
    </form>
</body>
</html>