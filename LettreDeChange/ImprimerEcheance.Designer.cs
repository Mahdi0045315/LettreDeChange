namespace LettreDeChange
{
    partial class ImprimerEcheance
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImprimerEcheance));
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label14 = new Label();
            label5 = new Label();
            label10 = new Label();
            label6 = new Label();
            label9 = new Label();
            txtNom = new TextBox();
            label4 = new Label();
            txtRip = new TextBox();
            txtRib = new Label();
            label3 = new Label();
            montTot = new NumericUpDown();
            dateEch = new DateTimePicker();
            label8 = new Label();
            dateCreation = new DateTimePicker();
            label7 = new Label();
            txtNomBan = new TextBox();
            label11 = new Label();
            label12 = new Label();
            button1 = new Button();
            txtLieu = new TextBox();
            label13 = new Label();
            nbTraites = new NumericUpDown();
            btnEnrg = new Button();
            label2 = new Label();
            panel2 = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)montTot).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nbTraites).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 93, 160);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label14);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label9);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(383, 859);
            panel1.TabIndex = 25;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(108, 68);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(141, 144);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 46;
            pictureBox1.TabStop = false;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Cursor = Cursors.Hand;
            label14.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.White;
            label14.Location = new Point(79, 553);
            label14.Name = "label14";
            label14.Size = new Size(180, 62);
            label14.TabIndex = 27;
            label14.Text = "Liste des traites \r\nnon payées";
            label14.Click += label14_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Cursor = Cursors.Hand;
            label5.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(79, 477);
            label5.Name = "label5";
            label5.Size = new Size(182, 62);
            label5.TabIndex = 26;
            label5.Text = "Liste des polices\r\nnon payées";
            label5.Click += label5_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Cursor = Cursors.Hand;
            label10.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.White;
            label10.Location = new Point(79, 325);
            label10.Name = "label10";
            label10.Size = new Size(88, 31);
            label10.TabIndex = 13;
            label10.Text = "Accueil";
            label10.Click += label10_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Cursor = Cursors.Hand;
            label6.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(79, 428);
            label6.Name = "label6";
            label6.Size = new Size(204, 31);
            label6.TabIndex = 11;
            label6.Text = "Ajouter une police";
            label6.Click += label6_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Cursor = Cursors.Hand;
            label9.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.White;
            label9.Location = new Point(79, 373);
            label9.Name = "label9";
            label9.Size = new Size(207, 31);
            label9.TabIndex = 10;
            label9.Text = "Gestion des clients";
            label9.Click += label9_Click;
            // 
            // txtNom
            // 
            txtNom.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNom.Location = new Point(680, 298);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(300, 34);
            txtNom.TabIndex = 27;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(0, 50, 160);
            label4.Location = new Point(680, 258);
            label4.Name = "label4";
            label4.Size = new Size(184, 31);
            label4.TabIndex = 26;
            label4.Text = "Nom et Prénom";
            // 
            // txtRip
            // 
            txtRip.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRip.Location = new Point(1041, 298);
            txtRip.Name = "txtRip";
            txtRip.Size = new Size(300, 34);
            txtRip.TabIndex = 29;
            txtRip.TextChanged += txtRip_TextChanged;
            // 
            // txtRib
            // 
            txtRib.AutoSize = true;
            txtRib.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtRib.ForeColor = Color.FromArgb(0, 50, 160);
            txtRib.Location = new Point(1041, 258);
            txtRib.Name = "txtRib";
            txtRib.Size = new Size(130, 31);
            txtRib.TabIndex = 28;
            txtRib.Text = "N° RIB/RIP";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(0, 50, 160);
            label3.Location = new Point(1391, 420);
            label3.Name = "label3";
            label3.Size = new Size(165, 31);
            label3.TabIndex = 30;
            label3.Text = "Montant total";
            // 
            // montTot
            // 
            montTot.DecimalPlaces = 3;
            montTot.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            montTot.Location = new Point(1391, 460);
            montTot.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            montTot.Name = "montTot";
            montTot.Size = new Size(250, 34);
            montTot.TabIndex = 31;
            // 
            // dateEch
            // 
            dateEch.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateEch.Location = new Point(691, 460);
            dateEch.Name = "dateEch";
            dateEch.Size = new Size(300, 34);
            dateEch.TabIndex = 33;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.FromArgb(0, 50, 160);
            label8.Location = new Point(691, 420);
            label8.Name = "label8";
            label8.Size = new Size(189, 31);
            label8.TabIndex = 32;
            label8.Text = "Date d'échéance";
            // 
            // dateCreation
            // 
            dateCreation.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateCreation.Location = new Point(1041, 460);
            dateCreation.Name = "dateCreation";
            dateCreation.Size = new Size(300, 34);
            dateCreation.TabIndex = 35;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(0, 50, 160);
            label7.Location = new Point(1041, 420);
            label7.Name = "label7";
            label7.Size = new Size(190, 31);
            label7.TabIndex = 34;
            label7.Text = "Date de création";
            // 
            // txtNomBan
            // 
            txtNomBan.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNomBan.Location = new Point(1393, 298);
            txtNomBan.Name = "txtNomBan";
            txtNomBan.Size = new Size(300, 34);
            txtNomBan.TabIndex = 37;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.FromArgb(0, 50, 160);
            label11.Location = new Point(1393, 258);
            label11.Name = "label11";
            label11.Size = new Size(187, 31);
            label11.TabIndex = 36;
            label11.Text = "Nom du banque";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.FromArgb(0, 50, 160);
            label12.Location = new Point(838, 572);
            label12.Name = "label12";
            label12.Size = new Size(59, 31);
            label12.TabIndex = 38;
            label12.Text = "Lieu";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(64, 64, 64);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(1196, 730);
            button1.Name = "button1";
            button1.Size = new Size(200, 50);
            button1.TabIndex = 41;
            button1.Text = "Annuler";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // txtLieu
            // 
            txtLieu.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLieu.Location = new Point(838, 612);
            txtLieu.Name = "txtLieu";
            txtLieu.Size = new Size(300, 34);
            txtLieu.TabIndex = 42;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.FromArgb(0, 50, 160);
            label13.Location = new Point(1188, 572);
            label13.Name = "label13";
            label13.Size = new Size(208, 31);
            label13.TabIndex = 43;
            label13.Text = "Nombre de traites";
            // 
            // nbTraites
            // 
            nbTraites.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nbTraites.Location = new Point(1188, 612);
            nbTraites.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            nbTraites.Name = "nbTraites";
            nbTraites.Size = new Size(250, 34);
            nbTraites.TabIndex = 44;
            // 
            // btnEnrg
            // 
            btnEnrg.BackColor = Color.FromArgb(243, 144, 0);
            btnEnrg.FlatAppearance.BorderSize = 0;
            btnEnrg.FlatStyle = FlatStyle.Flat;
            btnEnrg.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEnrg.ForeColor = Color.White;
            btnEnrg.Location = new Point(878, 730);
            btnEnrg.Name = "btnEnrg";
            btnEnrg.Size = new Size(200, 50);
            btnEnrg.TabIndex = 45;
            btnEnrg.Text = "Enregistrer";
            btnEnrg.UseVisualStyleBackColor = false;
            btnEnrg.Click += btnEnrg_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(602, 20);
            label2.Name = "label2";
            label2.Size = new Size(497, 54);
            label2.TabIndex = 1;
            label2.Text = "Imprimer liste des traites";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(0, 93, 160);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(383, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1541, 92);
            panel2.TabIndex = 46;
            // 
            // ImprimerEcheance
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1924, 859);
            Controls.Add(panel2);
            Controls.Add(btnEnrg);
            Controls.Add(nbTraites);
            Controls.Add(label13);
            Controls.Add(txtLieu);
            Controls.Add(button1);
            Controls.Add(label12);
            Controls.Add(txtNomBan);
            Controls.Add(label11);
            Controls.Add(dateCreation);
            Controls.Add(label7);
            Controls.Add(dateEch);
            Controls.Add(label8);
            Controls.Add(montTot);
            Controls.Add(label3);
            Controls.Add(txtRip);
            Controls.Add(txtRib);
            Controls.Add(txtNom);
            Controls.Add(label4);
            Controls.Add(panel1);
            Name = "ImprimerEcheance";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Imprimer les échéances";
            WindowState = FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)montTot).EndInit();
            ((System.ComponentModel.ISupportInitialize)nbTraites).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel panel1;
        private Label label14;
        private Label label5;
        private Label label10;
        private Label label6;
        private Label label9;
        private TextBox txtNom;
        private Label label4;
        private TextBox txtRip;
        private Label txtRib;
        private Label label3;
        private NumericUpDown montTot;
        private DateTimePicker dateEch;
        private Label label8;
        private DateTimePicker dateCreation;
        private Label label7;
        private TextBox txtNomBan;
        private Label label11;
        private Label label12;
        private Button button1;
        private TextBox txtLieu;
        private Label label13;
        private NumericUpDown nbTraites;
        private Button btnEnrg;
        private PictureBox pictureBox1;
        private Label label2;
        private Panel panel2;
    }
}