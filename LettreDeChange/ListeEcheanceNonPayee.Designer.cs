namespace LettreDeChange
{
    partial class ListeEcheanceNonPayee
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ListeEcheanceNonPayee));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label10 = new Label();
            label7 = new Label();
            label4 = new Label();
            label6 = new Label();
            label3 = new Label();
            panel2 = new Panel();
            label2 = new Label();
            dgvliste = new DataGridView();
            Numero = new DataGridViewTextBoxColumn();
            montant = new DataGridViewTextBoxColumn();
            nompren = new DataGridViewTextBoxColumn();
            cdsoc = new DataGridViewTextBoxColumn();
            Payer = new DataGridViewCheckBoxColumn();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvliste).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 93, 160);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label3);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(383, 883);
            panel1.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(108, 68);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(141, 144);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 36;
            pictureBox1.TabStop = false;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Cursor = Cursors.Hand;
            label10.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.White;
            label10.Location = new Point(78, 316);
            label10.Name = "label10";
            label10.Size = new Size(88, 31);
            label10.TabIndex = 14;
            label10.Text = "Accueil";
            label10.Click += label10_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Cursor = Cursors.Hand;
            label7.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(78, 557);
            label7.Name = "label7";
            label7.Size = new Size(183, 62);
            label7.TabIndex = 10;
            label7.Text = "Imprimer la liste\r\ndes traites";
            label7.Click += label7_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Cursor = Cursors.Hand;
            label4.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(78, 473);
            label4.Name = "label4";
            label4.Size = new Size(182, 62);
            label4.TabIndex = 9;
            label4.Text = "Liste des polices\r\nnon payées";
            label4.Click += label4_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Cursor = Cursors.Hand;
            label6.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(78, 421);
            label6.Name = "label6";
            label6.Size = new Size(204, 31);
            label6.TabIndex = 8;
            label6.Text = "Ajouter une police";
            label6.Click += label6_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Cursor = Cursors.Hand;
            label3.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(78, 369);
            label3.Name = "label3";
            label3.Size = new Size(207, 31);
            label3.TabIndex = 5;
            label3.Text = "Gestion des clients";
            label3.Click += label3_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(0, 93, 160);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(383, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1541, 92);
            panel2.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(483, 21);
            label2.Name = "label2";
            label2.Size = new Size(543, 54);
            label2.TabIndex = 4;
            label2.Text = "Liste des traites non payées";
            // 
            // dgvliste
            // 
            dgvliste.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvliste.BackgroundColor = Color.White;
            dgvliste.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(243, 144, 0);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(243, 144, 0);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvliste.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvliste.ColumnHeadersHeight = 50;
            dgvliste.Columns.AddRange(new DataGridViewColumn[] { Numero, montant, nompren, cdsoc, Payer });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.Padding = new Padding(3);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvliste.DefaultCellStyle = dataGridViewCellStyle2;
            dgvliste.EnableHeadersVisualStyles = false;
            dgvliste.GridColor = Color.Gainsboro;
            dgvliste.Location = new Point(571, 198);
            dgvliste.Name = "dgvliste";
            dgvliste.RowHeadersVisible = false;
            dgvliste.RowHeadersWidth = 51;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(64, 64, 64);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(253, 237, 220);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(64, 64, 64);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvliste.RowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvliste.RowTemplate.Height = 35;
            dgvliste.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvliste.Size = new Size(1200, 556);
            dgvliste.TabIndex = 5;
            dgvliste.CellContentClick += dgvliste_CellContentClick;
            // 
            // Numero
            // 
            Numero.HeaderText = "Numéro";
            Numero.MinimumWidth = 6;
            Numero.Name = "Numero";
            // 
            // montant
            // 
            montant.HeaderText = "Montant";
            montant.MinimumWidth = 6;
            montant.Name = "montant";
            // 
            // nompren
            // 
            nompren.HeaderText = "Nom & Prénom";
            nompren.MinimumWidth = 6;
            nompren.Name = "nompren";
            // 
            // cdsoc
            // 
            cdsoc.HeaderText = "Code societaire";
            cdsoc.MinimumWidth = 6;
            cdsoc.Name = "cdsoc";
            // 
            // Payer
            // 
            Payer.HeaderText = "Payée";
            Payer.MinimumWidth = 6;
            Payer.Name = "Payer";
            Payer.Resizable = DataGridViewTriState.True;
            Payer.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // ListeEcheanceNonPayee
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1924, 883);
            Controls.Add(dgvliste);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "ListeEcheanceNonPayee";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Liste des échéances non payées";
            WindowState = FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvliste).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvliste;
        private PictureBox pictureBox1;
        private DataGridViewTextBoxColumn Numero;
        private DataGridViewTextBoxColumn montant;
        private DataGridViewTextBoxColumn nompren;
        private DataGridViewTextBoxColumn cdsoc;
        private DataGridViewCheckBoxColumn Payer;
    }
}