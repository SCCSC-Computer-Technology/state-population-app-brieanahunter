/*
 * Brieana Hunter
 * CPT-206 A01H
 * Lab 3
 */
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace B_Hunter_Lab3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            //Resizes form size
            this.Size = new System.Drawing.Size(1058, 640);
;        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            //Closes the program when the exit button is clicked
            this.Close();
        }

        private void sheet1_BindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.sheet1_BindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.statesDbDataSet);

        }

        private void populateDropdown(string connectionString, string query)
        {
            //Populates the dropdown menu using the states column from the database
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    //cbxStates.Items.Clear();

                    while (reader.Read())
                    {
                        cbxStates.Items.Add(reader["State"].ToString());
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'statesDbDataSet._Sheet1_' table. You can move, or remove it, as needed.
            //this.sheet1_TableAdapter.Fill(this.statesDbDataSet._Sheet1_);

            string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\statesDb.mdf;Integrated Security=True";
            string query = "SELECT State FROM Sheet1$";

            populateDropdown(connectionString, query);
        }

        private void btnSeeStats_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\statesDb.mdf;Integrated Security=True";
            string query = "SELECT * FROM Sheet1$ WHERE State = @State";

            if (cbxStates.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a state to continue, if you want to see all state statistics click,\" See All Statistics\"");
                return;
            }
            else
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();

                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@State", cbxStates.SelectedItem.ToString());
                        SqlDataReader reader = cmd.ExecuteReader();

               

                        //Sends the selected state info the new form and opens it
                        if (reader.Read())
                        {
                            StateClassLibrary.State state = new StateClassLibrary.State(
                                reader["State"].ToString(),
                                Convert.ToInt32(reader["Population"]),
                                reader["Capital"].ToString(),
                                reader["State Flag Description"].ToString(),
                                reader["State Flower"].ToString(),
                                reader["State Bird"].ToString(),
                                reader["State Colors"].ToString(),
                                reader["Largest Cities"].ToString(),
                                Convert.ToInt32(reader["Median Income"]),
                                reader["Tech Jobs"].ToString()

                            );

                           

                            StateStats form = new StateStats(state);
                            this.Hide();
                            form.ShowDialog();
                            this.Show();
                        }

                        reader.Close();

                      
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            
            
        }
        //Opens the form that shows all the stats
        private void btnSeeAll_Click(object sender, EventArgs e)
        {
            AllStats form = new AllStats();
            this.Hide();
            form.ShowDialog();
            this.Show();
        }

        private void pbxRestart_Click(object sender, EventArgs e)
        {
            cbxStates.SelectedIndex = -1;
        }
    }
}
