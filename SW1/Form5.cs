using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SW1
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {//ADD
         // Validate input
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text) ||
                string.IsNullOrEmpty(textBox3.Text) || string.IsNullOrEmpty(textBox4.Text))

            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {

                short YearOfManufacture;
                short Capacity = 0;
                int AircraftID = 0;
                string AircraftModel = textBox1.Text; // Get AircraftModel from textBox1
                string Manufacturer = textBox3.Text;  // Get Manufacturer from textBox3

                if (short.TryParse(textBox4.Text, out YearOfManufacture) &&
                    short.TryParse(textBox2.Text, out Capacity) &&
                    int.TryParse(textBox5.Text, out AircraftID)) // Assuming textBox1 contains AircraftID
                {
                    textBox4.Text = YearOfManufacture.ToString();
                }

                // Insert data into the database
                this.aircraftsTableAdapter.InsertAircraft(AircraftID, AircraftModel, Capacity, Manufacturer, YearOfManufacture);
                this.Validate();
                this.aircraftsBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.database2DataSet);
                this.aircraftsTableAdapter.Fill(this.database2DataSet.Aircrafts);

                // Confirm success
                MessageBox.Show("Record inserted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear the text boxes
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();

            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {//DELETE

            // Validate input
            if (string.IsNullOrEmpty(textBox5.Text))
            {
                MessageBox.Show("Please enter the ID to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                int AircraftID = int.Parse(textBox5.Text);

                this.aircraftsTableAdapter.DeleteAircrafts(AircraftID);
                this.Validate();
                this.aircraftsBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.database2DataSet);
                this.aircraftsTableAdapter.Fill(this.database2DataSet.Aircrafts);
                MessageBox.Show("Record deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear the text boxes
                textBox5.Clear();

            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void flightMangmentBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.flightMangmentBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.database2DataSet);

        }

        private void Form5_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'database2DataSet.Aircrafts' table. You can move, or remove it, as needed.
            this.aircraftsTableAdapter.Fill(this.database2DataSet.Aircrafts);
            // TODO: This line of code loads data into the 'database2DataSet.FlightMangment' table. You can move, or remove it, as needed.
            this.flightMangmentTableAdapter.Fill(this.database2DataSet.FlightMangment);

        }

        private void aircraftsDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
