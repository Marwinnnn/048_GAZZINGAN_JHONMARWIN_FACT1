using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data;
using MySql.Data.MySqlClient;

namespace _048_GAZZINGAN_JHONMARWIN_FACT1
{
    public partial class frmHome : Form
    {
        string connSTR = "server = localhost; database = dbschool; " +
                         "uid = root; pwd = pass123; port = 3306;";
        public frmHome()
        {
            InitializeComponent();
        }

        private void frmHome_Load(object sender, EventArgs e)
        {
            MySqlConnection connection = new MySqlConnection(connSTR);
            string query = "SELECT student_id AS 'ID', first_name AS 'FIRST NAME', last_name AS 'LAST NAME'," +
                " sex AS 'SEX', address AS 'ADDRESS', age AS 'AGE'" +
                " FROM students";

            connection.Open();
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
            DataTable table = new DataTable();
            adapter.Fill(table);
            dgvstudents.DataSource = table;
            connection.Close();
            dgvstudents.Columns["ID"].Visible = false;

        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            MySqlConnection connection = new MySqlConnection(connSTR);
            string query = "SELECT student_id AS 'ID', first_name AS 'FIRST NAME', last_name AS 'LAST NAME'," +
                " sex AS 'SEX', address AS 'ADDRESS', age AS 'AGE'" +
                " FROM students";

            connection.Open();
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
            DataTable table = new DataTable();
            adapter.Fill(table);
            dgvstudents.DataSource = table;
            connection.Close();
            dgvstudents.Columns["ID"].Visible = false;
        }

        private void btnSR_Click(object sender, EventArgs e)
        {
            if (!rbMale.Checked && !rbFemale.Checked)
            {
                MessageBox.Show("Please Fill all the informations");
            }
            if (rbMale.Checked)
            {
                string sex = "Male";
                if (string.IsNullOrWhiteSpace(txtFname.Text) || string.IsNullOrWhiteSpace(txtLname.Text) ||
                    string.IsNullOrWhiteSpace(txtAddress.Text) || string.IsNullOrWhiteSpace(txtAge.Text))
                {
                    MessageBox.Show("Please Complete All fields");
                    return;
                }
                if (!int.TryParse(txtAge.Text, out int number))
                {
                    MessageBox.Show("Please Enter A number for the Age");
                    return;
                }

                else
                {
                    MySqlConnection connection = new MySqlConnection(connSTR);
                    string query = "INSERT INTO students (first_name, last_name, sex, address, age) " +
                        "VALUES (@fname, @lname, @sex, @address, @age)";

                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@fname", txtFname.Text);
                    cmd.Parameters.AddWithValue("@lname", txtLname.Text);
                    cmd.Parameters.AddWithValue("@sex", sex);
                    cmd.Parameters.AddWithValue("@address", txtAddress);
                    cmd.Parameters.AddWithValue("@age", txtAge.Text);
                    cmd.ExecuteNonQuery();
                    connection.Close();
                    MessageBox.Show("Record added successfully!");

                }
            }
            if (rbFemale.Checked)
            {
                string sex = "Female";
                if (string.IsNullOrWhiteSpace(txtFname.Text) || string.IsNullOrWhiteSpace(txtLname.Text) ||
                    string.IsNullOrWhiteSpace(txtAddress.Text) || string.IsNullOrWhiteSpace(txtAge.Text))
                {
                    MessageBox.Show("Please Complete All fields");
                    return;
                }
                if (!int.TryParse(txtAge.Text, out int number))
                {
                    MessageBox.Show("Please Enter A number for the Age");
                    return;
                }
                else
                {
                    MySqlConnection connection = new MySqlConnection(connSTR);
                    string query = "INSERT INTO students (first_name, last_name, sex, address, age) " +
                        "VALUES (@fname, @lname, @sex, @address, @age)";

                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@fname", txtFname.Text);
                    cmd.Parameters.AddWithValue("@lname", txtLname.Text);
                    cmd.Parameters.AddWithValue("@sex", sex);
                    cmd.Parameters.AddWithValue("@address", txtAddress.Text);
                    cmd.Parameters.AddWithValue("@age", txtAge.Text);
                    cmd.ExecuteNonQuery();
                    connection.Close();
                    MessageBox.Show("Record added successfully!");

                }
            }
        }

        private void btnVRU_Click(object sender, EventArgs e)
        {
            int ID = int.Parse(dgvstudents.SelectedRows[0].Cells["ID"].Value.ToString());
            string fname = dgvstudents.SelectedRows[0].Cells["FIRST NAME"].Value.ToString();
            string lname = dgvstudents.SelectedRows[0].Cells["LAST NAME"].Value.ToString();
            string sex = dgvstudents.SelectedRows[0].Cells["SEX"].Value.ToString();
            string address = dgvstudents.SelectedRows[0].Cells["ADDRESS"].Value.ToString();
            int age = int.Parse(dgvstudents.SelectedRows[0].Cells["AGE"].Value.ToString());

            frmUpdate update = new frmUpdate(ID, fname, lname, sex, address, age);
            update.ShowDialog();

        }
    }
}
