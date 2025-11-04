namespace LettreDeChange
{
    partial class EcheancePolice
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
            dgvliste = new DataGridView();
            Numero = new DataGridViewTextBoxColumn();
            montant = new DataGridViewTextBoxColumn();
            date = new DataGridViewTextBoxColumn();
            check = new DataGridViewCheckBoxColumn();
            label5 = new Label();
            selectAll = new CheckBox();
            btnImp = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvliste).BeginInit();
            SuspendLayout();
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
            dgvliste.Columns.AddRange(new DataGridViewColumn[] { Numero, montant, date, check });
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
            dgvliste.Location = new Point(204, 203);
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
            dgvliste.Size = new Size(1078, 350);
            dgvliste.TabIndex = 3;
            dgvliste.CellContentClick += dgvliste_CellContentClick;
            dgvliste.CellValueChanged += dgvliste_CellValueChanged;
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
            // date
            // 
            date.HeaderText = "Date";
            date.MinimumWidth = 6;
            date.Name = "date";
            // 
            // check
            // 
            check.HeaderText = "Sélection";
            check.MinimumWidth = 6;
            check.Name = "check";
            check.Resizable = DataGridViewTriState.True;
            check.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(0, 50, 160);
            label5.Location = new Point(428, 96);
            label5.Name = "label5";
            label5.Size = new Size(630, 54);
            label5.TabIndex = 30;
            label5.Text = "Liste des échéances d'une police";
            // 
            // selectAll
            // 
            selectAll.AutoSize = true;
            selectAll.BackColor = Color.FromArgb(243, 144, 0);
            selectAll.Location = new Point(1183, 221);
            selectAll.Name = "selectAll";
            selectAll.Size = new Size(18, 17);
            selectAll.TabIndex = 31;
            selectAll.UseVisualStyleBackColor = false;
            selectAll.CheckedChanged += selectAll_CheckedChanged;
            // 
            // btnImp
            // 
            btnImp.BackColor = Color.FromArgb(243, 144, 0);
            btnImp.FlatAppearance.BorderSize = 0;
            btnImp.FlatStyle = FlatStyle.Flat;
            btnImp.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnImp.ForeColor = Color.White;
            btnImp.Location = new Point(484, 586);
            btnImp.Name = "btnImp";
            btnImp.Size = new Size(200, 50);
            btnImp.TabIndex = 32;
            btnImp.Text = "Imprimer";
            btnImp.UseVisualStyleBackColor = false;
            btnImp.Click += btnImp_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(64, 64, 64);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(819, 586);
            button1.Name = "button1";
            button1.Size = new Size(200, 50);
            button1.TabIndex = 33;
            button1.Text = "Annuler";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // EcheancePolice
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1441, 723);
            Controls.Add(label5);
            Controls.Add(button1);
            Controls.Add(btnImp);
            Controls.Add(selectAll);
            Controls.Add(dgvliste);
            Name = "EcheancePolice";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Échéances d'une police";
            ((System.ComponentModel.ISupportInitialize)dgvliste).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvliste;
        private Label label5;
        private CheckBox selectAll;
        private Button btnImp;
        private Button button1;
        private DataGridViewTextBoxColumn Numero;
        private DataGridViewTextBoxColumn montant;
        private DataGridViewTextBoxColumn date;
        private DataGridViewCheckBoxColumn check;
    }
}