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
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }

        private void passengers_BooksBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.passengers_BooksBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.database2DataSet);

        }

        private void Form7_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'database2DataSet.Passengers_Books' table. You can move, or remove it, as needed.
            this.passengers_BooksTableAdapter.Fill(this.database2DataSet.Passengers_Books);

        }

        private void button2_Click(object sender, EventArgs e)
        {
           
                // Validate if the textbox contains a valid integer
                if (int.TryParse(textBox1.Text.Trim(), out int bookID))
                {
                    try
                    {
                        // Call the search query method in TableAdapter
                        this.passengers_BooksTableAdapter.SearchBid(this.database2DataSet.Passengers_Books, bookID);

                        // Check if data is found
                        if (database2DataSet.Passengers_Books.Rows.Count == 0)
                        {
                            MessageBox.Show("No records found for the entered BookID.", "Search Result",
                                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                            
                        }
                        
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"An error occurred: {ex.Message}", "Error",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Please enter a valid numeric BookID.", "Input Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            


        }

        private void button1_Click(object sender, EventArgs e)
        {

            // Validate input
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Please enter the BookID to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Parse the FlightID
                int bookID = int.Parse(textBox1.Text);

                // Delete the record
                // this.tableAdapterManager.Del
                this.passengers_BooksTableAdapter.DeleteQuery(bookID);
                this.Validate();
                this.passengers_BooksBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.database2DataSet);



                // Confirm success
                MessageBox.Show("Passenger Book deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear text box
                textBox1.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }
    }
}
