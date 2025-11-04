namespace LettreDeChange
{
    partial class ListePoliceNonPayee
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ListePoliceNonPayee));
            btnImp = new Button();
            label3 = new Label();
            dgvEcheance = new DataGridView();
            Numero = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            check = new DataGridViewCheckBoxColumn();
            dgvClient = new DataGridView();
            pictureBox1 = new PictureBox();
            label12 = new Label();
            panel1 = new Panel();
            label5 = new Label();
            label14 = new Label();
            label7 = new Label();
            label10 = new Label();
            label4 = new Label();
            label8 = new Label();
            label6 = new Label();
            label11 = new Label();
            label9 = new Label();
            checkBox1 = new CheckBox();
            label13 = new Label();
            panel2 = new Panel();
            button2 = new Button();
            txtRech = new TextBox();
            Column1 = new DataGridViewTextBoxColumn();
            cdcos = new DataGridViewTextBoxColumn();
            NomPren = new DataGridViewTextBoxColumn();
            dateRes = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvEcheance).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvClient).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // btnImp
            // 
            btnImp.BackColor = Color.FromArgb(243, 144, 0);
            btnImp.FlatAppearance.BorderSize = 0;
            btnImp.FlatStyle = FlatStyle.Flat;
            btnImp.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnImp.ForeColor = Color.White;
            btnImp.Location = new Point(1085, 957);
            btnImp.Name = "btnImp";
            btnImp.Size = new Size(210, 44);
            btnImp.TabIndex = 30;
            btnImp.Text = "Imprimer";
            btnImp.UseVisualStyleBackColor = false;
            btnImp.Click += btnImp_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(695, 665);
            label3.Name = "label3";
            label3.Size = new Size(0, 62);
            label3.TabIndex = 27;
            label3.Visible = false;
            // 
            // dgvEcheance
            // 
            dgvEcheance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEcheance.BackgroundColor = Color.White;
            dgvEcheance.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(243, 144, 0);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(243, 144, 0);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvEcheance.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvEcheance.ColumnHeadersHeight = 50;
            dgvEcheance.Columns.AddRange(new DataGridViewColumn[] { Numero, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, Column5, check });
            dgvEcheance.EnableHeadersVisualStyles = false;
            dgvEcheance.GridColor = Color.Gainsboro;
            dgvEcheance.Location = new Point(728, 712);
            dgvEcheance.Name = "dgvEcheance";
            dgvEcheance.RowHeadersVisible = false;
            dgvEcheance.RowHeadersWidth = 50;
            dgvEcheance.RowTemplate.Height = 50;
            dgvEcheance.Size = new Size(905, 206);
            dgvEcheance.TabIndex = 29;
            // 
            // Numero
            // 
            Numero.DataPropertyName = "id";
            Numero.HeaderText = "Numéro";
            Numero.MinimumWidth = 6;
            Numero.Name = "Numero";
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewTextBoxColumn2.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewTextBoxColumn2.FillWeight = 99.99264F;
            dataGridViewTextBoxColumn2.HeaderText = "Date Echéance";
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewTextBoxColumn3.DefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewTextBoxColumn3.FillWeight = 99.98957F;
            dataGridViewTextBoxColumn3.HeaderText = "Montant";
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // Column5
            // 
            Column5.FillWeight = 99.99064F;
            Column5.HeaderText = "Etat";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            // 
            // check
            // 
            check.FillWeight = 99.9937057F;
            check.HeaderText = "Tous";
            check.MinimumWidth = 6;
            check.Name = "check";
            check.Resizable = DataGridViewTriState.True;
            check.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // dgvClient
            // 
            dgvClient.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClient.BackgroundColor = Color.White;
            dgvClient.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(243, 144, 0);
            dataGridViewCellStyle4.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = Color.White;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(243, 144, 0);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvClient.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvClient.ColumnHeadersHeight = 50;
            dgvClient.Columns.AddRange(new DataGridViewColumn[] { Column1, cdcos, NomPren, dateRes, Column2, Column3, Column4 });
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = SystemColors.Window;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle5.Padding = new Padding(3);
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dgvClient.DefaultCellStyle = dataGridViewCellStyle5;
            dgvClient.EnableHeadersVisualStyles = false;
            dgvClient.GridColor = Color.Gainsboro;
            dgvClient.Location = new Point(550, 211);
            dgvClient.Margin = new Padding(4);
            dgvClient.Name = "dgvClient";
            dgvClient.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Control;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle6.Padding = new Padding(2);
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            dgvClient.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            dgvClient.RowHeadersVisible = false;
            dgvClient.RowHeadersWidth = 50;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = Color.White;
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle7.ForeColor = Color.FromArgb(64, 64, 64);
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(253, 237, 220);
            dataGridViewCellStyle7.SelectionForeColor = Color.FromArgb(64, 64, 64);
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            dgvClient.RowsDefaultCellStyle = dataGridViewCellStyle7;
            dgvClient.RowTemplate.Height = 50;
            dgvClient.Size = new Size(1243, 415);
            dgvClient.TabIndex = 28;
            dgvClient.CellDoubleClick += dgvClient_CellDoubleClick;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(108, 68);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(141, 144);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.White;
            label12.Location = new Point(482, 20);
            label12.Name = "label12";
            label12.Size = new Size(534, 54);
            label12.TabIndex = 2;
            label12.Text = "Liste des polices non payée";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 93, 160);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label14);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(label9);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(383, 1055);
            panel1.TabIndex = 32;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Cursor = Cursors.Hand;
            label5.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(82, 553);
            label5.Name = "label5";
            label5.Size = new Size(180, 62);
            label5.TabIndex = 38;
            label5.Text = "Liste des traites \r\nnon payées";
            label5.Click += label5_Click;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Cursor = Cursors.Hand;
            label14.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.White;
            label14.Location = new Point(82, 469);
            label14.Name = "label14";
            label14.Size = new Size(183, 62);
            label14.TabIndex = 37;
            label14.Text = "Imprimer la liste\r\ndes traites";
            label14.Click += label7_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Bahnschrift Condensed", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ButtonFace;
            label7.Location = new Point(105, 553);
            label7.Name = "label7";
            label7.Size = new Size(0, 34);
            label7.TabIndex = 27;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Bahnschrift Condensed", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = SystemColors.ButtonFace;
            label10.Location = new Point(140, 324);
            label10.Name = "label10";
            label10.Size = new Size(0, 34);
            label10.TabIndex = 13;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Cursor = Cursors.Hand;
            label4.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(82, 311);
            label4.Name = "label4";
            label4.Size = new Size(88, 31);
            label4.TabIndex = 35;
            label4.Text = "Accueil";
            label4.Click += accueil_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Cursor = Cursors.Hand;
            label8.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.White;
            label8.Location = new Point(82, 418);
            label8.Name = "label8";
            label8.Size = new Size(204, 31);
            label8.TabIndex = 34;
            label8.Text = "Ajouter une police";
            label8.Click += police_click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Bahnschrift Condensed", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ButtonFace;
            label6.Location = new Point(103, 481);
            label6.Name = "label6";
            label6.Size = new Size(0, 34);
            label6.TabIndex = 11;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Cursor = Cursors.Hand;
            label11.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.White;
            label11.Location = new Point(82, 364);
            label11.Name = "label11";
            label11.Size = new Size(207, 31);
            label11.TabIndex = 33;
            label11.Text = "Gestion des clients";
            label11.Click += client_click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Bahnschrift Condensed", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.ButtonFace;
            label9.Location = new Point(103, 398);
            label9.Name = "label9";
            label9.Size = new Size(0, 34);
            label9.TabIndex = 10;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.BackColor = Color.FromArgb(243, 144, 0);
            checkBox1.Location = new Point(1560, 731);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(18, 17);
            checkBox1.TabIndex = 33;
            checkBox1.UseVisualStyleBackColor = false;
            checkBox1.CheckedChanged += checkAll_CheckedChanged;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.FromArgb(0, 50, 160);
            label13.Location = new Point(1008, 648);
            label13.Name = "label13";
            label13.Size = new Size(340, 41);
            label13.TabIndex = 3;
            label13.Text = "Échéances d'une police";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(0, 93, 160);
            panel2.Controls.Add(label12);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(383, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1541, 92);
            panel2.TabIndex = 34;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(243, 144, 0);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.White;
            button2.Location = new Point(872, 131);
            button2.Name = "button2";
            button2.Size = new Size(142, 34);
            button2.TabIndex = 36;
            button2.Text = "Rechercher";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // txtRech
            // 
            txtRech.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRech.Location = new Point(550, 131);
            txtRech.Name = "txtRech";
            txtRech.PlaceholderText = "Rechercher par nom ou CIN...";
            txtRech.Size = new Size(300, 34);
            txtRech.TabIndex = 35;
            // 
            // Column1
            // 
            Column1.DataPropertyName = "id";
            Column1.HeaderText = "Numéro";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // cdcos
            // 
            cdcos.FillWeight = 100.075684F;
            cdcos.HeaderText = "Code societaire";
            cdcos.MinimumWidth = 6;
            cdcos.Name = "cdcos";
            cdcos.ReadOnly = true;
            // 
            // NomPren
            // 
            NomPren.FillWeight = 99.97125F;
            NomPren.HeaderText = "Nom & Prénom";
            NomPren.MinimumWidth = 6;
            NomPren.Name = "NomPren";
            NomPren.ReadOnly = true;
            // 
            // dateRes
            // 
            dateRes.FillWeight = 99.41052F;
            dateRes.HeaderText = "Date reception";
            dateRes.MinimumWidth = 6;
            dateRes.Name = "dateRes";
            dateRes.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.DataPropertyName = "montantTot";
            Column2.FillWeight = 100.1489F;
            Column2.HeaderText = "Montant Total";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.DataPropertyName = "lieu";
            Column3.FillWeight = 100.135086F;
            Column3.HeaderText = "Lieu";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // Column4
            // 
            Column4.DataPropertyName = "nbMois";
            Column4.FillWeight = 100.120567F;
            Column4.HeaderText = "Nombre de mois";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            // 
            // ListePoliceNonPayee
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1924, 1055);
            Controls.Add(button2);
            Controls.Add(txtRech);
            Controls.Add(panel2);
            Controls.Add(label13);
            Controls.Add(checkBox1);
            Controls.Add(panel1);
            Controls.Add(btnImp);
            Controls.Add(label3);
            Controls.Add(dgvEcheance);
            Controls.Add(dgvClient);
            Name = "ListePoliceNonPayee";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Liste des polices non payée";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)dgvEcheance).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvClient).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnImp;
        private Label label3;
        private DataGridView dgvEcheance;
        private DataGridViewTextBoxColumn Numero;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewCheckBoxColumn check;
        private DataGridView dgvClient;
        private PictureBox pictureBox1;
        private Label label12;
        private Panel panel1;
        private Label label5;
        private Label label14;
        private Label label7;
        private Label label10;
        private Label label4;
        private Label label8;
        private Label label6;
        private Label label11;
        private Label label9;
        private CheckBox checkBox1;
        private Label label13;
        private Panel panel2;
        private Button button2;
        private TextBox txtRech;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn cdcos;
        private DataGridViewTextBoxColumn NomPren;
        private DataGridViewTextBoxColumn dateRes;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
    }
}