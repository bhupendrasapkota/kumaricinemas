using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace kumaricinemas
{
    public partial class TicketDetails : Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadBookings();
                LoadShows();
                LoadSeats();
                LoadPricings();
                BindGrid();
            }
        }

        private void LoadBookings()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand(@"SELECT B.BOOKINGID, B.BOOKINGID || ' - ' || U.FULLNAME || ' (' || B.BOOKINGSTATUS || ')' AS DISPLAYNAME 
                    FROM Bookings B JOIN Users U ON B.USERID = U.USERID ORDER BY B.BOOKINGID", conn);
                OracleDataReader reader = cmd.ExecuteReader();
                ddlBooking.Items.Clear();
                ddlBooking.Items.Add(new ListItem("-- Select Booking --", ""));
                while (reader.Read())
                {
                    ddlBooking.Items.Add(new ListItem(reader["DISPLAYNAME"].ToString(), reader["BOOKINGID"].ToString()));
                }
            }
        }

        private void LoadShows()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand(@"SELECT S.SHOWID, M.MOVIETITLE || ' - ' || S.SHOWDATE || ' ' || S.SHOWTIME AS SHOWINFO 
                    FROM Shows S JOIN Movies M ON S.MOVIEID = M.MOVIEID ORDER BY S.SHOWID", conn);
                OracleDataReader reader = cmd.ExecuteReader();
                ddlShow.Items.Clear();
                ddlShow.Items.Add(new ListItem("-- Select Show --", ""));
                while (reader.Read())
                {
                    ddlShow.Items.Add(new ListItem(reader["SHOWINFO"].ToString(), reader["SHOWID"].ToString()));
                }
            }
        }

        private void LoadSeats()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand(@"SELECT SE.SEATID, 'Row ' || SE.SEATROW || ' Seat ' || SE.SEATNUMBER || ' (' || SE.SEATTYPE || ') - ' || H.HALLNAME || ' ' || TCH.CITYHALLNAME AS SEATINFO 
                    FROM Seats SE 
                    JOIN Halls H ON SE.HALLID = H.HALLID 
                    JOIN TheaterCityHalls TCH ON H.THEATERCITYHALLID = TCH.THEATERCITYHALLID 
                    ORDER BY SE.SEATID", conn);
                OracleDataReader reader = cmd.ExecuteReader();
                ddlSeat.Items.Clear();
                ddlSeat.Items.Add(new ListItem("-- Select Seat --", ""));
                while (reader.Read())
                {
                    ddlSeat.Items.Add(new ListItem(reader["SEATINFO"].ToString(), reader["SEATID"].ToString()));
                }
            }
        }

        private void LoadPricings()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand(@"SELECT P.PRICINGID, 'Rs.' || P.BASEPRICE || ' - ' || M.MOVIETITLE || ' / ' || H.HALLNAME AS PRICEINFO 
                    FROM Pricings P 
                    JOIN Movies M ON P.MOVIEID = M.MOVIEID 
                    JOIN Halls H ON P.HALLID = H.HALLID 
                    ORDER BY P.PRICINGID", conn);
                OracleDataReader reader = cmd.ExecuteReader();
                ddlPricing.Items.Clear();
                ddlPricing.Items.Add(new ListItem("-- Select Pricing --", ""));
                while (reader.Read())
                {
                    ddlPricing.Items.Add(new ListItem(reader["PRICEINFO"].ToString(), reader["PRICINGID"].ToString()));
                }
            }
        }

        private string GetNextID(OracleConnection conn)
        {
            OracleCommand cmd = new OracleCommand("SELECT NVL(MAX(TO_NUMBER(SUBSTR(TICKETID, 3))), 0) + 1 FROM Tickets", conn);
            int next = Convert.ToInt32(cmd.ExecuteScalar());
            return "TK" + next.ToString("D2");
        }

        private void BindGrid()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand(@"SELECT T.TICKETID, T.BOOKINGID, M.MOVIETITLE, 
                    'Row ' || SE.SEATROW || ' Seat ' || SE.SEATNUMBER AS SEATINFO, 
                    T.PAYMENTTYPE, T.TICKETTYPE, P.BASEPRICE
                    FROM Tickets T 
                    JOIN Shows S ON T.SHOWID = S.SHOWID 
                    JOIN Movies M ON S.MOVIEID = M.MOVIEID 
                    JOIN Seats SE ON T.SEATID = SE.SEATID 
                    JOIN Pricings P ON T.PRICINGID = P.PRICINGID 
                    ORDER BY T.TICKETID", conn);
                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvTickets.DataSource = dt;
                gvTickets.DataBind();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd;

                if (string.IsNullOrEmpty(hfTicketID.Value))
                {
                    string newId = GetNextID(conn);
                    cmd = new OracleCommand("INSERT INTO Tickets (TICKETID, PURCHASETIME, PAYMENTTYPE, TICKETTYPE, SEATID, PRICINGID, BOOKINGID, SHOWID) VALUES (:tkid, SYSTIMESTAMP, :ptype, :ttype, :seid, :prid, :bkid, :shid)", conn);
                    cmd.Parameters.Add(":tkid", OracleDbType.Varchar2).Value = newId;
                }
                else
                {
                    cmd = new OracleCommand("UPDATE Tickets SET PAYMENTTYPE = :ptype, TICKETTYPE = :ttype, SEATID = :seid, PRICINGID = :prid, BOOKINGID = :bkid, SHOWID = :shid WHERE TICKETID = :tkid", conn);
                    cmd.Parameters.Add(":tkid", OracleDbType.Varchar2).Value = hfTicketID.Value;
                }

                cmd.BindByName = true;
                cmd.Parameters.Add(":ptype", OracleDbType.Varchar2).Value = txtPaymentType.Text.Trim();
                cmd.Parameters.Add(":ttype", OracleDbType.Varchar2).Value = txtTicketType.Text.Trim();
                cmd.Parameters.Add(":seid", OracleDbType.Varchar2).Value = ddlSeat.SelectedValue;
                cmd.Parameters.Add(":prid", OracleDbType.Varchar2).Value = ddlPricing.SelectedValue;
                cmd.Parameters.Add(":bkid", OracleDbType.Varchar2).Value = ddlBooking.SelectedValue;
                cmd.Parameters.Add(":shid", OracleDbType.Varchar2).Value = ddlShow.SelectedValue;

                cmd.ExecuteNonQuery();
            }

            ShowStatus(string.IsNullOrEmpty(hfTicketID.Value) ? "Ticket added successfully!" : "Ticket updated successfully!", true);
            ClearForm();
            BindGrid();
        }

        protected void gvTickets_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string ticketId = e.CommandArgument.ToString();

            if (e.CommandName == "EditTicket")
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand("SELECT TICKETID, PAYMENTTYPE, TICKETTYPE, SEATID, PRICINGID, BOOKINGID, SHOWID FROM Tickets WHERE TICKETID = :tkid", conn);
                    cmd.Parameters.Add(":tkid", OracleDbType.Varchar2).Value = ticketId;
                    OracleDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        hfTicketID.Value = reader["TICKETID"].ToString();
                        txtPaymentType.Text = reader["PAYMENTTYPE"].ToString();
                        txtTicketType.Text = reader["TICKETTYPE"].ToString();
                        ddlSeat.SelectedValue = reader["SEATID"].ToString();
                        ddlPricing.SelectedValue = reader["PRICINGID"].ToString();
                        ddlBooking.SelectedValue = reader["BOOKINGID"].ToString();
                        ddlShow.SelectedValue = reader["SHOWID"].ToString();
                        lblFormTitle.Text = "Edit Ticket";
                    }
                }
            }
            else if (e.CommandName == "DeleteTicket")
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand("DELETE FROM Tickets WHERE TICKETID = :tkid", conn);
                    cmd.Parameters.Add(":tkid", OracleDbType.Varchar2).Value = ticketId;
                    cmd.ExecuteNonQuery();
                }
                ShowStatus("Ticket deleted successfully!", true);
                BindGrid();
            }
        }

        protected void gvTickets_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTickets.PageIndex = e.NewPageIndex;
            BindGrid();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            hfTicketID.Value = "";
            txtPaymentType.Text = "";
            txtTicketType.Text = "";
            ddlSeat.SelectedIndex = 0;
            ddlPricing.SelectedIndex = 0;
            ddlBooking.SelectedIndex = 0;
            ddlShow.SelectedIndex = 0;
            lblFormTitle.Text = "Add New Ticket";
        }

        private void ShowStatus(string message, bool isSuccess)
        {
            lblStatus.Text = message;
            lblStatus.CssClass = isSuccess ? "status-label alert alert-success" : "status-label alert alert-danger";
            lblStatus.Visible = true;
        }
    }
}
