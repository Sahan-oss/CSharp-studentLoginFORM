using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Connection string
            String connectionString = @"Data Source=DESKTOP-PBSVFLF\SQLEXPRESS;Initial Catalog=StudentDB;Integrated Security=True";

            // SQL query for inserting student record
            string query = "INSERT INTO Students (StudentID, StudentName, StudentAge) VALUES (@id, @name, @age)";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    // Passing values from textboxes
                    cmd.Parameters.AddWithValue("@id", txtStdID.Text);
                    cmd.Parameters.AddWithValue("@name", txtStdName.Text);
                    cmd.Parameters.AddWithValue("@age", int.Parse(txtStdAge.Text));

                    try
                    {
                        con.Open();
                        int rowsAffected = cmd.ExecuteNonQuery(); // Executes the insert
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Student Added Successfully!");
                        }
                        else
                        {
                            MessageBox.Show("No record inserted. Please try again.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }
    }
}
