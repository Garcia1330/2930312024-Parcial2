using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace _2930312024_Parcial2
{
    public partial class OrdersByMonth : Page
    {
       
        private readonly string connectionString = "Data Source=sqlventas2025.public.6b748ed8ba69.database.windows.net,3342;Initial Catalog=AdventureWorksLT2022;User ID=useradlt25;Password=utec202582;MultipleActiveResultSets=false;Encrypt=true;TrustServerCertificate=false;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadOrdersData();
            }
        }

        private void LoadOrdersData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    
                    string sqlQuery = @"
                        SELECT
                            YEAR(OrderDate) AS [Year],
                            MONTH(OrderDate) AS [Month],
                            COUNT(SalesOrderID) AS OrderCount
                        FROM
                            SalesLT.SalesOrderHeader
                        GROUP BY
                            YEAR(OrderDate),
                            MONTH(OrderDate)
                        ORDER BY
                            [Year],
                            [Month]";

                    using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        
                        gvOrders.DataSource = dt;
                        gvOrders.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Error al conectar o consultar la base de datos: " + ex.Message;
                lblError.Visible = true;
            }
        }
    }
}