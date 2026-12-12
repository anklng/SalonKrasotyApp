namespace SalonKrasotyApp
{
    partial class AddEditSaleFrm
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
            this.DateLbl = new System.Windows.Forms.Label();
            this.DatePick = new System.Windows.Forms.DateTimePicker();
            this.QuantityLbl = new System.Windows.Forms.Label();
            this.QuantityNum = new System.Windows.Forms.NumericUpDown();
            this.SaveBtn = new System.Windows.Forms.Button();
            this.CancelBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ProdLbl
            // 
            this.ProdLbl.AutoSize = false;
            this.ProdLbl.Location = new System.Drawing.Point(12, 12);
            this.ProdLbl.Text = "";
            this.ProdLbl.Size = new System.Drawing.Size(336, 18);
            this.ProdLbl.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            // 
            // DateLbl
            // 
            this.DateLbl.AutoSize = true;
            this.DateLbl.Location = new System.Drawing.Point(12, 52);
            this.DateLbl.Text = "Дата и время";
            // 
            // DatePick
            // 
            this.DatePick.CustomFormat = "dd.MM.yyyy HH:mm";
            this.DatePick.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.DatePick.Location = new System.Drawing.Point(130, 48);
            this.DatePick.Size = new System.Drawing.Size(200, 21);
            // 
            // QuantityLbl
            // 
            this.QuantityLbl.AutoSize = true;
            this.QuantityLbl.Location = new System.Drawing.Point(12, 84);
            this.QuantityLbl.Text = "Количество";
            // 
            // QuantityNum
            // 
            this.QuantityNum.Location = new System.Drawing.Point(130, 80);
            this.QuantityNum.Size = new System.Drawing.Size(100, 21);
            this.QuantityNum.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.QuantityNum.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.QuantityNum.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // SaveBtn
            // 
            this.SaveBtn.Location = new System.Drawing.Point(70, 135);
            this.SaveBtn.Size = new System.Drawing.Size(100, 30);
            this.SaveBtn.Text = "Сохранить";
            this.SaveBtn.UseVisualStyleBackColor = true;
            this.SaveBtn.Click += this.SaveBtn_Click;
            // 
            // CancelBtn
            // 
            this.CancelBtn.Location = new System.Drawing.Point(190, 135);
            this.CancelBtn.Size = new System.Drawing.Size(100, 30);
            this.CancelBtn.Text = "Отмена";
            this.CancelBtn.UseVisualStyleBackColor = true;
            this.CancelBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Controls.Add(this.ProdLbl);
            this.Controls.Add(this.DateLbl);
            this.Controls.Add(this.DatePick);
            this.Controls.Add(this.QuantityLbl);
            this.Controls.Add(this.QuantityNum);
            this.Controls.Add(this.SaveBtn);
            this.Controls.Add(this.CancelBtn);
            // 
            // AddEditSaleFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(360, 185);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Name = "AddEditSaleFrm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Продажа товара";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.CancelButton = this.CancelBtn;
            this.Load += this.AddEditSaleFrm_Load;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label ProdLbl;
        private System.Windows.Forms.Label DateLbl;
        private System.Windows.Forms.DateTimePicker DatePick;
        private System.Windows.Forms.Label QuantityLbl;
        private System.Windows.Forms.NumericUpDown QuantityNum;
        private System.Windows.Forms.Button SaveBtn;
        private System.Windows.Forms.Button CancelBtn;
    }
}
