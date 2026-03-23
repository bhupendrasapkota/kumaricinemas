using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace kumaricinemas
{
    public partial class MovieOccupancy : Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMovies();
            }
        }

        private void LoadMovies()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand("SELECT MOVIEID, MOVIETITLE FROM Movies ORDER BY MOVIEID", conn);
                OracleDataReader reader = cmd.ExecuteReader();
                ddlMovie.Items.Clear();
                ddlMovie.Items.Add(new ListItem("-- Select Movie --", ""));
                while (reader.Read())
                {
                    ddlMovie.Items.Add(new ListItem(reader["MOVIETITLE"].ToString(), reader["MOVIEID"].ToString()));
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlMovie.SelectedValue))
                return;

            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand(@"
                    SELECT * FROM (
                        SELECT 
                            ROW_NUMBER() OVER (ORDER BY ROUND(COUNT(TK.TICKETID) * 100.0 / H.HALLCAPACITY, 2) DESC) AS RANK,
                            T.THEATERNAME, TCH.CITY, H.HALLNAME, H.HALLCAPACITY,
                            COUNT(TK.TICKETID) AS TICKETSSOLD,
                            ROUND(COUNT(TK.TICKETID) * 100.0 / H.HALLCAPACITY, 2) AS OCCUPANCYPCT
                        FROM Shows S
                        JOIN Halls H ON S.HALLID = H.HALLID
                        JOIN TheaterCityHalls TCH ON H.THEATERCITYHALLID = TCH.THEATERCITYHALLID
                        JOIN Theaters T ON TCH.THEATERID = T.THEATERID
                        LEFT JOIN Tickets TK ON TK.SHOWID = S.SHOWID
                        WHERE S.MOVIEID = :mid
                        GROUP BY T.THEATERNAME, TCH.CITY, H.HALLNAME, H.HALLCAPACITY
                        ORDER BY OCCUPANCYPCT DESC
                    ) WHERE RANK <= 3", conn);

                cmd.Parameters.Add(":mid", OracleDbType.Varchar2).Value = ddlMovie.SelectedValue;

                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvOccupancy.DataSource = dt;
                gvOccupancy.DataBind();

                lblResult.Text = dt.Rows.Count > 0 
                    ? "Top " + dt.Rows.Count + " theater(s) by occupancy for this movie." 
                    : "No data found for this movie.";
                lblResult.Visible = true;
            }
        }
    }
}
