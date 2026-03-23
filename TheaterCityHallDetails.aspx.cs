using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace kumaricinemas
{
    public partial class TheaterCityHallDetails : Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTheaters();
                BindGrid();
            }
        }

        private void LoadTheaters()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand("SELECT THEATERID, THEATERNAME FROM Theaters ORDER BY THEATERID", conn);
                OracleDataReader reader = cmd.ExecuteReader();
                ddlTheater.Items.Clear();
                ddlTheater.Items.Add(new ListItem("-- Select Theater --", ""));
                while (reader.Read())
                {
                    ddlTheater.Items.Add(new ListItem(reader["THEATERNAME"].ToString(), reader["THEATERID"].ToString()));
                }
            }
        }

        private string GetNextID(OracleConnection conn)
        {
            OracleCommand cmd = new OracleCommand("SELECT NVL(MAX(TO_NUMBER(SUBSTR(THEATERCITYHALLID, 4))), 0) + 1 FROM TheaterCityHalls", conn);
            int next = Convert.ToInt32(cmd.ExecuteScalar());
            return "TCH" + next.ToString("D2");
        }

        private void BindGrid()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand(@"SELECT TCH.THEATERCITYHALLID, T.THEATERNAME, TCH.CITYHALLNAME, TCH.CITY 
                    FROM TheaterCityHalls TCH JOIN Theaters T ON TCH.THEATERID = T.THEATERID 
                    ORDER BY TCH.THEATERCITYHALLID", conn);
                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvTCH.DataSource = dt;
                gvTCH.DataBind();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd;

                if (string.IsNullOrEmpty(hfTCHID.Value))
                {
                    string newId = GetNextID(conn);
                    cmd = new OracleCommand("INSERT INTO TheaterCityHalls (THEATERCITYHALLID, CITYHALLNAME, CITY, THEATERID) VALUES (:tchid, :chname, :city, :tid)", conn);
                    cmd.Parameters.Add(":tchid", OracleDbType.Varchar2).Value = newId;
                }
                else
                {
                    cmd = new OracleCommand("UPDATE TheaterCityHalls SET CITYHALLNAME = :chname, CITY = :city, THEATERID = :tid WHERE THEATERCITYHALLID = :tchid", conn);
                    cmd.Parameters.Add(":tchid", OracleDbType.Varchar2).Value = hfTCHID.Value;
                }

                cmd.BindByName = true;
                cmd.Parameters.Add(":chname", OracleDbType.Varchar2).Value = txtCityHallName.Text.Trim();
                cmd.Parameters.Add(":city", OracleDbType.Varchar2).Value = txtCity.Text.Trim();
                cmd.Parameters.Add(":tid", OracleDbType.Varchar2).Value = ddlTheater.SelectedValue;

                cmd.ExecuteNonQuery();
            }

            ShowStatus(string.IsNullOrEmpty(hfTCHID.Value) ? "City Hall added successfully!" : "City Hall updated successfully!", true);
            ClearForm();
            BindGrid();
        }

        protected void gvTCH_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string tchId = e.CommandArgument.ToString();

            if (e.CommandName == "EditTCH")
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand("SELECT THEATERCITYHALLID, CITYHALLNAME, CITY, THEATERID FROM TheaterCityHalls WHERE THEATERCITYHALLID = :tchid", conn);
                    cmd.Parameters.Add(":tchid", OracleDbType.Varchar2).Value = tchId;
                    OracleDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        hfTCHID.Value = reader["THEATERCITYHALLID"].ToString();
                        txtCityHallName.Text = reader["CITYHALLNAME"].ToString();
                        txtCity.Text = reader["CITY"].ToString();
                        ddlTheater.SelectedValue = reader["THEATERID"].ToString();
                        lblFormTitle.Text = "Edit City Hall";
                    }
                }
            }
            else if (e.CommandName == "DeleteTCH")
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand("DELETE FROM TheaterCityHalls WHERE THEATERCITYHALLID = :tchid", conn);
                    cmd.Parameters.Add(":tchid", OracleDbType.Varchar2).Value = tchId;
                    cmd.ExecuteNonQuery();
                }
                ShowStatus("City Hall deleted successfully!", true);
                BindGrid();
            }
        }

        protected void gvTCH_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTCH.PageIndex = e.NewPageIndex;
            BindGrid();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            hfTCHID.Value = "";
            txtCityHallName.Text = "";
            txtCity.Text = "";
            ddlTheater.SelectedIndex = 0;
            lblFormTitle.Text = "Add New City Hall";
        }

        private void ShowStatus(string message, bool isSuccess)
        {
            lblStatus.Text = message;
            lblStatus.CssClass = isSuccess ? "status-label alert alert-success" : "status-label alert alert-danger";
            lblStatus.Visible = true;
        }
    }
}
