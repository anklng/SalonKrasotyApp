namespace SalonKrasotyApp
{
    partial class AddEditAttachedFrm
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
            this.InfoLbl = new System.Windows.Forms.Label();
            this.ProdLbl = new System.Windows.Forms.Label();
            this.ProductList = new System.Windows.Forms.CheckedListBox();
            this.SaveBtn = new System.Windows.Forms.Button();
            this.CancelBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // InfoLbl
            // 
            this.InfoLbl.AutoSize = false;
            this.InfoLbl.Location = new System.Drawing.Point(12, 10);
            this.InfoLbl.Text = "Отметьте товары, которые рекомендуются вместе с товаром:";
            this.InfoLbl.Size = new System.Drawing.Size(416, 16);
            // 
            // ProdLbl
            // 
            this.ProdLbl.AutoSize = false;
            this.ProdLbl.Location = new System.Drawing.Point(12, 30);
            this.ProdLbl.Text = "";
            this.ProdLbl.Size = new System.Drawing.Size(416, 16);
            this.ProdLbl.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            // 
            // ProductList
            // 
            this.ProductList.CheckOnClick = true;
            this.ProductList.FormattingEnabled = true;
            this.ProductList.Location = new System.Drawing.Point(12, 56);
            this.ProductList.Size = new System.Drawing.Size(416, 319);
            this.ProductList.HorizontalScrollbar = true;
            // 
            // SaveBtn
            // 
            this.SaveBtn.Location = new System.Drawing.Point(110, 390);
            this.SaveBtn.Size = new System.Drawing.Size(110, 30);
            this.SaveBtn.Text = "Сохранить";
            this.SaveBtn.UseVisualStyleBackColor = true;
            this.SaveBtn.Click += this.SaveBtn_Click;
            // 
            // CancelBtn
            // 
            this.CancelBtn.Location = new System.Drawing.Point(230, 390);
            this.CancelBtn.Size = new System.Drawing.Size(110, 30);
            this.CancelBtn.Text = "Отмена";
            this.CancelBtn.UseVisualStyleBackColor = true;
            this.CancelBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Controls.Add(this.InfoLbl);
            this.Controls.Add(this.ProdLbl);
            this.Controls.Add(this.ProductList);
            this.Controls.Add(this.SaveBtn);
            this.Controls.Add(this.CancelBtn);
            // 
            // AddEditAttachedFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(440, 432);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Name = "AddEditAttachedFrm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Изменение рекомендуемых товаров";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.CancelButton = this.CancelBtn;
            this.Load += this.AddEditAttachedFrm_Load;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label InfoLbl;
        private System.Windows.Forms.Label ProdLbl;
        private System.Windows.Forms.CheckedListBox ProductList;
        private System.Windows.Forms.Button SaveBtn;
        private System.Windows.Forms.Button CancelBtn;
    }
}
