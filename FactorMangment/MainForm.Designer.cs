using System.Drawing;
using System.Windows.Forms;

namespace FactorMangment
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelHeader;
        private Label lblTitle;
        private Button btnEntry;
        private Button btnVehicle;
        private Button btnPerson;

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
            this.btnEntry = new Button();
            this.btnVehicle = new Button();
            this.btnPerson = new Button();

            this.panelHeader.SuspendLayout();
            this.SuspendLayout();

            this.panelHeader.BackColor = Color.FromArgb(50, 115, 220);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Height = 100;

            this.lblTitle.Text = "FACTORY GATE SYSTEM";
            this.lblTitle.Font = new Font("Segoe UI", 28, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(120, 25);

            this.btnEntry.Text = "GATE ENTRY";
            this.btnEntry.BackColor = Color.FromArgb(50, 115, 220);
            this.btnEntry.ForeColor = Color.White;
            this.btnEntry.FlatStyle = FlatStyle.Flat;
            this.btnEntry.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            this.btnEntry.Location = new Point(50, 180);
            this.btnEntry.Size = new Size(250, 120);
            this.btnEntry.Click += new System.EventHandler(this.btnEntry_Click);

            this.btnVehicle.Text = "VEHICLE";
            this.btnVehicle.BackColor = Color.FromArgb(0, 150, 136);
            this.btnVehicle.ForeColor = Color.White;
            this.btnVehicle.FlatStyle = FlatStyle.Flat;
            this.btnVehicle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            this.btnVehicle.Location = new Point(350, 180);
            this.btnVehicle.Size = new Size(250, 120);
            this.btnVehicle.Click += new System.EventHandler(this.btnVehicle_Click);

            this.btnPerson.Text = "PERSON";
            this.btnPerson.BackColor = Color.FromArgb(220, 50, 50);
            this.btnPerson.ForeColor = Color.White;
            this.btnPerson.FlatStyle = FlatStyle.Flat;
            this.btnPerson.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            this.btnPerson.Location = new Point(200, 320);
            this.btnPerson.Size = new Size(250, 120);
            this.btnPerson.Click += new System.EventHandler(this.btnPerson_Click);

            this.ClientSize = new Size(650, 500);
            this.BackColor = Color.White;
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.btnEntry);
            this.Controls.Add(this.btnVehicle);
            this.Controls.Add(this.btnPerson);
            this.Text = "Factory Gate Management";
            this.StartPosition = FormStartPosition.CenterScreen;

            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
