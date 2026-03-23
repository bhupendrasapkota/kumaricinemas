using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace kumaricinemas
{
    public partial class MovieDetails : Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        private string GetNextID(OracleConnection conn)
        {
            OracleCommand cmd = new OracleCommand("SELECT NVL(MAX(TO_NUMBER(SUBSTR(MOVIEID, 2))), 0) + 1 FROM Movies", conn);
            int next = Convert.ToInt32(cmd.ExecuteScalar());
            return "M" + next.ToString("D2");
        }

        private void BindGrid()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand("SELECT MOVIEID, MOVIETITLE, GENRE, DURATION, LANGUAGE, RELEASEDATE, RATING, DIRECTOR FROM Movies ORDER BY MOVIEID", conn);
                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvMovies.DataSource = dt;
                gvMovies.DataBind();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd;

                if (string.IsNullOrEmpty(hfMovieID.Value))
                {
                    string newId = GetNextID(conn);
                    cmd = new OracleCommand("INSERT INTO Movies (MOVIEID, MOVIETITLE, GENRE, DURATION, LANGUAGE, RELEASEDATE, RATING, DIRECTOR) VALUES (:mid, :title, :genre, :dur, :lang, :rdate, :rating, :director)", conn);
                    cmd.Parameters.Add(":mid", OracleDbType.Varchar2).Value = newId;
                }
                else
                {
                    cmd = new OracleCommand("UPDATE Movies SET MOVIETITLE = :title, GENRE = :genre, DURATION = :dur, LANGUAGE = :lang, RELEASEDATE = :rdate, RATING = :rating, DIRECTOR = :director WHERE MOVIEID = :mid", conn);
                    cmd.Parameters.Add(":mid", OracleDbType.Varchar2).Value = hfMovieID.Value;
                }

                cmd.BindByName = true;
                cmd.Parameters.Add(":title", OracleDbType.Varchar2).Value = txtTitle.Text.Trim();
                cmd.Parameters.Add(":genre", OracleDbType.Varchar2).Value = txtGenre.Text.Trim();
                cmd.Parameters.Add(":dur", OracleDbType.Int32).Value = Convert.ToInt32(txtDuration.Text.Trim());
                cmd.Parameters.Add(":lang", OracleDbType.Varchar2).Value = txtLanguage.Text.Trim();
                cmd.Parameters.Add(":rdate", OracleDbType.Date).Value = DateTime.Parse(txtReleaseDate.Text.Trim());
                cmd.Parameters.Add(":rating", OracleDbType.Varchar2).Value = txtRating.Text.Trim();
                cmd.Parameters.Add(":director", OracleDbType.Varchar2).Value = txtDirector.Text.Trim();

                cmd.ExecuteNonQuery();
            }

            ShowStatus(string.IsNullOrEmpty(hfMovieID.Value) ? "Movie added successfully!" : "Movie updated successfully!", true);
            ClearForm();
            BindGrid();
        }

        protected void gvMovies_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string movieId = e.CommandArgument.ToString();

            if (e.CommandName == "EditMovie")
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand("SELECT MOVIEID, MOVIETITLE, GENRE, DURATION, LANGUAGE, RELEASEDATE, RATING, DIRECTOR FROM Movies WHERE MOVIEID = :mid", conn);
                    cmd.Parameters.Add(":mid", OracleDbType.Varchar2).Value = movieId;
                    OracleDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        hfMovieID.Value = reader["MOVIEID"].ToString();
                        txtTitle.Text = reader["MOVIETITLE"].ToString();
                        txtGenre.Text = reader["GENRE"].ToString();
                        txtDuration.Text = reader["DURATION"].ToString();
                        txtLanguage.Text = reader["LANGUAGE"].ToString();
                        txtReleaseDate.Text = Convert.ToDateTime(reader["RELEASEDATE"]).ToString("yyyy-MM-dd");
                        txtRating.Text = reader["RATING"].ToString();
                        txtDirector.Text = reader["DIRECTOR"].ToString();
                        lblFormTitle.Text = "Edit Movie";
                    }
                }
            }
            else if (e.CommandName == "DeleteMovie")
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand("DELETE FROM Movies WHERE MOVIEID = :mid", conn);
                    cmd.Parameters.Add(":mid", OracleDbType.Varchar2).Value = movieId;
                    cmd.ExecuteNonQuery();
                }
                ShowStatus("Movie deleted successfully!", true);
                BindGrid();
            }
        }

        protected void gvMovies_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvMovies.PageIndex = e.NewPageIndex;
            BindGrid();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            hfMovieID.Value = "";
            txtTitle.Text = "";
            txtGenre.Text = "";
            txtDuration.Text = "";
            txtLanguage.Text = "";
            txtReleaseDate.Text = "";
            txtRating.Text = "";
            txtDirector.Text = "";
            lblFormTitle.Text = "Add New Movie";
        }

        private void ShowStatus(string message, bool isSuccess)
        {
            lblStatus.Text = message;
            lblStatus.CssClass = isSuccess ? "status-label alert alert-success" : "status-label alert alert-danger";
            lblStatus.Visible = true;
        }
    }
}
