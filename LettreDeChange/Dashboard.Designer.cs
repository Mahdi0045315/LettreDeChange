namespace LettreDeChange
{
    partial class Dashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            panel1 = new System.Windows.Forms.Panel();
            pictureBox1 = new System.Windows.Forms.PictureBox();
            labeltraite = new System.Windows.Forms.Label();
            btnExcel = new System.Windows.Forms.Button();
            label7 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            label6 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            dgvliste = new System.Windows.Forms.DataGridView();
            Numero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            montant = new System.Windows.Forms.DataGridViewTextBoxColumn();
            nompren = new System.Windows.Forms.DataGridViewTextBoxColumn();
            cin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Payer = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            panel2 = new System.Windows.Forms.Panel();
            label2 = new System.Windows.Forms.Label();
            dateAct = new System.Windows.Forms.DateTimePicker();
            label5 = new System.Windows.Forms.Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvliste).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = System.Drawing.Color.FromArgb(((int)((byte)0)), ((int)((byte)93)), ((int)((byte)160)));
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(labeltraite);
            panel1.Controls.Add(btnExcel);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label3);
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
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            // 
            // labeltraite
            // 
            labeltraite.AutoSize = true;
            labeltraite.Cursor = System.Windows.Forms.Cursors.Hand;
            labeltraite.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
            labeltraite.ForeColor = System.Drawing.Color.White;
            labeltraite.Location = new System.Drawing.Point(78, 619);
            labeltraite.Name = "labeltraite";
            labeltraite.Size = new System.Drawing.Size(180, 62);
            labeltraite.TabIndex = 12;
            labeltraite.Text = "Liste des traites \r\nnon payées";
            labeltraite.Click += label8_Click;
            // 
            // btnExcel
            // 
            btnExcel.BackColor = System.Drawing.Color.FromArgb(((int)((byte)243)), ((int)((byte)144)), ((int)((byte)0)));
            btnExcel.FlatAppearance.BorderSize = 0;
            btnExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnExcel.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
            btnExcel.ForeColor = System.Drawing.Color.White;
            btnExcel.Location = new System.Drawing.Point(78, 869);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new System.Drawing.Size(222, 67);
            btnExcel.TabIndex = 11;
            btnExcel.Text = "Sélectionner un fichier Excel";
            btnExcel.UseVisualStyleBackColor = false;
            btnExcel.Click += btnExcel_Click_1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Cursor = System.Windows.Forms.Cursors.Hand;
            label7.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
            label7.ForeColor = System.Drawing.Color.White;
            label7.Location = new System.Drawing.Point(78, 527);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(183, 62);
            label7.TabIndex = 10;
            label7.Text = "Imprimer la liste\r\ndes traites";
            label7.Click += label7_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Cursor = System.Windows.Forms.Cursors.Hand;
            label4.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
            label4.ForeColor = System.Drawing.Color.White;
            label4.Location = new System.Drawing.Point(78, 437);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(182, 62);
            label4.TabIndex = 9;
            label4.Text = "Liste des polices\r\nnon payées";
            label4.Click += liste_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Cursor = System.Windows.Forms.Cursors.Hand;
            label6.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
            label6.ForeColor = System.Drawing.Color.White;
            label6.Location = new System.Drawing.Point(78, 375);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(204, 31);
            label6.TabIndex = 8;
            label6.Text = "Ajouter une police";
            label6.Click += police_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Cursor = System.Windows.Forms.Cursors.Hand;
            label3.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
            label3.ForeColor = System.Drawing.Color.White;
            label3.Location = new System.Drawing.Point(78, 318);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(207, 31);
            label3.TabIndex = 5;
            label3.Text = "Gestion des clients";
            label3.Click += client_Click;
            // 
            // dgvliste
            // 
            dgvliste.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvliste.BackgroundColor = System.Drawing.Color.White;
            dgvliste.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)((byte)243)), ((int)((byte)144)), ((int)((byte)0)));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)((byte)243)), ((int)((byte)144)), ((int)((byte)0)));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvliste.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvliste.ColumnHeadersHeight = 50;
            dgvliste.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { Numero, montant, nompren, cin, Payer });
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(3);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)((byte)253)), ((int)((byte)237)), ((int)((byte)220)));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)((byte)64)), ((int)((byte)64)), ((int)((byte)64)));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvliste.DefaultCellStyle = dataGridViewCellStyle2;
            dgvliste.EnableHeadersVisualStyles = false;
            dgvliste.GridColor = System.Drawing.Color.Gainsboro;
            dgvliste.Location = new System.Drawing.Point(557, 240);
            dgvliste.Name = "dgvliste";
            dgvliste.RowHeadersVisible = false;
            dgvliste.RowHeadersWidth = 50;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)((byte)64)), ((int)((byte)64)), ((int)((byte)64)));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)((byte)253)), ((int)((byte)237)), ((int)((byte)220)));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)((byte)64)), ((int)((byte)64)), ((int)((byte)64)));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvliste.RowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvliste.RowTemplate.Height = 50;
            dgvliste.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            dgvliste.Size = new System.Drawing.Size(1072, 556);
            dgvliste.TabIndex = 2;
            dgvliste.CellContentClick += dgvliste_CellContentClick;
            // 
            // Numero
            // 
            Numero.HeaderText = "Numero";
            Numero.MinimumWidth = 6;
            Numero.Name = "Numero";
            Numero.Width = 214;
            // 
            // montant
            // 
            montant.HeaderText = "Montant";
            montant.MinimumWidth = 6;
            montant.Name = "montant";
            montant.Width = 214;
            // 
            // nompren
            // 
            nompren.HeaderText = "Nom & prénom";
            nompren.MinimumWidth = 6;
            nompren.Name = "nompren";
            nompren.Width = 215;
            // 
            // cin
            // 
            cin.HeaderText = "Code societaire";
            cin.MinimumWidth = 6;
            cin.Name = "cin";
            cin.Width = 214;
            // 
            // Payer
            // 
            Payer.HeaderText = "Payée";
            Payer.MinimumWidth = 6;
            Payer.Name = "Payer";
            Payer.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            Payer.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            Payer.Width = 214;
            // 
            // panel2
            // 
            panel2.BackColor = System.Drawing.Color.FromArgb(((int)((byte)0)), ((int)((byte)93)), ((int)((byte)160)));
            panel2.Controls.Add(label2);
            panel2.Dock = System.Windows.Forms.DockStyle.Top;
            panel2.Location = new System.Drawing.Point(383, 0);
            panel2.Name = "panel2";
            panel2.Size = new System.Drawing.Size(1541, 92);
            panel2.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
            label2.ForeColor = System.Drawing.Color.White;
            label2.Location = new System.Drawing.Point(570, 23);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(292, 54);
            label2.TabIndex = 4;
            label2.Text = "Page d\'accueil";
            // 
            // dateAct
            // 
            dateAct.Enabled = false;
            dateAct.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
            dateAct.Location = new System.Drawing.Point(1479, 126);
            dateAct.Name = "dateAct";
            dateAct.Size = new System.Drawing.Size(314, 34);
            dateAct.TabIndex = 27;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new System.Drawing.Font("Segoe UI", 19.800001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
            label5.ForeColor = System.Drawing.Color.FromArgb(((int)((byte)0)), ((int)((byte)93)), ((int)((byte)160)));
            label5.Location = new System.Drawing.Point(557, 153);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(589, 46);
            label5.TabIndex = 29;
            label5.Text = "La liste des écheances d\'aujourd\'hui";
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            ClientSize = new System.Drawing.Size(1924, 1055);
            Controls.Add(label5);
            Controls.Add(dateAct);
            Controls.Add(panel2);
            Controls.Add(dgvliste);
            Controls.Add(panel1);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Dashboard";
            WindowState = System.Windows.Forms.FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvliste).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label labeltraite;
        private Button btnExcel;
        private Label label7;
        private Label label4;
        private Label label6;
        private Label label3;
        private System.Windows.Forms.DataGridView dgvliste;
        private Panel panel2;
        private Label label2;
        private System.Windows.Forms.DateTimePicker dateAct;
        private Label label5;
        private DataGridViewTextBoxColumn Numero;
        private DataGridViewTextBoxColumn montant;
        private DataGridViewTextBoxColumn nompren;
        private System.Windows.Forms.DataGridViewTextBoxColumn cin;
        private DataGridViewCheckBoxColumn Payer;
        private PictureBox pictureBox1;
    }
}