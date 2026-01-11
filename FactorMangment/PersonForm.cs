using System;
using System.Windows.Forms;
using FactorMangment.Person;

namespace FactorMangment
{
    public partial class PersonForm : Form
    {
        private PersonService service = new PersonService();
        private int selectedPersonId = 0;

        public PersonForm()
        {
            InitializeComponent();
            LoadTypes();
            LoadData();
        }

        private void LoadTypes()
        {
            cmbType.DisplayMember = "TypeName";
            cmbType.ValueMember = "PersonTypeID";
            cmbType.DataSource = service.GetTypes();
            cmbType.SelectedIndex = -1;
        }

        private void LoadData()
        {
            dgvPerson.DataSource = service.GetAll();
            dgvPerson.Columns["PersonTypeID"].Visible = false;
            dgvPerson.ClearSelection();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required");
                return;
            }

            if (cmbType.SelectedIndex == -1)
            {
                MessageBox.Show("Select person type");
                return;
            }

            PersonModel person = new PersonModel
            {
                Name = txtName.Text.Trim(),
                CNIC = txtCNIC.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                PersonTypeID = Convert.ToInt32(cmbType.SelectedValue)
            };

            try
            {
                if (service.Add(person))
                {
                    MessageBox.Show("Person added");
                    ClearForm();
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedPersonId <= 0)
            {
                MessageBox.Show("Select a person from grid first");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required");
                return;
            }

            if (cmbType.SelectedIndex == -1)
            {
                MessageBox.Show("Select person type");
                return;
            }

            PersonModel person = new PersonModel
            {
                PersonID = selectedPersonId,
                Name = txtName.Text.Trim(),
                CNIC = txtCNIC.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                PersonTypeID = Convert.ToInt32(cmbType.SelectedValue)
            };

            try
            {
                if (service.Update(person))
                {
                    MessageBox.Show("Person updated");
                    ClearForm();
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void dgvPerson_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPerson.Rows[e.RowIndex];
                selectedPersonId = Convert.ToInt32(row.Cells["PersonID"].Value);
                txtName.Text = row.Cells["Name"].Value.ToString();
                txtCNIC.Text = row.Cells["CNIC"].Value?.ToString() ?? "";
                txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
                cmbType.SelectedValue = Convert.ToInt32(row.Cells["PersonTypeID"].Value);
            }
        }

        private void ClearForm()
        {
            selectedPersonId = 0;
            txtName.Clear();
            txtCNIC.Clear();
            txtPhone.Clear();
            cmbType.SelectedIndex = -1;
            dgvPerson.ClearSelection();
        }
    }
}
