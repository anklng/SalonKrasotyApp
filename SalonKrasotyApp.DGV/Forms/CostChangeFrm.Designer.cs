namespace SalonKrasotyApp
{
    partial class CostChangeFrm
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
            this.DeltaLbl = new System.Windows.Forms.Label();
            this.DeltaNum = new System.Windows.Forms.NumericUpDown();
            this.HintLbl = new System.Windows.Forms.Label();
            this.ApplyBtn = new System.Windows.Forms.Button();
            this.CancelBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // InfoLbl
            // 
            this.InfoLbl.AutoSize = true;
            this.InfoLbl.Location = new System.Drawing.Point(12, 15);
            this.InfoLbl.Text = "Выбрано товаров: 0";
            this.InfoLbl.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            // 
            // DeltaLbl
            // 
            this.DeltaLbl.AutoSize = true;
            this.DeltaLbl.Location = new System.Drawing.Point(12, 50);
            this.DeltaLbl.Text = "Изменить стоимость на:";
            // 
            // DeltaNum
            // 
            this.DeltaNum.Location = new System.Drawing.Point(170, 47);
            this.DeltaNum.Size = new System.Drawing.Size(120, 21);
            this.DeltaNum.DecimalPlaces = 2;
            this.DeltaNum.Minimum = new decimal(new int[] { 1000000, 0, 0, -2147483648 });
            this.DeltaNum.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            // 
            // HintLbl
            // 
            this.HintLbl.AutoSize = false;
            this.HintLbl.Location = new System.Drawing.Point(12, 80);
            this.HintLbl.Text = "Положительное число — увеличить стоимость, отрицательное — уменьшить (в рублях).";
            this.HintLbl.Size = new System.Drawing.Size(336, 30);
            // 
            // ApplyBtn
            // 
            this.ApplyBtn.Location = new System.Drawing.Point(60, 125);
            this.ApplyBtn.Size = new System.Drawing.Size(110, 30);
            this.ApplyBtn.Text = "Применить";
            this.ApplyBtn.UseVisualStyleBackColor = true;
            this.ApplyBtn.Click += this.ApplyBtn_Click;
            // 
            // CancelBtn
            // 
            this.CancelBtn.Location = new System.Drawing.Point(190, 125);
            this.CancelBtn.Size = new System.Drawing.Size(110, 30);
            this.CancelBtn.Text = "Отмена";
            this.CancelBtn.UseVisualStyleBackColor = true;
            this.CancelBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Controls.Add(this.InfoLbl);
            this.Controls.Add(this.DeltaLbl);
            this.Controls.Add(this.DeltaNum);
            this.Controls.Add(this.HintLbl);
            this.Controls.Add(this.ApplyBtn);
            this.Controls.Add(this.CancelBtn);
            // 
            // CostChangeFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(360, 170);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Name = "CostChangeFrm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Изменение стоимости товаров";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.CancelButton = this.CancelBtn;
            this.Load += this.CostChangeFrm_Load;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label InfoLbl;
        private System.Windows.Forms.Label DeltaLbl;
        private System.Windows.Forms.NumericUpDown DeltaNum;
        private System.Windows.Forms.Label HintLbl;
        private System.Windows.Forms.Button ApplyBtn;
        private System.Windows.Forms.Button CancelBtn;
    }
}
