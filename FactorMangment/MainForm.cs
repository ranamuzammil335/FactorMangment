using System;
using System.Windows.Forms;

namespace FactorMangment
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnPerson_Click(object sender, EventArgs e)
        {
            PersonForm form = new PersonForm();
            form.Show();
        }

        private void btnVehicle_Click(object sender, EventArgs e)
        {
            VehicleForm form = new VehicleForm();
            form.Show();
        }

        private void btnEntry_Click(object sender, EventArgs e)
        {
            EntryForm form = new EntryForm();
            form.Show();
        }
    }
}
