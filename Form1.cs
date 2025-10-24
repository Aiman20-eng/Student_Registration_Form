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
using System.IO;


namespace StudentRegistrationForm
{
    public partial class frmRegistration : Form
    {
        public frmRegistration()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbCountry.Items.Add("Yemen");
            cmbCountry.Items.Add("Egypt");
            cmbCountry.Items.Add("Oman");
            cmbCountry.Items.Add("Qatar");
            cmbCountry.Items.Add("Palestine");
            cmbCountry.Items.Add("Syria");
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            string email = txtEmail.Text;
            string password = txtPassword.Text;
            string gender = rdoMale.Checked ? "Male" : rdoFemale.Checked ? "Female" : "Other";
            string birthdate = dtpBirthdate.Value.ToShortDateString();
            string country = cmbCountry.SelectedItem?.ToString() ?? "Not Selected";
            string color = lblSelectedColor.Text.Replace("Selected Color: ", "");

            lblResult.Text = $"Name: {name}\nEmail: {email}\nGender: {gender}\n" +
                             $"Birthdate: {birthdate}\nCountry: {country}\nFavorite Color: {color}";
        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

 
         private void btnSubmit_Click_1(object sender, EventArgs e)
        {

             if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            // if (!Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            //{
            //    MessageBox.Show("Enter a valid email address!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    txtEmail.Focus();
            //    return;
            //}

             if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

             if (!rdoMale.Checked && !rdoFemale.Checked && !rdoOther.Checked)
            {
                MessageBox.Show("Please select a gender!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

             if (cmbCountry.SelectedItem == null)
            {
                MessageBox.Show("Please select a country!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCountry.Focus();
                return;
            }

             if (lblSelectedColor.Text == "No Color Selected")
            {
                MessageBox.Show("Please select your favorite color!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

             string name = txtName.Text;
            string email = txtEmail.Text;
            string password = txtPassword.Text;
            string gender = rdoMale.Checked ? "Male" : rdoFemale.Checked ? "Female" : "Other";
            string birthdate = dtpBirthdate.Value.ToShortDateString();
            string country = cmbCountry.SelectedItem.ToString();
            string color = lblSelectedColor.Text.Replace("Selected Color: ", "");

             lblResult.Text = $"Name: {name}\nEmail: {email}\nGender: {gender}\n" +
                             $"Birthdate: {birthdate}\nCountry: {country}\nFavorite Color: {color}";
        }

    

        private void btnPickColor_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                lblSelectedColor.Text = $"Selected Color: {colorDialog.Color.Name}";
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
             txtName.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";

             rdoMale.Checked = false;
            rdoFemale.Checked = false;
            rdoOther.Checked = false;

             cmbCountry.SelectedIndex = -1;

             dtpBirthdate.Value = DateTime.Now;

             lblSelectedColor.Text = "No Color Selected";

             lblResult.Text = "";

             picStudent.Image = null;

             txtName.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
             if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Please fill in at least Name and Email before saving!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

             string data = $"{txtName.Text}\n" +                         // Name
                          $"{txtEmail.Text}\n" +                        // Email
                          $"{txtPassword.Text}\n" +                     // Password
                          $"{(rdoMale.Checked ? "Male" : rdoFemale.Checked ? "Female" : "Other")}\n" + // Gender
                          $"{dtpBirthdate.Value.ToShortDateString()}\n" + // Birthdate
                          $"{cmbCountry.SelectedItem?.ToString()}\n" +   // Country
                          $"{lblSelectedColor.Text.Replace("Selected Color: ", "")}\n" + // Favorite Color
                          $"{(picStudent.Image != null ? "student_picture.jpg" : "NoImage")}\n"; // Image Path

             File.WriteAllText("student_data.txt", data);

             if (picStudent.Image != null)
            {
                picStudent.Image.Save("student_picture.jpg"); // حفظ الصورة محليًا
            }

            MessageBox.Show("Data saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void btnUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                picStudent.Image = Image.FromFile(openFileDialog.FileName);
            }
        }


    }
}

