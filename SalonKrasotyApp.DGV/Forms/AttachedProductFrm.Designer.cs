namespace SalonKrasotyApp
{
    partial class AttachedProductFrm
    {
        /// <summary>Обязательная переменная конструктора.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Освободить все используемые ресурсы.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows Forms

        /// <summary>Метод для поддержки конструктора — не изменяйте его вручную.</summary>
        private void InitializeComponent()
        {
            this.TitleLbl = new System.Windows.Forms.Label();
            this.ProdLbl = new System.Windows.Forms.Label();
            this.AttachedGrid = new System.Windows.Forms.DataGridView();
            this.EditBtn = new System.Windows.Forms.Button();
            this.ExitBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // TitleLbl
            // 
            this.TitleLbl.AutoSize = false;
            this.TitleLbl.Location = new System.Drawing.Point(12, 8);
            this.TitleLbl.Text = "Товары рекомендованные для";
            this.TitleLbl.Size = new System.Drawing.Size(536, 18);
            this.TitleLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ProdLbl
            // 
            this.ProdLbl.AutoSize = false;
            this.ProdLbl.Location = new System.Drawing.Point(12, 28);
            this.ProdLbl.Text = "";
            this.ProdLbl.Size = new System.Drawing.Size(536, 18);
            this.ProdLbl.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ProdLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // AttachedGrid
            // 
            this.AttachedGrid.AllowUserToAddRows = false;
            this.AttachedGrid.AllowUserToDeleteRows = false;
            this.AttachedGrid.ReadOnly = true;
            this.AttachedGrid.BackgroundColor = System.Drawing.SystemColors.Window;
            this.AttachedGrid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.AttachedGrid.Location = new System.Drawing.Point(12, 56);
            this.AttachedGrid.Size = new System.Drawing.Size(536, 290);
            this.AttachedGrid.RowHeadersVisible = false;
            this.AttachedGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // EditBtn
            // 
            this.EditBtn.Location = new System.Drawing.Point(140, 358);
            this.EditBtn.Size = new System.Drawing.Size(120, 28);
            this.EditBtn.Text = "Изменить";
            this.EditBtn.UseVisualStyleBackColor = true;
            this.EditBtn.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.EditBtn.Click += this.EditBtn_Click;
            // 
            // ExitBtn
            // 
            this.ExitBtn.Location = new System.Drawing.Point(300, 358);
            this.ExitBtn.Size = new System.Drawing.Size(120, 28);
            this.ExitBtn.Text = "Выйти";
            this.ExitBtn.UseVisualStyleBackColor = true;
            this.ExitBtn.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.ExitBtn.Click += this.ExitBtn_Click;
            this.Controls.Add(this.TitleLbl);
            this.Controls.Add(this.ProdLbl);
            this.Controls.Add(this.AttachedGrid);
            this.Controls.Add(this.EditBtn);
            this.Controls.Add(this.ExitBtn);
            // 
            // AttachedProductFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 400);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Name = "AttachedProductFrm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Рекомендации товаров";
            this.MinimumSize = new System.Drawing.Size(500, 300);
            this.Load += this.AttachedProductFrm_Load;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label TitleLbl;
        private System.Windows.Forms.Label ProdLbl;
        private System.Windows.Forms.DataGridView AttachedGrid;
        private System.Windows.Forms.Button EditBtn;
        private System.Windows.Forms.Button ExitBtn;
    }
}
