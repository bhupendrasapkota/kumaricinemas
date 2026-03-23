using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace kumaricinemas
{
    public partial class TheaterCityHallMovie : Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTheaterCityHalls();
            }
        }

        private void LoadTheaterCityHalls()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand(@"SELECT TCH.THEATERCITYHALLID, TCH.CITYHALLNAME || ' (' || TCH.CITY || ')' AS DISPLAYNAME 
                    FROM TheaterCityHalls TCH ORDER BY TCH.THEATERCITYHALLID", conn);
                OracleDataReader reader = cmd.ExecuteReader();
                ddlTCH.Items.Clear();
                ddlTCH.Items.Add(new ListItem("-- Select Theater City Hall --", ""));
                while (reader.Read())
                {
                    ddlTCH.Items.Add(new ListItem(reader["DISPLAYNAME"].ToString(), reader["THEATERCITYHALLID"].ToString()));
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlTCH.SelectedValue))
                return;

            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand(@"
                    SELECT DISTINCT M.MOVIETITLE, M.GENRE, M.DURATION, M.LANGUAGE, 
                        H.HALLNAME, H.HALLCAPACITY, S.SHOWDATE, S.SHOWTIME
                    FROM Shows S
                    JOIN Movies M ON S.MOVIEID = M.MOVIEID
                    JOIN Halls H ON S.HALLID = H.HALLID
                    WHERE H.THEATERCITYHALLID = :tchid
                    ORDER BY S.SHOWDATE DESC, S.SHOWTIME", conn);

                cmd.Parameters.Add(":tchid", OracleDbType.Varchar2).Value = ddlTCH.SelectedValue;

                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvTCHMovies.DataSource = dt;
                gvTCHMovies.DataBind();

                lblResult.Text = dt.Rows.Count > 0 
                    ? "Found " + dt.Rows.Count + " show(s) at this location." 
                    : "No shows found at this location.";
                lblResult.Visible = true;
            }
        }

        protected void gvTCHMovies_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTCHMovies.PageIndex = e.NewPageIndex;
            btnSearch_Click(sender, e);
        }
    }
}
