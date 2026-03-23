using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace kumaricinemas
{
    public partial class UserTicket : Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUsers();
            }
        }

        private void LoadUsers()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand("SELECT USERID, FULLNAME FROM Users ORDER BY USERID", conn);
                OracleDataReader reader = cmd.ExecuteReader();
                ddlUser.Items.Clear();
                ddlUser.Items.Add(new ListItem("-- Select User --", ""));
                while (reader.Read())
                {
                    ddlUser.Items.Add(new ListItem(reader["FULLNAME"].ToString(), reader["USERID"].ToString()));
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlUser.SelectedValue))
                return;

            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand(@"
                    SELECT TK.TICKETID, BK.BOOKINGID, M.MOVIETITLE, H.HALLNAME, 
                        T.THEATERNAME, TCH.CITY, 
                        'Row ' || SE.SEATROW || ' Seat ' || SE.SEATNUMBER AS SEATINFO,
                        S.SHOWDATE, S.SHOWTIME, 
                        TK.PAYMENTTYPE, TK.TICKETTYPE, P.BASEPRICE
                    FROM Tickets TK
                    JOIN Bookings BK ON TK.BOOKINGID = BK.BOOKINGID
                    JOIN Shows S ON TK.SHOWID = S.SHOWID
                    JOIN Movies M ON S.MOVIEID = M.MOVIEID
                    JOIN Halls H ON S.HALLID = H.HALLID
                    JOIN TheaterCityHalls TCH ON H.THEATERCITYHALLID = TCH.THEATERCITYHALLID
                    JOIN Theaters T ON TCH.THEATERID = T.THEATERID
                    JOIN Seats SE ON TK.SEATID = SE.SEATID
                    JOIN Pricings P ON TK.PRICINGID = P.PRICINGID
                    WHERE BK.USERID = :userid
                    AND S.SHOWDATE >= ADD_MONTHS(SYSDATE, -6)
                    ORDER BY S.SHOWDATE DESC, S.SHOWTIME DESC", conn);

                cmd.Parameters.Add(":userid", OracleDbType.Varchar2).Value = ddlUser.SelectedValue;

                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvUserTickets.DataSource = dt;
                gvUserTickets.DataBind();

                lblResult.Text = dt.Rows.Count > 0 
                    ? "Found " + dt.Rows.Count + " ticket(s) in the last 6 months." 
                    : "No tickets found for this user in the last 6 months.";
                lblResult.Visible = true;
            }
        }

        protected void gvUserTickets_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvUserTickets.PageIndex = e.NewPageIndex;
            btnSearch_Click(sender, e);
        }
    }
}
