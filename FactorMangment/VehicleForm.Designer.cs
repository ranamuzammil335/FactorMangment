using System.Drawing;
using System.Windows.Forms;

namespace FactorMangment
{
    partial class VehicleForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelHeader;
        private Label lblTitle;
        private Label lblNumber;
        private Label lblType;
        private TextBox txtNumber;
        private TextBox txtType;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnClear;
        private DataGridView dgvVehicle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new Panel();
            this.lblTitle = new Label();
            this.lblNumber = new Label();
            this.lblType = new Label();
            this.txtNumber = new TextBox();
            this.txtType = new TextBox();
            this.btnAdd = new Button();
            this.btnUpdate = new Button();
            this.btnClear = new Button();
            this.dgvVehicle = new DataGridView();

            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVehicle)).BeginInit();
            this.SuspendLayout();

            this.panelHeader.BackColor = Color.FromArgb(0, 150, 136);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Height = 80;
            this.panelHeader.Controls.Add(this.lblTitle);

            this.lblTitle.Text = "VEHICLE MANAGEMENT";
            this.lblTitle.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(220, 20);
            this.lblTitle.AutoSize = true;

            this.lblNumber.Text = "Vehicle Number:";
            this.lblNumber.Location = new Point(50, 120);
            this.lblNumber.AutoSize = true;

            this.lblType.Text = "Vehicle Type:";
            this.lblType.Location = new Point(50, 160);
            this.lblType.AutoSize = true;

            this.txtNumber.Location = new Point(180, 120);
            this.txtNumber.Size = new Size(300, 28);

            this.txtType.Location = new Point(180, 160);
            this.txtType.Size = new Size(300, 28);

            this.btnAdd.Text = "ADD";
            this.btnAdd.BackColor = Color.FromArgb(50, 115, 220);
            this.btnAdd.ForeColor = Color.White;
            this.btnAdd.FlatStyle = FlatStyle.Flat;
            this.btnAdd.Location = new Point(520, 110);
            this.btnAdd.Size = new Size(100, 35);
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnUpdate.Text = "UPDATE";
            this.btnUpdate.BackColor = Color.FromArgb(0, 150, 136);
            this.btnUpdate.ForeColor = Color.White;
            this.btnUpdate.FlatStyle = FlatStyle.Flat;
            this.btnUpdate.Location = new Point(630, 110);
            this.btnUpdate.Size = new Size(100, 35);
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnClear.Text = "CLEAR";
            this.btnClear.BackColor = Color.Gray;
            this.btnClear.ForeColor = Color.White;
            this.btnClear.FlatStyle = FlatStyle.Flat;
            this.btnClear.Location = new Point(520, 155);
            this.btnClear.Size = new Size(100, 35);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            this.dgvVehicle.Location = new Point(50, 220);
            this.dgvVehicle.Size = new Size(700, 400);
            this.dgvVehicle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvVehicle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVehicle.ReadOnly = true;
            this.dgvVehicle.CellClick += new DataGridViewCellEventHandler(this.dgvVehicle_CellClick);

            this.ClientSize = new Size(800, 680);
            this.BackColor = Color.White;
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.lblNumber);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.txtNumber);
            this.Controls.Add(this.txtType);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.dgvVehicle);
            this.Text = "Vehicle Management";
            this.StartPosition = FormStartPosition.CenterScreen;

            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVehicle)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
