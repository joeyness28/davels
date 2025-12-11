using davels.models;
using davels.repository;

namespace davels
{
    public partial class Form1 : Form
    {
        private readonly PatientRepository repo;
        public Form1()
        {
            InitializeComponent();
            repo = new PatientRepository();
            LoadPatients();
        }
        private void LoadPatients()
        {
            dataGridView1.DataSource = repo.GetAll();
            // Optional: make column headers nicer
            dataGridView1.Columns["PatientID"].HeaderText = "ID";
            dataGridView1.Columns["ContactNo"].HeaderText = "Contact #";
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtId.Text = row.Cells["PatientID"].Value.ToString();
                txtName.Text = row.Cells["Name"].Value.ToString();
                txtAge.Text = row.Cells["Age"].Value.ToString();
                txtGender.Text = row.Cells["Gender"].Value.ToString();
                txtDiagnosis.Text = row.Cells["Diagnosis"].Value.ToString();
                txtContact.Text = row.Cells["ContactNo"].Value.ToString();
                txtAddress.Text = row.Cells["Address"].Value.ToString();
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var p = new Patient
            {
                Name = txtName.Text,
                Age = int.Parse(txtAge.Text),
                Gender = txtGender.Text,
                Diagnosis = txtDiagnosis.Text,
                ContactNo = txtContact.Text,
                Address = txtAddress.Text
            };

            repo.Add(p);
            LoadPatients();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Select a patient from the table first.");
                return;
            }

            if (!int.TryParse(txtAge.Text, out int age))
            {
                MessageBox.Show("Age must be a valid number.");
                return;
            }

            var p = new Patient
            {
                PatientID = int.Parse(txtId.Text),
                Name = txtName.Text,
                Age = age,
                Gender = txtGender.Text,
                Diagnosis = txtDiagnosis.Text,
                ContactNo = txtContact.Text,
                Address = txtAddress.Text
            };

            repo.Update(p);
            LoadPatients();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            int id = int.Parse(txtId.Text);
            repo.Delete(id);
            LoadPatients();
        }
    }
}
