using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace Day1_project
{
    public partial class register : System.Web.UI.Page
    {
        string Con = ConfigurationManager
            .ConnectionStrings["Parisha"]
            .ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCity();
            }
        }

        private void BindCity()
        {
            using (SqlConnection con = new SqlConnection(Con))
            {
                string query = "SELECT CityID, CityName FROM City";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        ddlCity.DataSource = reader;
                        ddlCity.DataTextField = "CityName";
                        ddlCity.DataValueField = "CityID";
                        ddlCity.DataBind();
                    }
                }
            }

            ddlCity.Items.Insert(0, new ListItem("-- Select City --", ""));
        }

        protected void Sumbit_Click(object sender, EventArgs e)
        {
            if (ddlCity.SelectedValue == "")
            {
                Response.Write("Please select a city!");
                return;
            }

            using (SqlConnection con = new SqlConnection(Con))
            {
                string query = @"INSERT INTO dataa
            (Fname, Lname, Email, Phone, Age, CityID, State,
             Country, Address, Pin, Clg, Branch, Sem)
            VALUES
            (@Fname, @Lname, @Email, @Phone, @Age, @CityID, @State,
             @Country, @Address, @Pin, @Clg, @Branch, @Sem)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Fname", TextBox1.Text);
                    cmd.Parameters.AddWithValue("@Lname", TextBox2.Text);
                    cmd.Parameters.AddWithValue("@Email", TextBox3.Text);
                    cmd.Parameters.AddWithValue("@Phone", TextBox4.Text);
                    cmd.Parameters.AddWithValue("@Age", TextBox5.Text);
                    cmd.Parameters.AddWithValue("@CityID",
                        Convert.ToInt32(ddlCity.SelectedValue));
                    cmd.Parameters.AddWithValue("@State", TextBox6.Text);
                    cmd.Parameters.AddWithValue("@Country", TextBox7.Text);
                    cmd.Parameters.AddWithValue("@Address", TextBox8.Text);
                    cmd.Parameters.AddWithValue("@Pin", TextBox9.Text);
                    cmd.Parameters.AddWithValue("@Clg", TextBox10.Text);
                    cmd.Parameters.AddWithValue("@Branch", TextBox11.Text);
                    cmd.Parameters.AddWithValue("@Sem", TextBox12.Text);

                    con.Open();

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        Response.Write("Student Registered Successfully!");
                        ClearFields();
                        BindStudents();
                    }
                    else
                    {
                        Response.Write("Registration Failed!");
                    }
                }
            }
        }

        private void BindStudents()
        {
            using (SqlConnection con = new SqlConnection(Con))
            {
                string query = @"
            SELECT
                D.ID,
                D.Fname,
                D.Email,
                D.Phone,
                C.CityName
            FROM dataa D
            INNER JOIN City C
                ON D.CityID = C.CityID
            ORDER BY D.ID DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();

                        da.Fill(dt);

                        rptStudents.DataSource = dt;
                        rptStudents.DataBind();
                    }
                }
            }
        }

        protected void btnRead_Click(object sender, EventArgs e)
        {
            int id;

            if (!int.TryParse(TextBox0.Text, out id))
            {
                Response.Write("Please enter a valid Student ID!");
                return;
            }

            using (SqlConnection con = new SqlConnection(Con))
            {
                string query = @"SELECT * FROM dataa
                                 WHERE ID = @ID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            TextBox1.Text = reader["Fname"].ToString();
                            TextBox2.Text = reader["Lname"].ToString();
                            TextBox3.Text = reader["Email"].ToString();
                            TextBox4.Text = reader["Phone"].ToString();
                            TextBox5.Text = reader["Age"].ToString();
                            TextBox6.Text = reader["State"].ToString();
                            TextBox7.Text = reader["Country"].ToString();
                            TextBox8.Text = reader["Address"].ToString();
                            TextBox9.Text = reader["Pin"].ToString();
                            TextBox10.Text = reader["Clg"].ToString();
                            TextBox11.Text = reader["Branch"].ToString();
                            TextBox12.Text = reader["Sem"].ToString();

                            string cityId = reader["CityID"].ToString();

                            ddlCity.ClearSelection();

                            ListItem cityItem =
                                ddlCity.Items.FindByValue(cityId);

                            if (cityItem != null)
                            {
                                cityItem.Selected = true;
                            }
                        }
                        else
                        {
                            Response.Write("Student ID not found!");
                        }
                    }
                }
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            int id;

            if (!int.TryParse(TextBox0.Text, out id))
            {
                Response.Write("Please enter a valid Student ID!");
                return;
            }

            if (ddlCity.SelectedValue == "")
            {
                Response.Write("Please select a city!");
                return;
            }

            using (SqlConnection con = new SqlConnection(Con))
            {
                string query = @"UPDATE dataa SET
                    Fname = @Fname,
                    Lname = @Lname,
                    Email = @Email,
                    Phone = @Phone,
                    Age = @Age,
                    CityID = @CityID,
                    State = @State,
                    Country = @Country,
                    Address = @Address,
                    Pin = @Pin,
                    Clg = @Clg,
                    Branch = @Branch,
                    Sem = @Sem
                    WHERE ID = @ID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                    cmd.Parameters.AddWithValue("@Fname", TextBox1.Text);
                    cmd.Parameters.AddWithValue("@Lname", TextBox2.Text);
                    cmd.Parameters.AddWithValue("@Email", TextBox3.Text);
                    cmd.Parameters.AddWithValue("@Phone", TextBox4.Text);
                    cmd.Parameters.AddWithValue("@Age", TextBox5.Text);
                    cmd.Parameters.AddWithValue("@CityID", Convert.ToInt32(ddlCity.SelectedValue));
                    cmd.Parameters.AddWithValue("@State", TextBox6.Text);
                    cmd.Parameters.AddWithValue("@Country", TextBox7.Text);
                    cmd.Parameters.AddWithValue("@Address", TextBox8.Text);
                    cmd.Parameters.AddWithValue("@Pin", TextBox9.Text);
                    cmd.Parameters.AddWithValue("@Clg", TextBox10.Text);
                    cmd.Parameters.AddWithValue("@Branch", TextBox11.Text);
                    cmd.Parameters.AddWithValue("@Sem", TextBox12.Text);

                    con.Open();

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        Response.Write("Student Updated Successfully!");
                    }
                    else
                    {
                        Response.Write("Student ID not found!");
                    }
                }
            }
        }

        protected void Delete_Click(object sender, EventArgs e)
        {
            int id;

            if (!int.TryParse(TextBox0.Text, out id))
            {
                Response.Write("Please enter a valid Student ID!");
                return;
            }

            using (SqlConnection con = new SqlConnection(Con))
            {
                string query = "DELETE FROM dataa WHERE ID = @ID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;

                    con.Open();

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        Response.Write("Student Deleted Successfully!");
                        ClearFields();
                    }
                    else
                    {
                        Response.Write("Student ID not found!");
                    }
                }
            }
        }

        protected void sub_btn_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            TextBox0.Text = "";
            TextBox1.Text = "";
            TextBox2.Text = "";
            TextBox3.Text = "";
            TextBox4.Text = "";
            TextBox5.Text = "";
            TextBox6.Text = "";
            TextBox7.Text = "";
            TextBox8.Text = "";
            TextBox9.Text = "";
            TextBox10.Text = "";
            TextBox11.Text = "";
            TextBox12.Text = "";

            if (ddlCity.Items.Count > 0)
            {
                ddlCity.SelectedIndex = 0;
            }
        }
    
    }
}

