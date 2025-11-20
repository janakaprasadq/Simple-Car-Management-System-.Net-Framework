namespace CarManagementSystem
{
    partial class DashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }


        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.grpActions = new System.Windows.Forms.GroupBox();
            this.btnManageCars = new System.Windows.Forms.Button();
            this.btnRegisterCar = new System.Windows.Forms.Button();
            this.lnkLogout = new System.Windows.Forms.LinkLabel();
            this.btnExit = new System.Windows.Forms.Button();
            this.grpActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(240, 61);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(416, 46);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Car Management System";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWelcome
            // 
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblWelcome.Location = new System.Drawing.Point(368, 117);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(160, 28);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "Welcome, Admin";
            // 
            // grpActions
            // 
            this.grpActions.Controls.Add(this.btnManageCars);
            this.grpActions.Controls.Add(this.btnRegisterCar);
            this.grpActions.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpActions.Location = new System.Drawing.Point(195, 228);
            this.grpActions.Name = "grpActions";
            this.grpActions.Size = new System.Drawing.Size(500, 200);
            this.grpActions.TabIndex = 2;
            this.grpActions.TabStop = false;
            this.grpActions.Text = "Quick Actions";
            // 
            // btnManageCars
            // 
            this.btnManageCars.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnManageCars.Location = new System.Drawing.Point(270, 80);
            this.btnManageCars.Name = "btnManageCars";
            this.btnManageCars.Size = new System.Drawing.Size(160, 45);
            this.btnManageCars.TabIndex = 1;
            this.btnManageCars.Text = "Manage Cars";
            this.btnManageCars.UseVisualStyleBackColor = true;
            this.btnManageCars.Click += new System.EventHandler(this.btnManageCars_Click);
            // 
            // btnRegisterCar
            // 
            this.btnRegisterCar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnRegisterCar.Location = new System.Drawing.Point(60, 80);
            this.btnRegisterCar.Name = "btnRegisterCar";
            this.btnRegisterCar.Size = new System.Drawing.Size(160, 45);
            this.btnRegisterCar.TabIndex = 0;
            this.btnRegisterCar.Text = "Register Car";
            this.btnRegisterCar.UseVisualStyleBackColor = true;
            this.btnRegisterCar.Click += new System.EventHandler(this.btnRegisterCar_Click);
            // 
            // lnkLogout
            // 
            this.lnkLogout.AutoSize = true;
            this.lnkLogout.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lnkLogout.Location = new System.Drawing.Point(700, 20);
            this.lnkLogout.Name = "lnkLogout";
            this.lnkLogout.Size = new System.Drawing.Size(64, 23);
            this.lnkLogout.TabIndex = 3;
            this.lnkLogout.TabStop = true;
            this.lnkLogout.Text = "Logout";
            this.lnkLogout.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkLogout_LinkClicked);
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnExit.Location = new System.Drawing.Point(29, 489);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(80, 35);
            this.btnExit.TabIndex = 4;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // DashboardForm
            // 
            this.ClientSize = new System.Drawing.Size(882, 553);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.lnkLogout);
            this.Controls.Add(this.grpActions);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "DashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard – Car Management System";
            this.grpActions.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.GroupBox grpActions;
        private System.Windows.Forms.Button btnManageCars;
        private System.Windows.Forms.Button btnRegisterCar;
        private System.Windows.Forms.LinkLabel lnkLogout;
        private System.Windows.Forms.Button btnExit;
    }
}
