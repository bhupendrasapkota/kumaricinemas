using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace kumaricinemas
{
    public partial class UserDetails : Page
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
            OracleCommand cmd = new OracleCommand("SELECT NVL(MAX(TO_NUMBER(SUBSTR(USERID, 2))), 0) + 1 FROM Users", conn);
            int next = Convert.ToInt32(cmd.ExecuteScalar());
            return "U" + next.ToString("D2");
        }

        private void BindGrid()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand("SELECT USERID, FULLNAME, EMAIL, PHONENUMBER, ADDRESS, REGISTRATIONDATE FROM Users ORDER BY USERID", conn);
                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvUsers.DataSource = dt;
                gvUsers.DataBind();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd;

                if (string.IsNullOrEmpty(hfUserID.Value))
                {
                    string newId = GetNextID(conn);
                    cmd = new OracleCommand("INSERT INTO Users (USERID, FULLNAME, EMAIL, PASSWORD, PHONENUMBER, ADDRESS, REGISTRATIONDATE) VALUES (:userid, :fullname, :email, :pwd, :phone, :addr, SYSDATE)", conn);
                    cmd.Parameters.Add(":userid", OracleDbType.Varchar2).Value = newId;
                }
                else
                {
                    cmd = new OracleCommand("UPDATE Users SET FULLNAME = :fullname, EMAIL = :email, PASSWORD = :pwd, PHONENUMBER = :phone, ADDRESS = :addr WHERE USERID = :userid", conn);
                    cmd.Parameters.Add(":userid", OracleDbType.Varchar2).Value = hfUserID.Value;
                }

                cmd.BindByName = true;
                cmd.Parameters.Add(":fullname", OracleDbType.Varchar2).Value = txtFullName.Text.Trim();
                cmd.Parameters.Add(":email", OracleDbType.Varchar2).Value = txtEmail.Text.Trim();
                cmd.Parameters.Add(":pwd", OracleDbType.Varchar2).Value = txtPassword.Text.Trim();
                cmd.Parameters.Add(":phone", OracleDbType.Varchar2).Value = txtPhone.Text.Trim();

                if (!string.IsNullOrEmpty(txtAddress.Text))
                    cmd.Parameters.Add(":addr", OracleDbType.Varchar2).Value = txtAddress.Text.Trim();
                else
                    cmd.Parameters.Add(":addr", OracleDbType.Varchar2).Value = DBNull.Value;

                cmd.ExecuteNonQuery();
            }

            ShowStatus(string.IsNullOrEmpty(hfUserID.Value) ? "User added successfully!" : "User updated successfully!", true);
            ClearForm();
            BindGrid();
        }

        protected void gvUsers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string userId = e.CommandArgument.ToString();

            if (e.CommandName == "EditUser")
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand("SELECT USERID, FULLNAME, EMAIL, PASSWORD, PHONENUMBER, ADDRESS FROM Users WHERE USERID = :userid", conn);
                    cmd.Parameters.Add(":userid", OracleDbType.Varchar2).Value = userId;
                    OracleDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        hfUserID.Value = reader["USERID"].ToString();
                        txtFullName.Text = reader["FULLNAME"].ToString();
                        txtEmail.Text = reader["EMAIL"].ToString();
                        txtPassword.Text = reader["PASSWORD"].ToString();
                        txtPhone.Text = reader["PHONENUMBER"].ToString();
                        txtAddress.Text = reader["ADDRESS"] != DBNull.Value ? reader["ADDRESS"].ToString() : "";
                        lblFormTitle.Text = "Edit User";
                    }
                }
            }
            else if (e.CommandName == "DeleteUser")
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand("DELETE FROM Users WHERE USERID = :userid", conn);
                    cmd.Parameters.Add(":userid", OracleDbType.Varchar2).Value = userId;
                    cmd.ExecuteNonQuery();
                }
                ShowStatus("User deleted successfully!", true);
                BindGrid();
            }
        }

        protected void gvUsers_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvUsers.PageIndex = e.NewPageIndex;
            BindGrid();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            hfUserID.Value = "";
            txtFullName.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";
            txtPhone.Text = "";
            txtAddress.Text = "";
            lblFormTitle.Text = "Add New User";
        }

        private void ShowStatus(string message, bool isSuccess)
        {
            lblStatus.Text = message;
            lblStatus.CssClass = isSuccess ? "status-label alert alert-success" : "status-label alert alert-danger";
            lblStatus.Visible = true;
        }
    }
}
