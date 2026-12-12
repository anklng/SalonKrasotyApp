namespace SalonKrasotyApp
{
    partial class ProductSalesFrm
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
            this.ProdLbl = new System.Windows.Forms.Label();
            this.SalesGrid = new System.Windows.Forms.DataGridView();
            this.AddBtn = new System.Windows.Forms.Button();
            this.EditBtn = new System.Windows.Forms.Button();
            this.DeleteBtn = new System.Windows.Forms.Button();
            this.CloseBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ProdLbl
            // 
            this.ProdLbl.AutoSize = false;
            this.ProdLbl.Location = new System.Drawing.Point(12, 10);
            this.ProdLbl.Text = "";
            this.ProdLbl.Size = new System.Drawing.Size(576, 20);
            this.ProdLbl.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            // 
            // SalesGrid
            // 
            this.SalesGrid.AllowUserToAddRows = false;
            this.SalesGrid.AllowUserToDeleteRows = false;
            this.SalesGrid.ReadOnly = true;
            this.SalesGrid.BackgroundColor = System.Drawing.SystemColors.Window;
            this.SalesGrid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.SalesGrid.Location = new System.Drawing.Point(12, 36);
            this.SalesGrid.Size = new System.Drawing.Size(576, 300);
            this.SalesGrid.RowHeadersVisible = false;
            this.SalesGrid.MultiSelect = false;
            this.SalesGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // AddBtn
            // 
            this.AddBtn.Location = new System.Drawing.Point(12, 350);
            this.AddBtn.Size = new System.Drawing.Size(100, 28);
            this.AddBtn.Text = "Добавить";
            this.AddBtn.UseVisualStyleBackColor = true;
            this.AddBtn.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.AddBtn.Click += this.AddBtn_Click;
            // 
            // EditBtn
            // 
            this.EditBtn.Location = new System.Drawing.Point(118, 350);
            this.EditBtn.Size = new System.Drawing.Size(100, 28);
            this.EditBtn.Text = "Изменить";
            this.EditBtn.UseVisualStyleBackColor = true;
            this.EditBtn.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.EditBtn.Click += this.EditBtn_Click;
            // 
            // DeleteBtn
            // 
            this.DeleteBtn.Location = new System.Drawing.Point(224, 350);
            this.DeleteBtn.Size = new System.Drawing.Size(100, 28);
            this.DeleteBtn.Text = "Удалить";
            this.DeleteBtn.UseVisualStyleBackColor = true;
            this.DeleteBtn.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.DeleteBtn.Click += this.DeleteBtn_Click;
            // 
            // CloseBtn
            // 
            this.CloseBtn.Location = new System.Drawing.Point(488, 350);
            this.CloseBtn.Size = new System.Drawing.Size(100, 28);
            this.CloseBtn.Text = "Закрыть";
            this.CloseBtn.UseVisualStyleBackColor = true;
            this.CloseBtn.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.CloseBtn.Click += this.CloseBtn_Click;
            this.Controls.Add(this.ProdLbl);
            this.Controls.Add(this.SalesGrid);
            this.Controls.Add(this.AddBtn);
            this.Controls.Add(this.EditBtn);
            this.Controls.Add(this.DeleteBtn);
            this.Controls.Add(this.CloseBtn);
            // 
            // ProductSalesFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 392);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Name = "ProductSalesFrm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Продажи товара";
            this.MinimumSize = new System.Drawing.Size(500, 300);
            this.Load += this.ProductSalesFrm_Load;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label ProdLbl;
        private System.Windows.Forms.DataGridView SalesGrid;
        private System.Windows.Forms.Button AddBtn;
        private System.Windows.Forms.Button EditBtn;
        private System.Windows.Forms.Button DeleteBtn;
        private System.Windows.Forms.Button CloseBtn;
    }
}
