using System;
using System.Configuration;
using System.Text;
using Oracle.ManagedDataAccess.Client;

namespace kumaricinemas
{
    public partial class _Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDashboard();
            }
        }

        private void LoadDashboard()
        {
            string connStr = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();

                // Summary counts
                lblUserCount.Text = GetCount(conn, "Users");
                lblMovieCount.Text = GetCount(conn, "Movies");
                lblTheaterCount.Text = GetCount(conn, "TheaterCityHalls");
                lblShowCount.Text = GetCount(conn, "Shows");
                lblBookingCount.Text = GetCount(conn, "Bookings");
                lblTicketCount.Text = GetCount(conn, "Tickets");

                // Genre distribution
                LoadChartData(conn,
                    "SELECT GENRE, COUNT(*) AS CNT FROM Movies GROUP BY GENRE ORDER BY CNT DESC",
                    "GENRE", "CNT", hfGenreLabels, hfGenreData);

                // Booking status distribution
                LoadChartData(conn,
                    "SELECT BOOKINGSTATUS, COUNT(*) AS CNT FROM Bookings GROUP BY BOOKINGSTATUS ORDER BY CNT DESC",
                    "BOOKINGSTATUS", "CNT", hfBookingLabels, hfBookingData);

                // Tickets by theater
                LoadChartData(conn,
                    "SELECT TCH.CITYHALLNAME, COUNT(*) AS CNT FROM Tickets T " +
                    "JOIN Shows S ON T.SHOWID = S.SHOWID " +
                    "JOIN Halls H ON S.HALLID = H.HALLID " +
                    "JOIN TheaterCityHalls TCH ON H.THEATERCITYHALLID = TCH.THEATERCITYHALLID " +
                    "GROUP BY TCH.CITYHALLNAME ORDER BY CNT DESC",
                    "CITYHALLNAME", "CNT", hfTheaterLabels, hfTheaterData);
            }
        }

        private string GetCount(OracleConnection conn, string tableName)
        {
            using (OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM " + tableName, conn))
            {
                object result = cmd.ExecuteScalar();
                return result != null ? result.ToString() : "0";
            }
        }

        private void LoadChartData(OracleConnection conn, string sql, string labelCol, string dataCol,
            System.Web.UI.WebControls.HiddenField hfLabels, System.Web.UI.WebControls.HiddenField hfData)
        {
            StringBuilder labels = new StringBuilder("[");
            StringBuilder data = new StringBuilder("[");
            bool first = true;

            using (OracleCommand cmd = new OracleCommand(sql, conn))
            {
                using (OracleDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        if (!first) { labels.Append(","); data.Append(","); }
                        first = false;
                        string lbl = dr[labelCol] != DBNull.Value ? dr[labelCol].ToString() : "Unknown";
                        labels.AppendFormat("\"{0}\"", lbl.Replace("\"", "\\\""));
                        data.Append(dr[dataCol].ToString());
                    }
                }
            }

            labels.Append("]");
            data.Append("]");
            hfLabels.Value = labels.ToString();
            hfData.Value = data.ToString();
        }
    }
}
