using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.IO;

namespace QusayOenPr12
{
    public partial class frmREgistration : Form
    {
        public frmREgistration()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void cmbCountry_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is requir!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (!Regex.IsMatch(txtEmail.Text, @"^[^2\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Enter a valid email address!", "Validation Error", MessageBoxButtons.OK,MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters!", "Validtion Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            if (cmbCountry.SelectedItem == null)
            {
                MessageBox.Show("Please select a country!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning) ;
                cmbCountry.Focus();
                return;
            }


            if(lblSelectedColor.Text=="No Color Selected")
            {
                MessageBox.Show("Plese seledt your favorite color!", "validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = txtName.Text;
            string email = txtEmail.Text;
            string password = txtPassword.Text;
            string gender = rdoMale.Checked ? "Male" : rdoFmale.Checked ? "Famale" : "Other";
            string birthdate = dtpBirthdate.Value.ToShortDateString();
            string country = cmbCountry.SelectedItem?.ToString() ?? "Not Selected";
            string color = lblSelectedColor.Text.Replace("Selected Colo: ", "");


            lblResult.Text = $"Name: {name}\nEmail: {email}\nGender:{gender}\n" + $"Birthdate:{birthdate}\nCountry:{country}\nFavorite Color:{color}";


        }

        private void btnPickColor_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                lblSelectedColor.Text = $"Selected:{colorDialog.Color.Name}";
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtName.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";

            rdoMale.Checked = false;
            rdoFmale.Checked = false;
            rdoOther.Checked = false;

            cmbCountry.SelectedIndex = -1;

            dtpBirthdate.Value=DateTime.Now;

            lblSelectedColor.Text = "No Color Selected";

            lblResult.Text = "";
            picStudent.Image = null;

            txtName.Focus();
        }

        private void picStudent_Click(object sender, EventArgs e)
        {

        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Imagr Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                picStudent.Image = Image.FromFile(openFileDialog.FileName);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Piease fill in at least Name and Email deforesaving!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string data=$"{txtName.Text}\n"+ $"{txtEmail.Text}\n" + $"{txtPassword.Text}\n" + $"{(rdoMale.Checked? "Male": rdoFmale.Checked?"Female": "Other")}\n"+ $"{dtpBirthdate.Value.ToShortDateString()}\n" + $"{cmbCountry.SelectedItem?.ToString()}\n" + $"{lblSelectedColor.Text.Replace("Selected Color:", "")}\n" + $"{(picStudent.Image!=null?"student_picture.jpg": "NoImage")}\n";


            File.WriteAllText("student_data.txt", data);

            if (picStudent.Image != null)
            {
                picStudent.Image.Save("student_ picture.jpg");
            }

            MessageBox.Show("Data saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (!File.Exists("student_data.txt"))
            {
                MessageBox.Show("No saved data found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string[] lines = File.ReadAllLines("student_data.txt");

            if (lines.Length < 8)
            {
                MessageBox.Show("saved data is incomppete or corrupted!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtName.Text = lines[0];
            txtEmail.Text = lines[1];
            txtPassword.Text = lines[2];

            if (lines[3] == "Male") rdoMale.Checked = true;
            else if (lines[3] == "Female") rdoFmale.Checked = true;
            else rdoOther.Checked = true;

            dtpBirthdate.Value = DateTime.Parse(lines[4]);
            cmbCountry.SelectedItem = lines[5];
            lblSelectedColor.Text = "Selected Color:"+lines[6];

            if(File.Exists("student_picture.jpg")&& lines[7] == "student_picture.jpg")
            {
                picStudent.Image = Image.FromFile("student_picture.jpg");
            }
            else
            {
                picStudent.Image = null;
            }

            MessageBox.Show("Data loaded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
    }
}
