using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _2930312024_Parcial2
{
    public partial class ProductDetails : Page
    {
        private readonly string connectionString = "Data Source=sqlventas2025.public.6b748ed8ba69.database.windows.net,3342;Initial Catalog=AdventureWorksDW2022;User ID=userawdw22;Password=utec202581;MultipleActiveResultSets=false;Encrypt=true;TrustServerCertificate=false;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["ProductKey"] != null && int.TryParse(Request.QueryString["ProductKey"], out int productKey))
                {
                    LoadProductDetails(productKey);
                }
                else
                {
                    lblError.Text = "Por favor, proporcione una clave de producto válida en la URL (ej. ?ProductKey=310).";
                    lblError.Visible = true;
                }
            }
        }

        private void LoadProductDetails(int productKey)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sqlQuery = "SELECT EnglishProductName, Color, Size, StandardCost, ListPrice FROM DimProduct WHERE ProductKey = @ProductKey";

                    using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProductKey", productKey);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblProductName.Text = reader["EnglishProductName"].ToString();
                                DataTable basicDetailsTable = new DataTable();
                                basicDetailsTable.Columns.Add("Detalle", typeof(string));
                                basicDetailsTable.Columns.Add("Valor", typeof(string));
                                basicDetailsTable.Rows.Add("Nombre", reader["EnglishProductName"]);
                                basicDetailsTable.Rows.Add("Color", reader["Color"]);
                                basicDetailsTable.Rows.Add("Tamaño", reader["Size"]);
                                gvBasicDetails.DataSource = basicDetailsTable;
                                gvBasicDetails.DataBind();

                                DataTable priceDetailsTable = new DataTable();
                                priceDetailsTable.Columns.Add("Detalle", typeof(string));
                                priceDetailsTable.Columns.Add("Valor", typeof(string));
                                priceDetailsTable.Rows.Add("Costo Estándar", string.Format("{0:C}", reader["StandardCost"]));
                                priceDetailsTable.Rows.Add("Precio de Venta", string.Format("{0:C}", reader["ListPrice"]));
                                gvPriceDetails.DataSource = priceDetailsTable;
                                gvPriceDetails.DataBind();
                            }
                            else
                            {
                                lblError.Text = "Producto no encontrado.";
                                lblError.Visible = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Error al conectar con la base de datos: " + ex.Message;
                lblError.Visible = true;
            }
        }

        protected void btnToggleView_Click(object sender, EventArgs e)
        {
            if (MultiView1.ActiveViewIndex == 0)
            {
                MultiView1.ActiveViewIndex = 1;
                btnToggleView.Text = "Cambiar a Detalles Básicos";
            }
            else
            {
                MultiView1.ActiveViewIndex = 0;
                btnToggleView.Text = "Cambiar a Precios";
            }
        }
    }
}