using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace kumaricinemas
{
    public partial class ShowtimesDetails : Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMovies();
                LoadHalls();
                BindGrid();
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

        private void LoadHalls()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand(@"SELECT H.HALLID, H.HALLNAME || ' - ' || H.HALLTYPE || ' (Cap: ' || H.HALLCAPACITY || ') - ' || TCH.CITYHALLNAME AS DISPLAYNAME 
                    FROM Halls H 
                    JOIN TheaterCityHalls TCH ON H.THEATERCITYHALLID = TCH.THEATERCITYHALLID 
                    ORDER BY H.HALLID", conn);
                OracleDataReader reader = cmd.ExecuteReader();
                ddlHall.Items.Clear();
                ddlHall.Items.Add(new ListItem("-- Select Hall --", ""));
                while (reader.Read())
                {
                    ddlHall.Items.Add(new ListItem(reader["DISPLAYNAME"].ToString(), reader["HALLID"].ToString()));
                }
            }
        }

        private string GetNextID(OracleConnection conn)
        {
            OracleCommand cmd = new OracleCommand("SELECT NVL(MAX(TO_NUMBER(SUBSTR(SHOWID, 3))), 0) + 1 FROM Shows", conn);
            int next = Convert.ToInt32(cmd.ExecuteScalar());
            return "SH" + next.ToString("D2");
        }

        private void BindGrid()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand(@"SELECT S.SHOWID, M.MOVIETITLE, H.HALLNAME || ' - ' || TCH.CITYHALLNAME AS HALLNAME, H.HALLTYPE, H.HALLCAPACITY, S.SHOWDATE, S.SHOWTIME, S.SHOWTYPE 
                    FROM Shows S 
                    JOIN Movies M ON S.MOVIEID = M.MOVIEID 
                    JOIN Halls H ON S.HALLID = H.HALLID 
                    JOIN TheaterCityHalls TCH ON H.THEATERCITYHALLID = TCH.THEATERCITYHALLID 
                    ORDER BY S.SHOWID", conn);
                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvShows.DataSource = dt;
                gvShows.DataBind();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd;

                if (string.IsNullOrEmpty(hfShowID.Value))
                {
                    string newId = GetNextID(conn);
                    cmd = new OracleCommand("INSERT INTO Shows (SHOWID, SHOWTIME, SHOWDATE, SHOWTYPE, MOVIEID, HALLID) VALUES (:shid, :stime, :sdate, :stype, :mid, :hid)", conn);
                    cmd.Parameters.Add(":shid", OracleDbType.Varchar2).Value = newId;
                }
                else
                {
                    cmd = new OracleCommand("UPDATE Shows SET SHOWTIME = :stime, SHOWDATE = :sdate, SHOWTYPE = :stype, MOVIEID = :mid, HALLID = :hid WHERE SHOWID = :shid", conn);
                    cmd.Parameters.Add(":shid", OracleDbType.Varchar2).Value = hfShowID.Value;
                }

                cmd.BindByName = true;
                cmd.Parameters.Add(":stime", OracleDbType.Varchar2).Value = txtShowTime.Text.Trim();
                cmd.Parameters.Add(":sdate", OracleDbType.Date).Value = DateTime.Parse(txtShowDate.Text.Trim());
                cmd.Parameters.Add(":stype", OracleDbType.Varchar2).Value = txtShowType.Text.Trim();
                cmd.Parameters.Add(":mid", OracleDbType.Varchar2).Value = ddlMovie.SelectedValue;
                cmd.Parameters.Add(":hid", OracleDbType.Varchar2).Value = ddlHall.SelectedValue;

                cmd.ExecuteNonQuery();
            }

            ShowStatus(string.IsNullOrEmpty(hfShowID.Value) ? "Show added successfully!" : "Show updated successfully!", true);
            ClearForm();
            BindGrid();
        }

        protected void gvShows_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string showId = e.CommandArgument.ToString();

            if (e.CommandName == "EditShow")
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand("SELECT SHOWID, SHOWTIME, SHOWDATE, SHOWTYPE, MOVIEID, HALLID FROM Shows WHERE SHOWID = :shid", conn);
                    cmd.Parameters.Add(":shid", OracleDbType.Varchar2).Value = showId;
                    OracleDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        hfShowID.Value = reader["SHOWID"].ToString();
                        txtShowTime.Text = reader["SHOWTIME"].ToString();
                        txtShowDate.Text = Convert.ToDateTime(reader["SHOWDATE"]).ToString("yyyy-MM-dd");
                        txtShowType.Text = reader["SHOWTYPE"].ToString();
                        ddlMovie.SelectedValue = reader["MOVIEID"].ToString();
                        ddlHall.SelectedValue = reader["HALLID"].ToString();
                        lblFormTitle.Text = "Edit Show";
                    }
                }
            }
            else if (e.CommandName == "DeleteShow")
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand("DELETE FROM Shows WHERE SHOWID = :shid", conn);
                    cmd.Parameters.Add(":shid", OracleDbType.Varchar2).Value = showId;
                    cmd.ExecuteNonQuery();
                }
                ShowStatus("Show deleted successfully!", true);
                BindGrid();
            }
        }

        protected void gvShows_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvShows.PageIndex = e.NewPageIndex;
            BindGrid();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            hfShowID.Value = "";
            txtShowTime.Text = "";
            txtShowDate.Text = "";
            txtShowType.Text = "";
            ddlMovie.SelectedIndex = 0;
            ddlHall.SelectedIndex = 0;
            lblFormTitle.Text = "Add New Show";
        }

        private void ShowStatus(string message, bool isSuccess)
        {
            lblStatus.Text = message;
            lblStatus.CssClass = isSuccess ? "status-label alert alert-success" : "status-label alert alert-danger";
            lblStatus.Visible = true;
        }
    }
}
