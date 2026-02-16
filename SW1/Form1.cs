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
    public partial class Form1 : Form
    {
        private readonly Dictionary<string, string> predefinedUsers = new Dictionary<string, string>()
{
    { "malak","12345" },
    { "alaa", "98765" },
    { "omar", "102030" },
    { "nada", "405060" }, 
};

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("please enter both username and password.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (predefinedUsers.ContainsKey(txtUsername.Text) && predefinedUsers[txtUsername.Text] == txtPassword.Text)
            {
                Form2 options = new Form2();
                options.Show();
                this.Hide();
            }
            else
            {

                MessageBox.Show("Invalid username or password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}