using System;
using System.Windows.Forms;
using FactorMangment.Vehicle;

namespace FactorMangment
{
    public partial class VehicleForm : Form
    {
        private VehicleService service = new VehicleService();
        private int selectedVehicleId = 0;

        public VehicleForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            dgvVehicle.DataSource = service.GetAll();
            dgvVehicle.ClearSelection();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            VehicleModel vehicle = new VehicleModel
            {
                VehicleNumber = txtNumber.Text.Trim(),
                VehicleType = txtType.Text.Trim()
            };

            try
            {
                if (service.Add(vehicle))
                {
                    MessageBox.Show("Vehicle added");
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
            if (selectedVehicleId <= 0)
            {
                MessageBox.Show("Select a vehicle from grid first");
                return;
            }

            VehicleModel vehicle = new VehicleModel
            {
                VehicleID = selectedVehicleId,
                VehicleNumber = txtNumber.Text.Trim(),
                VehicleType = txtType.Text.Trim()
            };

            try
            {
                if (service.Update(vehicle))
                {
                    MessageBox.Show("Vehicle updated");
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

        private void dgvVehicle_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvVehicle.Rows[e.RowIndex];
                selectedVehicleId = Convert.ToInt32(row.Cells["VehicleID"].Value);
                txtNumber.Text = row.Cells["VehicleNumber"].Value.ToString();
                txtType.Text = row.Cells["VehicleType"].Value.ToString();
            }
        }

        private void ClearForm()
        {
            selectedVehicleId = 0;
            txtNumber.Clear();
            txtType.Clear();
            dgvVehicle.ClearSelection();
        }
    }
}
