namespace LettreDeChange
{
    partial class AddPolice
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddPolice));
            panel1 = new System.Windows.Forms.Panel();
            pictureBox1 = new System.Windows.Forms.PictureBox();
            label11 = new System.Windows.Forms.Label();
            label13 = new System.Windows.Forms.Label();
            label10 = new System.Windows.Forms.Label();
            label5 = new System.Windows.Forms.Label();
            label9 = new System.Windows.Forms.Label();
            panel2 = new System.Windows.Forms.Panel();
            label1 = new System.Windows.Forms.Label();
            txtLieu = new System.Windows.Forms.TextBox();
            label4 = new System.Windows.Forms.Label();
            label8 = new System.Windows.Forms.Label();
            nbMois = new System.Windows.Forms.NumericUpDown();
            label2 = new System.Windows.Forms.Label();
            label7 = new System.Windows.Forms.Label();
            dateAct = new System.Windows.Forms.DateTimePicker();
            btnSave = new System.Windows.Forms.Button();
            montTot = new System.Windows.Forms.NumericUpDown();
            cbClient = new System.Windows.Forms.ComboBox();
            label3 = new System.Windows.Forms.Label();
            label6 = new System.Windows.Forms.Label();
            paymentDate = new System.Windows.Forms.DateTimePicker();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nbMois).BeginInit();
            ((System.ComponentModel.ISupportInitialize)montTot).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = System.Drawing.Color.FromArgb(((int)((byte)0)), ((int)((byte)93)), ((int)((byte)160)));
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(label13);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label9);
            panel1.Dock = System.Windows.Forms.DockStyle.Left;
            panel1.Location = new System.Drawing.Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(383, 1055);
            panel1.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = ((System.Drawing.Image)resources.GetObject("pictureBox1.Image"));
            pictureBox1.Location = new System.Drawing.Point(108, 68);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(141, 144);
            pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 34;
            pictureBox1.TabStop = false;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Cursor = System.Windows.Forms.Cursors.Hand;
            label11.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
            label11.ForeColor = System.Drawing.Color.White;
            label11.Location = new System.Drawing.Point(80, 567);
            label11.Name = "label11";
            label11.Size = new System.Drawing.Size(180, 62);
            label11.TabIndex = 33;
            label11.Text = "Liste des traites \r\nnon payées";
            label11.Click += label11_Click;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Cursor = System.Windows.Forms.Cursors.Hand;
            label13.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
            label13.ForeColor = System.Drawing.Color.White;
            label13.Location = new System.Drawing.Point(81, 483);
            label13.Name = "label13";
            label13.Size = new System.Drawing.Size(183, 62);
            label13.TabIndex = 32;
            label13.Text = "Imprimer la liste\r\ndes traites";
            label13.Click += label13_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Cursor = System.Windows.Forms.Cursors.Hand;
            label10.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
            label10.ForeColor = System.Drawing.Color.White;
            label10.Location = new System.Drawing.Point(81, 294);
            label10.Name = "label10";
            label10.Size = new System.Drawing.Size(88, 31);
            label10.TabIndex = 13;
            label10.Text = "Accueil";
            label10.Click += accueil_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Cursor = System.Windows.Forms.Cursors.Hand;
            label5.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
            label5.ForeColor = System.Drawing.Color.White;
            label5.Location = new System.Drawing.Point(78, 396);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(182, 62);
            label5.TabIndex = 12;
            label5.Text = "Liste des polices\r\nnon payées";
            label5.Click += liste_click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Cursor = System.Windows.Forms.Cursors.Hand;
            label9.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
            label9.ForeColor = System.Drawing.Color.White;
            label9.Location = new System.Drawing.Point(78, 346);
            label9.Name = "label9";
            label9.Size = new System.Drawing.Size(207, 31);
            label9.TabIndex = 10;
            label9.Text = "Gestion des clients";
            label9.Click += client_click;
            // 
            // panel2
            // 
            panel2.BackColor = System.Drawing.Color.FromArgb(((int)((byte)0)), ((int)((byte)93)), ((int)((byte)160)));
            panel2.Controls.Add(label1);
            panel2.Dock = System.Windows.Forms.DockStyle.Top;
            panel2.Location = new System.Drawing.Point(383, 0);
            panel2.Name = "panel2";
            panel2.Size = new System.Drawing.Size(1541, 92);
            panel2.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
            label1.ForeColor = System.Drawing.Color.White;
            label1.Location = new System.Drawing.Point(600, 21);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(368, 54);
            label1.TabIndex = 0;
            label1.Text = "Ajouter une police";
            // 
            // txtLieu
            // 
            txtLieu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
            txtLieu.Location = new System.Drawing.Point(1283, 555);
            txtLieu.Name = "txtLieu";
            txtLieu.Size = new System.Drawing.Size(300, 34);
            txtLieu.TabIndex = 23;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
            label4.ForeColor = System.Drawing.Color.FromArgb(((int)((byte)0)), ((int)((byte)50)), ((int)((byte)160)));
            label4.Location = new System.Drawing.Point(1283, 510);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(71, 38);
            label4.TabIndex = 19;
            label4.Text = "Lieu";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
            label8.ForeColor = System.Drawing.Color.FromArgb(((int)((byte)0)), ((int)((byte)50)), ((int)((byte)160)));
            label8.Location = new System.Drawing.Point(783, 210);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(189, 38);
            label8.TabIndex = 21;
            label8.Text = "Date actuelle";
            // 
            // nbMois
            // 
            nbMois.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
            nbMois.Location = new System.Drawing.Point(1295, 402);
            nbMois.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            nbMois.Name = "nbMois";
            nbMois.Size = new System.Drawing.Size(300, 34);
            nbMois.TabIndex = 24;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
            label2.ForeColor = System.Drawing.Color.FromArgb(((int)((byte)0)), ((int)((byte)50)), ((int)((byte)160)));
            label2.Location = new System.Drawing.Point(783, 510);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(204, 38);
            label2.TabIndex = 18;
            label2.Text = "Montant Total";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
            label7.ForeColor = System.Drawing.Color.FromArgb(((int)((byte)0)), ((int)((byte)50)), ((int)((byte)160)));
            label7.Location = new System.Drawing.Point(1293, 330);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(290, 38);
            label7.TabIndex = 20;
            label7.Text = "Nombre d\'écheances";
            // 
            // dateAct
            // 
            dateAct.Enabled = false;
            dateAct.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
            dateAct.Location = new System.Drawing.Point(783, 250);
            dateAct.Name = "dateAct";
            dateAct.Size = new System.Drawing.Size(300, 34);
            dateAct.TabIndex = 25;
            // 
            // btnSave
            // 
            btnSave.BackColor = System.Drawing.Color.FromArgb(((int)((byte)243)), ((int)((byte)144)), ((int)((byte)0)));
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
            btnSave.ForeColor = System.Drawing.Color.White;
            btnSave.Location = new System.Drawing.Point(953, 802);
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(300, 50);
            btnSave.TabIndex = 26;
            btnSave.Text = "Enregistrer";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // montTot
            // 
            montTot.DecimalPlaces = 3;
            montTot.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
            montTot.Location = new System.Drawing.Point(783, 555);
            montTot.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            montTot.Name = "montTot";
            montTot.Size = new System.Drawing.Size(300, 34);
            montTot.TabIndex = 27;
            // 
            // cbClient
            // 
            cbClient.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
            cbClient.FormattingEnabled = true;
            cbClient.Location = new System.Drawing.Point(783, 400);
            cbClient.Name = "cbClient";
            cbClient.Size = new System.Drawing.Size(367, 36);
            cbClient.TabIndex = 28;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
            label3.ForeColor = System.Drawing.Color.FromArgb(((int)((byte)0)), ((int)((byte)50)), ((int)((byte)160)));
            label3.Location = new System.Drawing.Point(783, 330);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(304, 38);
            label3.TabIndex = 29;
            label3.Text = "Sélectionnez un client";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
            label6.ForeColor = System.Drawing.Color.FromArgb(((int)((byte)0)), ((int)((byte)50)), ((int)((byte)160)));
            label6.Location = new System.Drawing.Point(783, 630);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(456, 38);
            label6.TabIndex = 30;
            label6.Text = "Date du 1er paiement d\'échéance";
            // 
            // paymentDate
            // 
            paymentDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
            paymentDate.Location = new System.Drawing.Point(783, 680);
            paymentDate.Name = "paymentDate";
            paymentDate.Size = new System.Drawing.Size(300, 34);
            paymentDate.TabIndex = 31;
            // 
            // AddPolice
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            ClientSize = new System.Drawing.Size(1924, 1055);
            Controls.Add(paymentDate);
            Controls.Add(label6);
            Controls.Add(label3);
            Controls.Add(cbClient);
            Controls.Add(montTot);
            Controls.Add(btnSave);
            Controls.Add(dateAct);
            Controls.Add(txtLieu);
            Controls.Add(label4);
            Controls.Add(label8);
            Controls.Add(nbMois);
            Controls.Add(label2);
            Controls.Add(label7);
            Controls.Add(panel2);
            Controls.Add(panel1);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Ajouter une police";
            WindowState = System.Windows.Forms.FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nbMois).EndInit();
            ((System.ComponentModel.ISupportInitialize)montTot).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label11;
        private Label label13;
        private Label label10;
        private Label label5;
        private Label label9;
        private Panel panel2;
        private Label label1;
        private TextBox txtLieu;
        private Label label4;
        private Label label8;
        private System.Windows.Forms.NumericUpDown nbMois;
        private Label label2;
        private System.Windows.Forms.Label label7;
        private DateTimePicker dateAct;
        private Button btnSave;
        private NumericUpDown montTot;
        private System.Windows.Forms.ComboBox cbClient;
        private Label label3;
        private Label label6;
        private DateTimePicker paymentDate;
        private PictureBox pictureBox1;
    }
}