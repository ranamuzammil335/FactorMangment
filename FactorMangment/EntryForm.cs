using System;
using System.Windows.Forms;
using FactorMangment.Entryrecord;
using FactorMangment.Person;
using FactorMangment.Vehicle;
using FactorMangment.Gate;
using FactorMangment.Guard;

namespace FactorMangment
{
    public partial class EntryForm : Form
    {
        private EntryService entryService = new EntryService();
        private PersonService personService = new PersonService();
        private VehicleService vehicleService = new VehicleService();
        private GateService gateService = new GateService();
        private GuardService guardService = new GuardService();

        public EntryForm()
        {
            InitializeComponent();
            LoadDropdowns();
            LoadData();
        }

        private void LoadDropdowns()
        {
            cmbPerson.DisplayMember = "Name";
            cmbPerson.ValueMember = "PersonID";
            cmbPerson.DataSource = personService.GetAll();
            cmbPerson.SelectedIndex = -1;

            cmbVehicle.DisplayMember = "VehicleNumber";
            cmbVehicle.ValueMember = "VehicleID";
            cmbVehicle.DataSource = vehicleService.GetAll();
            cmbVehicle.SelectedIndex = -1;

            cmbGate.DisplayMember = "GateName";
            cmbGate.ValueMember = "GateID";
            cmbGate.DataSource = gateService.GetAll();
            cmbGate.SelectedIndex = -1;

            cmbGuard.DisplayMember = "GuardName";
            cmbGuard.ValueMember = "GuardID";
            cmbGuard.DataSource = guardService.GetAll();
            cmbGuard.SelectedIndex = -1;
        }

        private void LoadData()
        {
            dgvEntry.DataSource = entryService.GetAll();
            dgvEntry.ClearSelection();
        }

        private void btnEntry_Click(object sender, EventArgs e)
        {
            if (cmbPerson.SelectedIndex == -1)
            {
                MessageBox.Show("Select person");
                return;
            }

            if (cmbGate.SelectedIndex == -1)
            {
                MessageBox.Show("Select gate");
                return;
            }

            if (cmbGuard.SelectedIndex == -1)
            {
                MessageBox.Show("Select guard");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPurpose.Text))
            {
                MessageBox.Show("Enter purpose");
                return;
            }

            try
            {
                int personId = Convert.ToInt32(cmbPerson.SelectedValue);
                int gateId = Convert.ToInt32(cmbGate.SelectedValue);
                int guardId = Convert.ToInt32(cmbGuard.SelectedValue);
                
                int? vehicleId = null;
                if (cmbVehicle.SelectedIndex != -1)
                    vehicleId = Convert.ToInt32(cmbVehicle.SelectedValue);

                if (entryService.Add(personId, vehicleId, gateId, guardId, txtPurpose.Text.Trim()))
                {
                    MessageBox.Show("Entry recorded");
                    ClearForm();
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (dgvEntry.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a row first");
                return;
            }

            int entryId = Convert.ToInt32(dgvEntry.SelectedRows[0].Cells["EntryID"].Value);
            
            if (entryService.MarkExit(entryId))
            {
                MessageBox.Show("Exit marked");
                LoadData();
            }
            else
            {
                MessageBox.Show("Already exited");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            cmbPerson.SelectedIndex = -1;
            cmbVehicle.SelectedIndex = -1;
            cmbGate.SelectedIndex = -1;
            cmbGuard.SelectedIndex = -1;
            txtPurpose.Clear();
            dgvEntry.ClearSelection();
        }
    }
}
