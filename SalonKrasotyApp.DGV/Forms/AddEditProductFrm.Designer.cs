namespace SalonKrasotyApp
{
    partial class AddEditProductFrm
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
            this.IdLbl = new System.Windows.Forms.Label();
            this.IdValueLbl = new System.Windows.Forms.Label();
            this.TitleLbl = new System.Windows.Forms.Label();
            this.TitleTxt = new System.Windows.Forms.TextBox();
            this.CostLbl = new System.Windows.Forms.Label();
            this.CostNum = new System.Windows.Forms.NumericUpDown();
            this.ManufacturerLbl = new System.Windows.Forms.Label();
            this.ManufacturerCmb = new System.Windows.Forms.ComboBox();
            this.DescriptionLbl = new System.Windows.Forms.Label();
            this.DescriptionTxt = new System.Windows.Forms.TextBox();
            this.IsActiveChk = new System.Windows.Forms.CheckBox();
            this.ProductPic = new System.Windows.Forms.PictureBox();
            this.ChoosePicBtn = new System.Windows.Forms.Button();
            this.SaveBtn = new System.Windows.Forms.Button();
            this.CancelBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // IdLbl
            // 
            this.IdLbl.AutoSize = true;
            this.IdLbl.Location = new System.Drawing.Point(12, 15);
            this.IdLbl.Text = "ID:";
            // 
            // IdValueLbl
            // 
            this.IdValueLbl.AutoSize = true;
            this.IdValueLbl.Location = new System.Drawing.Point(110, 15);
            this.IdValueLbl.Text = "0";
            this.IdValueLbl.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            // 
            // TitleLbl
            // 
            this.TitleLbl.AutoSize = true;
            this.TitleLbl.Location = new System.Drawing.Point(12, 45);
            this.TitleLbl.Text = "Название";
            // 
            // TitleTxt
            // 
            this.TitleTxt.Location = new System.Drawing.Point(110, 42);
            this.TitleTxt.Size = new System.Drawing.Size(270, 21);
            this.TitleTxt.MaxLength = 100;
            // 
            // CostLbl
            // 
            this.CostLbl.AutoSize = true;
            this.CostLbl.Location = new System.Drawing.Point(12, 75);
            this.CostLbl.Text = "Цена, руб.";
            // 
            // CostNum
            // 
            this.CostNum.Location = new System.Drawing.Point(110, 72);
            this.CostNum.Size = new System.Drawing.Size(120, 21);
            this.CostNum.DecimalPlaces = 2;
            this.CostNum.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            this.CostNum.ThousandsSeparator = true;
            // 
            // ManufacturerLbl
            // 
            this.ManufacturerLbl.AutoSize = true;
            this.ManufacturerLbl.Location = new System.Drawing.Point(12, 105);
            this.ManufacturerLbl.Text = "Производитель";
            // 
            // ManufacturerCmb
            // 
            this.ManufacturerCmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ManufacturerCmb.FormattingEnabled = true;
            this.ManufacturerCmb.Location = new System.Drawing.Point(110, 102);
            this.ManufacturerCmb.Size = new System.Drawing.Size(270, 21);
            // 
            // DescriptionLbl
            // 
            this.DescriptionLbl.AutoSize = true;
            this.DescriptionLbl.Location = new System.Drawing.Point(12, 135);
            this.DescriptionLbl.Text = "Описание";
            // 
            // DescriptionTxt
            // 
            this.DescriptionTxt.Location = new System.Drawing.Point(110, 132);
            this.DescriptionTxt.Size = new System.Drawing.Size(270, 110);
            this.DescriptionTxt.Multiline = true;
            this.DescriptionTxt.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            // 
            // IsActiveChk
            // 
            this.IsActiveChk.AutoSize = true;
            this.IsActiveChk.Location = new System.Drawing.Point(110, 252);
            this.IsActiveChk.Text = "Товар активен (продаётся)";
            this.IsActiveChk.UseVisualStyleBackColor = true;
            // 
            // ProductPic
            // 
            this.ProductPic.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ProductPic.Location = new System.Drawing.Point(395, 42);
            this.ProductPic.Size = new System.Drawing.Size(110, 110);
            this.ProductPic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.ProductPic.TabStop = false;
            // 
            // ChoosePicBtn
            // 
            this.ChoosePicBtn.Location = new System.Drawing.Point(395, 158);
            this.ChoosePicBtn.Size = new System.Drawing.Size(110, 26);
            this.ChoosePicBtn.Text = "Выбрать фото...";
            this.ChoosePicBtn.UseVisualStyleBackColor = true;
            this.ChoosePicBtn.Click += this.ChoosePicBtn_Click;
            // 
            // SaveBtn
            // 
            this.SaveBtn.Location = new System.Drawing.Point(110, 295);
            this.SaveBtn.Size = new System.Drawing.Size(110, 30);
            this.SaveBtn.Text = "Сохранить";
            this.SaveBtn.UseVisualStyleBackColor = true;
            this.SaveBtn.Click += this.SaveBtn_Click;
            // 
            // CancelBtn
            // 
            this.CancelBtn.Location = new System.Drawing.Point(240, 295);
            this.CancelBtn.Size = new System.Drawing.Size(110, 30);
            this.CancelBtn.Text = "Отмена";
            this.CancelBtn.UseVisualStyleBackColor = true;
            this.CancelBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Controls.Add(this.IdLbl);
            this.Controls.Add(this.IdValueLbl);
            this.Controls.Add(this.TitleLbl);
            this.Controls.Add(this.TitleTxt);
            this.Controls.Add(this.CostLbl);
            this.Controls.Add(this.CostNum);
            this.Controls.Add(this.ManufacturerLbl);
            this.Controls.Add(this.ManufacturerCmb);
            this.Controls.Add(this.DescriptionLbl);
            this.Controls.Add(this.DescriptionTxt);
            this.Controls.Add(this.IsActiveChk);
            this.Controls.Add(this.ProductPic);
            this.Controls.Add(this.ChoosePicBtn);
            this.Controls.Add(this.SaveBtn);
            this.Controls.Add(this.CancelBtn);
            // 
            // AddEditProductFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 345);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Name = "AddEditProductFrm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Товар";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.CancelButton = this.CancelBtn;
            this.Load += this.AddEditProductFrm_Load;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label IdLbl;
        private System.Windows.Forms.Label IdValueLbl;
        private System.Windows.Forms.Label TitleLbl;
        private System.Windows.Forms.TextBox TitleTxt;
        private System.Windows.Forms.Label CostLbl;
        private System.Windows.Forms.NumericUpDown CostNum;
        private System.Windows.Forms.Label ManufacturerLbl;
        private System.Windows.Forms.ComboBox ManufacturerCmb;
        private System.Windows.Forms.Label DescriptionLbl;
        private System.Windows.Forms.TextBox DescriptionTxt;
        private System.Windows.Forms.CheckBox IsActiveChk;
        private System.Windows.Forms.PictureBox ProductPic;
        private System.Windows.Forms.Button ChoosePicBtn;
        private System.Windows.Forms.Button SaveBtn;
        private System.Windows.Forms.Button CancelBtn;
    }
}
