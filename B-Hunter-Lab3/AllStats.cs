/*
 * Brieana Hunter
 * CPT-206 A01H
 * Lab 3
 */

using System;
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
    public partial class AllStats : Form
    {
        public AllStats()
        {
            InitializeComponent();
            //Resizes window
            this.Size = new System.Drawing.Size(1058, 640);
        }

        private void sheet1_BindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.sheet1_BindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.statesDbDataSet);

        }

        private void AllStats_Load(object sender, EventArgs e)
        {
            
            // TODO: This line of code loads data into the 'statesDbDataSet._Sheet1_' table. You can move, or remove it, as needed.
            this.sheet1_TableAdapter.Fill(this.statesDbDataSet._Sheet1_);
            
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            //This closes all forms
            Application.Exit();
        }

        private void pbxHome_Click(object sender, EventArgs e)
        {
            //This goes back to the orginal form
            this.Close();
        }

        private void pbxRestart_Click(object sender, EventArgs e)
        {
            //shows all columns and shows then by the name a-z
            sheet1_DataGridView.Columns["dataGridViewTextBoxColumn1"].Visible = true;
            sheet1_DataGridView.Columns["dataGridViewTextBoxColumn2"].Visible = true;
            sheet1_DataGridView.Columns["dataGridViewTextBoxColumn3"].Visible = true;
            sheet1_DataGridView.Columns["dataGridViewTextBoxColumn4"].Visible = true;
            sheet1_DataGridView.Columns["dataGridViewTextBoxColumn5"].Visible = true;
            sheet1_DataGridView.Columns["dataGridViewTextBoxColumn6"].Visible = true;
            sheet1_DataGridView.Columns["dataGridViewTextBoxColumn7"].Visible = true;
            sheet1_DataGridView.Columns["dataGridViewTextBoxColumn8"].Visible = true;
            sheet1_DataGridView.Columns["dataGridViewTextBoxColumn9"].Visible = true;
            sheet1_DataGridView.Columns["dataGridViewTextBoxColumn10"].Visible = true;

            sheet1_BindingSource.Sort = "State ASC";
            txtSearch.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (cbxFilter.SelectedIndex == -1)
            {
                //if the user doesn't select and item from the dropdown they will get an error
                MessageBox.Show("Please select a criteria to filter by");
                return;
            }
            else if (cbxFilter.SelectedIndex == 0)
            {
                //Shows only the state and capital column when filtered
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn1"].Visible = true;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn2"].Visible = true;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn3"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn4"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn5"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn6"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn7"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn8"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn9"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn10"].Visible = false;

            }
            else if (cbxFilter.SelectedIndex == 1)
            {
                //Shows only the state and population column when filtered
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn1"].Visible = true;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn2"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn3"].Visible = true;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn4"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn5"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn6"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn7"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn8"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn9"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn10"].Visible = false;
            }
            else if (cbxFilter.SelectedIndex == 2)
            {
                //Shows only the state and state flag description column when filtered
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn1"].Visible = true;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn2"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn3"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn4"].Visible = true;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn5"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn6"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn7"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn8"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn9"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn10"].Visible = false;
            }
            else if (cbxFilter.SelectedIndex == 3)
            {
                //Shows only the state and state flower column when filtered
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn1"].Visible = true;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn2"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn3"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn4"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn5"].Visible = true;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn6"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn7"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn8"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn9"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn10"].Visible = false;
            }
            else if (cbxFilter.SelectedIndex == 4)
            {
                //Shows only the state and state birds column when filtered
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn1"].Visible = true;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn2"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn3"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn4"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn5"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn6"].Visible = true;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn7"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn8"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn9"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn10"].Visible = false;
            }
            else if (cbxFilter.SelectedIndex == 5)
            {
                //Shows only the state and state colors column when filtered
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn1"].Visible = true;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn2"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn3"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn4"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn5"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn6"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn7"].Visible = true;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn8"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn9"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn10"].Visible = false;
            }
            else if (cbxFilter.SelectedIndex == 6)
            {
                //Shows only the state and largest cities column when filtered
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn1"].Visible = true;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn2"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn3"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn4"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn5"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn6"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn7"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn8"].Visible = true;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn9"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn10"].Visible = false;
            }
            else if (cbxFilter.SelectedIndex == 7)
            {
                //Shows only the state and income column when filtered
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn1"].Visible = true;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn2"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn3"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn4"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn5"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn6"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn7"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn8"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn9"].Visible = true;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn10"].Visible = false;
            }
            else
            {
                //Shows only the state and tech jobs column when filtered
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn1"].Visible = true;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn2"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn3"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn4"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn5"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn6"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn7"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn8"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn9"].Visible = false;
                sheet1_DataGridView.Columns["dataGridViewTextBoxColumn10"].Visible = true;
            }
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            if (cbxSort.SelectedIndex == -1)
            {
                //if the user doesn't select and item from the dropdown they will get an error
                MessageBox.Show("Please select a criteria to sort by");
            }
            else if (cbxSort.SelectedIndex == 0)
            {
                //Sorts table by the states in ascending order
                sheet1_BindingSource.Sort = "State ASC";
            }
            else if (cbxSort.SelectedIndex == 1)
            {
                //Sorts table by the states in descending order
                sheet1_BindingSource.Sort = "State DESC"; ;
            }
            else if (cbxSort.SelectedIndex == 2)
            {
                //Sorts table by the capitals in ascending order
                sheet1_BindingSource.Sort = "Capital ASC";
            }
            else if (cbxSort.SelectedIndex == 3)
            {
                //Sorts table by the capitals in descending order
                sheet1_BindingSource.Sort = "Capital DESC";
            }
            else if (cbxSort.SelectedIndex == 4)
            {
                //Sorts table by the population in ascending order
                sheet1_BindingSource.Sort = "Population ASC";
            }
            else if (cbxSort.SelectedIndex == 5)
            {
                //Sorts table by the population in descending order
                sheet1_BindingSource.Sort = "Population DESC";
            }
            else if (cbxSort.SelectedIndex == 6)
            {
                //Sorts table by the income in ascending order
                sheet1_BindingSource.Sort = "Income ASC";
            }
            else if (cbxSort.SelectedIndex == 7)
            {
                //Sorts table by the income in descending order
                sheet1_BindingSource.Sort = "Income DESC";
            }
            else if (cbxSort.SelectedIndex == 8)
            {
                //Sorts table by the tech jobs in ascending order
                sheet1_BindingSource.Sort = "Tech Jobs ASC";
            }
            else
            {
                //Sorts table by the tech jobs in descending order
                sheet1_BindingSource.Sort = "Tech Jobs DESC";
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            //Shows only the row of the state that the user searched
            sheet1_BindingSource.Filter =
            $"State LIKE '%{txtSearch.Text.Replace("'", "''")}%'";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            //Shows only the row of the state that the user searched
            sheet1_BindingSource.Filter =
            $"State LIKE '%{txtSearch.Text.Replace("'", "''")}%'";
        }

        private void sheet1_BindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            this.Validate();
            this.sheet1_BindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.statesDbDataSet);

        }
    }
}
