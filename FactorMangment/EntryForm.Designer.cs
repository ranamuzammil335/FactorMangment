using System.Drawing;
using System.Windows.Forms;

namespace FactorMangment
{
    partial class EntryForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblPerson;
        private Label lblVehicle;
        private Label lblGate;
        private Label lblGuard;
        private Label lblPurpose;
        private ComboBox cmbPerson;
        private ComboBox cmbVehicle;
        private ComboBox cmbGate;
        private ComboBox cmbGuard;
        private TextBox txtPurpose;
        private Button btnEntry;
        private Button btnExit;
        private Button btnClear;
        private DataGridView dgvEntry;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.lblPerson = new Label();
            this.lblVehicle = new Label();
            this.lblGate = new Label();
            this.lblGuard = new Label();
            this.lblPurpose = new Label();
            this.cmbPerson = new ComboBox();
            this.cmbVehicle = new ComboBox();
            this.cmbGate = new ComboBox();
            this.cmbGuard = new ComboBox();
            this.txtPurpose = new TextBox();
            this.btnEntry = new Button();
            this.btnExit = new Button();
            this.btnClear = new Button();
            this.dgvEntry = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.dgvEntry)).BeginInit();
            this.SuspendLayout();

            this.lblTitle.Text = "GATE ENTRY MANAGEMENT";
            this.lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(50, 115, 220);
            this.lblTitle.Location = new Point(250, 15);
            this.lblTitle.AutoSize = true;

            this.lblPerson.Text = "Person:";
            this.lblPerson.Location = new Point(50, 70);
            this.lblPerson.AutoSize = true;

            this.lblVehicle.Text = "Vehicle (Optional):";
            this.lblVehicle.Location = new Point(270, 70);
            this.lblVehicle.AutoSize = true;

            this.lblGate.Text = "Gate:";
            this.lblGate.Location = new Point(490, 70);
            this.lblGate.AutoSize = true;

            this.lblGuard.Text = "Guard:";
            this.lblGuard.Location = new Point(50, 130);
            this.lblGuard.AutoSize = true;

            this.lblPurpose.Text = "Purpose:";
            this.lblPurpose.Location = new Point(270, 130);
            this.lblPurpose.AutoSize = true;

            this.cmbPerson.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbPerson.Location = new Point(50, 90);
            this.cmbPerson.Size = new Size(200, 25);

            this.cmbVehicle.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbVehicle.Location = new Point(270, 90);
            this.cmbVehicle.Size = new Size(200, 25);

            this.cmbGate.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbGate.Location = new Point(490, 90);
            this.cmbGate.Size = new Size(200, 25);

            this.cmbGuard.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbGuard.Location = new Point(50, 150);
            this.cmbGuard.Size = new Size(200, 25);

            this.txtPurpose.Location = new Point(270, 150);
            this.txtPurpose.Size = new Size(420, 25);

            this.btnEntry.Text = "ENTRY";
            this.btnEntry.BackColor = Color.RoyalBlue;
            this.btnEntry.ForeColor = Color.White;
            this.btnEntry.FlatStyle = FlatStyle.Flat;
            this.btnEntry.Location = new Point(100, 200);
            this.btnEntry.Size = new Size(130, 40);
            this.btnEntry.Click += new System.EventHandler(this.btnEntry_Click);

            this.btnExit.Text = "EXIT";
            this.btnExit.BackColor = Color.Firebrick;
            this.btnExit.ForeColor = Color.White;
            this.btnExit.FlatStyle = FlatStyle.Flat;
            this.btnExit.Location = new Point(300, 200);
            this.btnExit.Size = new Size(130, 40);
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

            this.btnClear.Text = "CLEAR";
            this.btnClear.BackColor = Color.DarkCyan;
            this.btnClear.ForeColor = Color.White;
            this.btnClear.FlatStyle = FlatStyle.Flat;
            this.btnClear.Location = new Point(500, 200);
            this.btnClear.Size = new Size(130, 40);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            this.dgvEntry.Location = new Point(50, 260);
            this.dgvEntry.Size = new Size(700, 280);
            this.dgvEntry.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvEntry.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEntry.ReadOnly = true;

            this.ClientSize = new Size(800, 560);
            this.BackColor = Color.White;
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblPerson);
            this.Controls.Add(this.lblVehicle);
            this.Controls.Add(this.lblGate);
            this.Controls.Add(this.lblGuard);
            this.Controls.Add(this.lblPurpose);
            this.Controls.Add(this.cmbPerson);
            this.Controls.Add(this.cmbVehicle);
            this.Controls.Add(this.cmbGate);
            this.Controls.Add(this.cmbGuard);
            this.Controls.Add(this.txtPurpose);
            this.Controls.Add(this.btnEntry);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.dgvEntry);
            this.Text = "Gate Entry Management";
            this.StartPosition = FormStartPosition.CenterScreen;

            ((System.ComponentModel.ISupportInitialize)(this.dgvEntry)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
