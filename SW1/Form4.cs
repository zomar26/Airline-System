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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'database2DataSet.FlightMangment' table. You can move, or remove it, as needed.
            this.flightMangmentTableAdapter.Fill(this.database2DataSet.FlightMangment);

        }

        private void flightMangmentBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.flightMangmentBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.database2DataSet);

        }

        private void button1_Click(object sender, EventArgs e)
        {//ADD
            if (string.IsNullOrEmpty(textBox1.Text) ||
                string.IsNullOrEmpty(textBox2.Text) ||
                string.IsNullOrEmpty(textBox3.Text) ||
                string.IsNullOrEmpty(textBox4.Text) ||
                string.IsNullOrEmpty(textBox5.Text) ||
                string.IsNullOrEmpty(textBox6.Text) ||
                string.IsNullOrEmpty(textBox7.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {

                int flightID = int.Parse(textBox1.Text);
                int flightNumber = int.Parse(textBox2.Text);  
                DateTime departureTime = DateTime.Parse(textBox3.Text);
                DateTime arrivalTime = DateTime.Parse(textBox4.Text);
                string flightStatus = textBox5.Text;
                string departureAirport = textBox6.Text;
                string arrivalAirport = textBox7.Text;

                // Insert data into the database
               
                this.flightMangmentTableAdapter.InsertFlieght(flightID,flightNumber, departureTime,arrivalTime,flightStatus, departureAirport,arrivalAirport);
                this.Validate();
                this.flightMangmentBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.database2DataSet);
                this.flightMangmentTableAdapter.Fill(this.database2DataSet.FlightMangment);

                // Confirm success
                MessageBox.Show("Flight record inserted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear the text boxes
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                textBox5.Clear();
                textBox6.Clear();   
                textBox7.Clear();   

            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {//search

         
                // Get the search term from the text box and trim whitespace
                string searchTerm = textBox8.Text.Trim();

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    try
                    {
                        // Create a DataView to filter the FlightMangment DataTable
                        DataView dv = new DataView(database2DataSet.FlightMangment);

                        // Construct the filter expression for multiple fields
                        string filterExpression = $"CONVERT(FlightID, 'System.String') LIKE '%{searchTerm}%' OR " +
                                                  $"CONVERT(FlightNumber, 'System.String') LIKE '%{searchTerm}%' OR " +
                                                  $"FlightStatus LIKE '%{searchTerm}%' OR " +
                                                  $"DepartureAirport LIKE '%{searchTerm}%' OR " +
                                                  $"ArrivalAirport LIKE '%{searchTerm}%'";

                        // Apply the filter to the DataView
                        dv.RowFilter = filterExpression;

                        // Bind the filtered DataView to the BindingSource
                        flightMangmentBindingSource.DataSource = dv;

                        // Notify the user if no records match the search criteria
                        if (dv.Count == 0)
                        {
                            MessageBox.Show("No matching records found.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Display any errors that occur during the filtering process
                        MessageBox.Show($"An error occurred while searching: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // If search term is empty, display all records
                    flightMangmentBindingSource.DataSource = database2DataSet.FlightMangment;
                }
            }


        

        private void button3_Click(object sender, EventArgs e)
        {//DELETE

 
                // Validate input
                if (string.IsNullOrEmpty(textBox1.Text))
                {
                    MessageBox.Show("Please enter the FlightID to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                try
                {
                    // Parse the FlightID
                    int flightID = int.Parse(textBox1.Text);

                // Delete the record
                this.flightMangmentTableAdapter.DeleteQuery(flightID);
                this.Validate();
                this.flightMangmentBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.database2DataSet);
                this.flightMangmentTableAdapter.Fill(this.database2DataSet.FlightMangment);


                // Confirm success
                MessageBox.Show("Flight record deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                 // Clear text box
                 textBox1.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void flightMangmentDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void flightMangmentBindingNavigator_RefreshItems(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void flightMangmentDataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
