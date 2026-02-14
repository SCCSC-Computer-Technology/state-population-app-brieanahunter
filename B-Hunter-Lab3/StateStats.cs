/*
 * Brieana Hunter
 * CPT-206 A01H
 * Lab 3
 */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StateClassLibrary;

namespace B_Hunter_Lab3
{
    public partial class StateStats : Form
    {
        public StateStats(State selectedState)
        {
            InitializeComponent();
            //Resizes form size
            this.Size = new System.Drawing.Size(1058, 640);

            //Fills in the data using class library
            lblHeading.Text = selectedState.Name;
            txtCapital.Text = selectedState.Capital;
            txtPop.Text = selectedState.Population.ToString();
            txtIncome.Text = "$" + selectedState.Income.ToString();
            txtCities.Text = selectedState.Cities;
            txtFlag.Text = selectedState.Flag;
            txtJob.Text = selectedState.Jobs + "%";
            txtFlower.Text = selectedState.Flower;
            txtColors.Text = selectedState.Colors;
            txtBird.Text = selectedState.Bird;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            //Closes the form
            this.Close();
        }

        private void pbxHome_Click(object sender, EventArgs e)
        {
            //Goes back to the homescreen
            this.Close();
        }

        private void pbxRestart_Click(object sender, EventArgs e)
        {
            //Goes back to the homescreen and resets it
            this.Close();
        
        }
    }
}
