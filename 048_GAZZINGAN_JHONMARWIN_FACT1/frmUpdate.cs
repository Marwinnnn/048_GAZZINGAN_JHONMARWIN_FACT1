using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _048_GAZZINGAN_JHONMARWIN_FACT1
{
    public partial class frmUpdate : Form
    {
        string connSTR = "server = localhost; " +
            "database = dbschool; " +
            "uid = root; " +
            "pwd = pass123;" +
            " port = 3306";
        public frmUpdate(int _id, string _fname, string _lname, string _sex, string _address, int _age)
        {
            InitializeComponent();
            txtID.Text = _id.ToString();
            txtFirst.Text = _fname;
            txtLast.Text = _lname;
            txtAddress.Text = _address;
            txtAge.Text = _age.ToString();
            if (_sex == "Male")
            {
                rbMale.Checked = true;
            }
            else if (_sex == "Female")
            {
                rbFemale.Checked = true;
            }


        }

        private void txtAge_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSR_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirst.Text)|| string.IsNullOrWhiteSpace(txtLast.Text)||
                string.IsNullOrWhiteSpace(txtAddress.Text)|| string.IsNullOrWhiteSpace(txtAge.Text)||
                string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("Please Fill up all the boxes");
                return;
            }
            else
            {
                string sex = "";
                if (rbMale.Checked)
                {
                    sex = "Male";
                }
                else if (rbFemale.Checked)
                {
                    sex = "Female";
                }
                MySqlConnection connection = new MySqlConnection(connSTR);
                string query = $"UPDATE students SET " +
                    $"first_name = '{txtFirst.Text}', " +
                    $"last_name = '{txtLast.Text}', " +
                    $"sex = '{sex}', " +
                    $"address = '{txtAddress.Text}', " +
                    $"age = '{txtAge.Text}' " +
                    $"WHERE student_id = '{txtID.Text}'"; 

                connection.Open();
                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.ExecuteNonQuery();
                connection.Close();
                MessageBox.Show("Updated Successfully");
                this.Close();
            }
        }
    }
}
