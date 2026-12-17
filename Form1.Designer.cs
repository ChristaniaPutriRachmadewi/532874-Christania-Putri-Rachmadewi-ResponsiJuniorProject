namespace responsiJunpro
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbTitle = new Label();
            lbDesc = new Label();
            lbLogo = new Label();
            gbDevData = new GroupBox();
            cbContract = new ComboBox();
            cbProject = new ComboBox();
            tbDevName = new TextBox();
            lbContract = new Label();
            lbProject = new Label();
            lbName = new Label();
            gbData = new GroupBox();
            tbBug = new TextBox();
            tbFeature = new TextBox();
            lbBug = new Label();
            lbFeature = new Label();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            dgvPerformance = new DataGridView();
            gbPerformance = new GroupBox();
            gbDevData.SuspendLayout();
            gbData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPerformance).BeginInit();
            gbPerformance.SuspendLayout();
            SuspendLayout();
            // 
            // lbTitle
            // 
            lbTitle.AutoSize = true;
            lbTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbTitle.Location = new Point(228, 34);
            lbTitle.Name = "lbTitle";
            lbTitle.Size = new Size(166, 46);
            lbTitle.TabIndex = 0;
            lbTitle.Text = "App Title";
            lbTitle.Click += label1_Click;
            // 
            // lbDesc
            // 
            lbDesc.AutoSize = true;
            lbDesc.Location = new Point(185, 80);
            lbDesc.Name = "lbDesc";
            lbDesc.Size = new Size(256, 20);
            lbDesc.TabIndex = 1;
            lbDesc.Text = "Developer Team Performance Tracker";
            // 
            // lbLogo
            // 
            lbLogo.AutoSize = true;
            lbLogo.BorderStyle = BorderStyle.FixedSingle;
            lbLogo.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbLogo.Location = new Point(42, 51);
            lbLogo.Name = "lbLogo";
            lbLogo.Size = new Size(92, 40);
            lbLogo.TabIndex = 2;
            lbLogo.Text = "LOGO";
            // 
            // gbDevData
            // 
            gbDevData.Controls.Add(cbContract);
            gbDevData.Controls.Add(cbProject);
            gbDevData.Controls.Add(tbDevName);
            gbDevData.Controls.Add(lbContract);
            gbDevData.Controls.Add(lbProject);
            gbDevData.Controls.Add(lbName);
            gbDevData.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbDevData.Location = new Point(42, 108);
            gbDevData.Name = "gbDevData";
            gbDevData.Size = new Size(525, 135);
            gbDevData.TabIndex = 3;
            gbDevData.TabStop = false;
            gbDevData.Text = "DEVELOPER DATA";
            // 
            // cbContract
            // 
            cbContract.FormattingEnabled = true;
            cbContract.Location = new Point(143, 87);
            cbContract.Name = "cbContract";
            cbContract.Size = new Size(209, 28);
            cbContract.TabIndex = 5;
            cbContract.SelectedIndexChanged += cbContract_SelectedIndexChanged;
            // 
            // cbProject
            // 
            cbProject.FormattingEnabled = true;
            cbProject.Location = new Point(143, 53);
            cbProject.Name = "cbProject";
            cbProject.Size = new Size(209, 28);
            cbProject.TabIndex = 4;
            cbProject.SelectedIndexChanged += cbProject_SelectedIndexChanged;
            // 
            // tbDevName
            // 
            tbDevName.Location = new Point(145, 20);
            tbDevName.Name = "tbDevName";
            tbDevName.Size = new Size(207, 27);
            tbDevName.TabIndex = 3;
            tbDevName.TextChanged += tbDevName_TextChanged;
            // 
            // lbContract
            // 
            lbContract.AutoSize = true;
            lbContract.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbContract.Location = new Point(6, 90);
            lbContract.Name = "lbContract";
            lbContract.Size = new Size(132, 20);
            lbContract.TabIndex = 2;
            lbContract.Text = "Contract Status     :";
            // 
            // lbProject
            // 
            lbProject.AutoSize = true;
            lbProject.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbProject.Location = new Point(6, 56);
            lbProject.Name = "lbProject";
            lbProject.Size = new Size(134, 20);
            lbProject.TabIndex = 1;
            lbProject.Text = "Select Project        :";
            // 
            // lbName
            // 
            lbName.AutoSize = true;
            lbName.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbName.Location = new Point(6, 23);
            lbName.Name = "lbName";
            lbName.Size = new Size(133, 20);
            lbName.TabIndex = 0;
            lbName.Text = "Developer Name  :";
            // 
            // gbData
            // 
            gbData.Controls.Add(tbBug);
            gbData.Controls.Add(tbFeature);
            gbData.Controls.Add(lbBug);
            gbData.Controls.Add(lbFeature);
            gbData.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbData.Location = new Point(42, 258);
            gbData.Name = "gbData";
            gbData.Size = new Size(529, 104);
            gbData.TabIndex = 4;
            gbData.TabStop = false;
            gbData.Text = "PERFORMANCE DATA";
            // 
            // tbBug
            // 
            tbBug.Location = new Point(118, 62);
            tbBug.Name = "tbBug";
            tbBug.Size = new Size(125, 27);
            tbBug.TabIndex = 3;
            tbBug.TextChanged += tbBug_TextChanged;
            // 
            // tbFeature
            // 
            tbFeature.Location = new Point(118, 29);
            tbFeature.Name = "tbFeature";
            tbFeature.Size = new Size(125, 27);
            tbFeature.TabIndex = 2;
            tbFeature.TextChanged += tbFeature_TextChanged;
            // 
            // lbBug
            // 
            lbBug.AutoSize = true;
            lbBug.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbBug.Location = new Point(6, 65);
            lbBug.Name = "lbBug";
            lbBug.Size = new Size(109, 20);
            lbBug.TabIndex = 1;
            lbBug.Text = "Bug Count       :";
            // 
            // lbFeature
            // 
            lbFeature.AutoSize = true;
            lbFeature.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbFeature.Location = new Point(6, 32);
            lbFeature.Name = "lbFeature";
            lbFeature.Size = new Size(111, 20);
            lbFeature.TabIndex = 0;
            lbFeature.Text = "Features Done :";
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(148, 368);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(94, 29);
            btnInsert.TabIndex = 5;
            btnInsert.Text = "INSERT";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(277, 368);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(402, 368);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // dgvPerformance
            // 
            dgvPerformance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPerformance.Location = new Point(6, 21);
            dgvPerformance.Name = "dgvPerformance";
            dgvPerformance.RowHeadersWidth = 51;
            dgvPerformance.Size = new Size(513, 98);
            dgvPerformance.TabIndex = 8;
            dgvPerformance.CellContentClick += dgvPerformance_CellContentClick;
            // 
            // gbPerformance
            // 
            gbPerformance.Controls.Add(dgvPerformance);
            gbPerformance.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbPerformance.Location = new Point(37, 407);
            gbPerformance.Name = "gbPerformance";
            gbPerformance.Size = new Size(534, 130);
            gbPerformance.TabIndex = 9;
            gbPerformance.TabStop = false;
            gbPerformance.Text = "TEAM PERFORMACE LIST";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(625, 577);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(gbData);
            Controls.Add(gbDevData);
            Controls.Add(lbLogo);
            Controls.Add(lbDesc);
            Controls.Add(lbTitle);
            Controls.Add(gbPerformance);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            gbDevData.ResumeLayout(false);
            gbDevData.PerformLayout();
            gbData.ResumeLayout(false);
            gbData.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPerformance).EndInit();
            gbPerformance.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbTitle;
        private Label lbDesc;
        private Label lbLogo;
        private GroupBox gbDevData;
        private Label lbContract;
        private Label lbProject;
        private Label lbName;
        private ComboBox cbContract;
        private ComboBox cbProject;
        private TextBox tbDevName;
        private GroupBox gbData;
        private Label lbFeature;
        private TextBox tbBug;
        private TextBox tbFeature;
        private Label lbBug;
        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
        private DataGridView dgvPerformance;
        private GroupBox gbPerformance;
    }
}
