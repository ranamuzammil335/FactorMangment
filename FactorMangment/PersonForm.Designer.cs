using System.Drawing;
using System.Windows.Forms;

namespace FactorMangment
{
    partial class PersonForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelHeader;
        private Label lblTitle;
        private Label lblName;
        private Label lblCNIC;
        private Label lblPhone;
        private Label lblType;
        private TextBox txtName;
        private TextBox txtCNIC;
        private TextBox txtPhone;
        private ComboBox cmbType;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnClear;
        private DataGridView dgvPerson;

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
            this.lblName = new Label();
            this.lblCNIC = new Label();
            this.lblPhone = new Label();
            this.lblType = new Label();
            this.txtName = new TextBox();
            this.txtCNIC = new TextBox();
            this.txtPhone = new TextBox();
            this.cmbType = new ComboBox();
            this.btnAdd = new Button();
            this.btnUpdate = new Button();
            this.btnClear = new Button();
            this.dgvPerson = new DataGridView();

            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPerson)).BeginInit();
            this.SuspendLayout();

            this.panelHeader.BackColor = Color.FromArgb(220, 50, 50);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Height = 70;
            this.panelHeader.Controls.Add(this.lblTitle);

            this.lblTitle.Text = "PERSON MANAGEMENT";
            this.lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(250, 18);
            this.lblTitle.AutoSize = true;

            this.lblName.Text = "Name:";
            this.lblName.Location = new Point(50, 100);
            this.lblName.AutoSize = true;

            this.lblCNIC.Text = "CNIC:";
            this.lblCNIC.Location = new Point(50, 140);
            this.lblCNIC.AutoSize = true;

            this.lblPhone.Text = "Phone:";
            this.lblPhone.Location = new Point(50, 180);
            this.lblPhone.AutoSize = true;

            this.lblType.Text = "Type:";
            this.lblType.Location = new Point(50, 220);
            this.lblType.AutoSize = true;

            this.txtName.Location = new Point(150, 100);
            this.txtName.Size = new Size(250, 28);

            this.txtCNIC.Location = new Point(150, 140);
            this.txtCNIC.Size = new Size(250, 28);

            this.txtPhone.Location = new Point(150, 180);
            this.txtPhone.Size = new Size(250, 28);

            this.cmbType.Location = new Point(150, 220);
            this.cmbType.Size = new Size(250, 28);
            this.cmbType.DropDownStyle = ComboBoxStyle.DropDownList;

            this.btnAdd.Text = "ADD";
            this.btnAdd.BackColor = Color.FromArgb(50, 115, 220);
            this.btnAdd.ForeColor = Color.White;
            this.btnAdd.FlatStyle = FlatStyle.Flat;
            this.btnAdd.Location = new Point(450, 100);
            this.btnAdd.Size = new Size(100, 35);
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnUpdate.Text = "UPDATE";
            this.btnUpdate.BackColor = Color.FromArgb(0, 150, 136);
            this.btnUpdate.ForeColor = Color.White;
            this.btnUpdate.FlatStyle = FlatStyle.Flat;
            this.btnUpdate.Location = new Point(560, 100);
            this.btnUpdate.Size = new Size(100, 35);
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnClear.Text = "CLEAR";
            this.btnClear.BackColor = Color.Gray;
            this.btnClear.ForeColor = Color.White;
            this.btnClear.FlatStyle = FlatStyle.Flat;
            this.btnClear.Location = new Point(450, 150);
            this.btnClear.Size = new Size(100, 35);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            this.dgvPerson.Location = new Point(50, 270);
            this.dgvPerson.Size = new Size(700, 300);
            this.dgvPerson.ReadOnly = true;
            this.dgvPerson.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvPerson.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPerson.CellClick += new DataGridViewCellEventHandler(this.dgvPerson_CellClick);

            this.ClientSize = new Size(800, 600);
            this.BackColor = Color.White;
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblCNIC);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.txtCNIC);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.cmbType);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.dgvPerson);
            this.Text = "Person Management";
            this.StartPosition = FormStartPosition.CenterScreen;

            this.panelHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPerson)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
