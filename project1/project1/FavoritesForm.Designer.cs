namespace project1
{
    partial class FavoritesForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnUse = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dgvFavorites = new System.Windows.Forms.DataGridView();
            this.colFrom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(23, 58, 94);
            this.lblTitle.Location = new System.Drawing.Point(25, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(670, 40);
            this.lblTitle.Text = "التحويلات المفضلة";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnUse
            // 
            this.btnUse.BackColor = System.Drawing.Color.FromArgb(34, 106, 163);
            this.btnUse.FlatAppearance.BorderSize = 0;
            this.btnUse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUse.ForeColor = System.Drawing.Color.White;
            this.btnUse.Location = new System.Drawing.Point(525, 65);
            this.btnUse.Name = "btnUse";
            this.btnUse.Size = new System.Drawing.Size(170, 36);
            this.btnUse.Text = "استخدام الزوج";
            this.btnUse.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(34, 106, 163);
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(345, 65);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(170, 36);
            this.btnDelete.Text = "حذف المحدد";
            this.btnDelete.UseVisualStyleBackColor = false;
            // 
            // dgvFavorites
            // 
            this.dgvFavorites.AllowUserToAddRows = false;
            this.dgvFavorites.AllowUserToDeleteRows = false;
            this.dgvFavorites.AllowUserToResizeRows = false;
            this.dgvFavorites.AutoGenerateColumns = false;
            this.dgvFavorites.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFavorites.BackgroundColor = System.Drawing.Color.White;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(23, 58, 94);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(23, 58, 94);
            this.dgvFavorites.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvFavorites.ColumnHeadersHeight = 34;
            this.dgvFavorites.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvFavorites.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFrom,
            this.colTo});
            cellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dgvFavorites.DefaultCellStyle = cellStyle;
            this.dgvFavorites.EnableHeadersVisualStyles = false;
            this.dgvFavorites.Location = new System.Drawing.Point(25, 120);
            this.dgvFavorites.MultiSelect = false;
            this.dgvFavorites.Name = "dgvFavorites";
            this.dgvFavorites.ReadOnly = true;
            this.dgvFavorites.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvFavorites.RowHeadersVisible = false;
            this.dgvFavorites.RowTemplate.Height = 32;
            this.dgvFavorites.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFavorites.Size = new System.Drawing.Size(670, 220);
            // 
            // colFrom
            // 
            this.colFrom.HeaderText = "من عملة";
            this.colFrom.Name = "colFrom";
            this.colFrom.ReadOnly = true;
            // 
            // colTo
            // 
            this.colTo.HeaderText = "إلى عملة";
            this.colTo.Name = "colTo";
            this.colTo.ReadOnly = true;
            // 
            // lblHint
            // 
            this.lblHint.Location = new System.Drawing.Point(25, 355);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(670, 30);
            this.lblHint.Text = "انقر نقراً مزدوجاً على الصف لاستخدام الزوج";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FavoritesForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            this.ClientSize = new System.Drawing.Size(720, 504);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnUse);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.dgvFavorites);
            this.Controls.Add(this.lblHint);
            this.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FavoritesForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Text = "FavoritesForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnUse;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridView dgvFavorites;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFrom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTo;
        private System.Windows.Forms.Label lblHint;
    }
}