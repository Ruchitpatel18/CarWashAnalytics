using System;
using System.Configuration;
using System.Data;
using Npgsql;
using System.Web.UI;
using System.IO;
using System.Web;
using System.Linq;
using System.Web.UI.WebControls;

namespace CarWashAnalytics
{
    public partial class _Default : Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["CarWashDb"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    DateTime fromDate = DateTime.Parse(txtFrom.Value);
                    DateTime toDate = DateTime.Parse(txtTo.Value);

                    // 1. Total Count
                    string totalQuery = "SELECT COUNT(*) FROM Services WHERE ServiceDate BETWEEN @f AND @t";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(totalQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("f", fromDate);
                        cmd.Parameters.AddWithValue("t", toDate);
                        litTotal.Text = cmd.ExecuteScalar().ToString();
                    }

                    // 2. Chart Logic (Cumulative)
                    TimeSpan totalSpan = toDate - fromDate;
                    double step = totalSpan.TotalHours / 5;
                    int p1 = GetChartPointCount(conn, fromDate, fromDate.AddHours(step));
                    int p2 = GetChartPointCount(conn, fromDate, fromDate.AddHours(step * 2));
                    int p3 = GetChartPointCount(conn, fromDate, fromDate.AddHours(step * 3));
                    int p4 = GetChartPointCount(conn, fromDate, fromDate.AddHours(step * 4));
                    int p5 = GetChartPointCount(conn, fromDate, toDate);

                    string chartScript = $"renderDashboardChart([{p1}, {p2}, {p3}, {p4}, {p5}]);";
                    ScriptManager.RegisterStartupScript(this, GetType(), "chart", chartScript, true);

                    // 3. Service Cards
                    litBasic.Text = GetTypeCount(conn, "Basic Wash", fromDate, toDate);
                    litDeluxe.Text = GetTypeCount(conn, "Deluxe Wash", fromDate, toDate);
                    litInterior.Text = GetTypeCount(conn, "Interior Cleaning", fromDate, toDate);
                    litPremium.Text = GetTypeCount(conn, "Premium Detailing", fromDate, toDate);
                }
                catch (Exception ex)
                {
                    Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
                }
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT id as \"ID\", servicename as \"Service Type\", servicedate as \"Date Time\" FROM Services " +
                                 "WHERE ServiceDate BETWEEN @f AND @t ORDER BY ServiceDate DESC";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("f", DateTime.Parse(txtFrom.Value));
                        cmd.Parameters.AddWithValue("t", DateTime.Parse(txtTo.Value));

                        using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            // Bind data to the hidden GridView
                            gvExport.DataSource = dt;
                            gvExport.DataBind();

                            if (dt.Rows.Count == 0)
                            {
                                Response.Write("<script>alert('No data found to export!');</script>");
                                return;
                            }

                            // Prepare Excel Download
                            Response.Clear();
                            Response.Buffer = true;
                            Response.AddHeader("content-disposition", "attachment;filename=CarWashReport.xls");
                            Response.ContentType = "application/vnd.ms-excel";
                            Response.Charset = "";

                            using (StringWriter sw = new StringWriter())
                            {
                                using (HtmlTextWriter hw = new HtmlTextWriter(sw))
                                {
                                    // CRITICAL: This line turns the GridView into the HTML Excel expects
                                    gvExport.RenderControl(hw);
                                    Response.Output.Write(sw.ToString());
                                    Response.Flush();
                                    Response.SuppressContent = true; // Prevents extra HTML from leaking in
                                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Response.Write("<script>alert('Export Failed: " + ex.Message + "');</script>");
                }
            }
        }

        private int GetChartPointCount(NpgsqlConnection conn, DateTime start, DateTime endPoint)
        {
            string sql = "SELECT COUNT(*) FROM Services WHERE ServiceDate BETWEEN @s AND @e";
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("s", start);
                cmd.Parameters.AddWithValue("e", endPoint);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private string GetTypeCount(NpgsqlConnection conn, string type, DateTime from, DateTime to)
        {
            string sql = "SELECT COUNT(*) FROM Services WHERE ServiceName = @type AND ServiceDate BETWEEN @f AND @t";
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("type", type);
                cmd.Parameters.AddWithValue("f", from);
                cmd.Parameters.AddWithValue("t", to);
                return cmd.ExecuteScalar().ToString();
            }
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            // Essential for GridView export to work
        }
    }
}