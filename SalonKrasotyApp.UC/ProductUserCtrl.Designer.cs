namespace SalonKrasotyApp
{
    partial class ProductUserCtrl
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
            this.ProductPic = new System.Windows.Forms.PictureBox();
            this.TitleLbl = new System.Windows.Forms.Label();
            this.DescriptionTxt = new System.Windows.Forms.TextBox();
            this.ManufacturerLbl = new System.Windows.Forms.Label();
            this.CostLbl = new System.Windows.Forms.Label();
            this.SummaLbl = new System.Windows.Forms.Label();
            this.ActivePic = new System.Windows.Forms.PictureBox();
            this.SalesBtn = new System.Windows.Forms.Button();
            this.DeleteBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.ProductPic)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ActivePic)).BeginInit();
            this.SuspendLayout();
            // 
            // ProductPic
            // 
            this.ProductPic.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ProductPic.Location = new System.Drawing.Point(3, 2);
            this.ProductPic.Name = "ProductPic";
            this.ProductPic.Size = new System.Drawing.Size(70, 70);
            this.ProductPic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.ProductPic.TabIndex = 0;
            this.ProductPic.TabStop = false;
            // 
            // TitleLbl
            // 
            this.TitleLbl.Location = new System.Drawing.Point(82, 4);
            this.TitleLbl.Name = "TitleLbl";
            this.TitleLbl.Size = new System.Drawing.Size(470, 16);
            this.TitleLbl.TabIndex = 1;
            this.TitleLbl.Text = "Наименование товара";
            // 
            // DescriptionTxt
            // 
            this.DescriptionTxt.BackColor = System.Drawing.Color.White;
            this.DescriptionTxt.Location = new System.Drawing.Point(82, 22);
            this.DescriptionTxt.Multiline = true;
            this.DescriptionTxt.Name = "DescriptionTxt";
            this.DescriptionTxt.ReadOnly = true;
            this.DescriptionTxt.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.DescriptionTxt.Size = new System.Drawing.Size(470, 28);
            this.DescriptionTxt.TabIndex = 2;
            this.DescriptionTxt.Text = "Описание товара";
            // 
            // ManufacturerLbl
            // 
            this.ManufacturerLbl.Location = new System.Drawing.Point(82, 54);
            this.ManufacturerLbl.Name = "ManufacturerLbl";
            this.ManufacturerLbl.Size = new System.Drawing.Size(470, 16);
            this.ManufacturerLbl.TabIndex = 3;
            this.ManufacturerLbl.Text = "Производитель";
            // 
            // CostLbl
            // 
            this.CostLbl.Location = new System.Drawing.Point(565, 6);
            this.CostLbl.Name = "CostLbl";
            this.CostLbl.Size = new System.Drawing.Size(135, 16);
            this.CostLbl.TabIndex = 4;
            this.CostLbl.Text = "Цена товара";
            // 
            // SummaLbl
            // 
            this.SummaLbl.Location = new System.Drawing.Point(565, 26);
            this.SummaLbl.Name = "SummaLbl";
            this.SummaLbl.Size = new System.Drawing.Size(135, 16);
            this.SummaLbl.TabIndex = 5;
            this.SummaLbl.Text = "Продажи товара";
            // 
            // ActivePic
            // 
            this.ActivePic.Location = new System.Drawing.Point(704, 4);
            this.ActivePic.Name = "ActivePic";
            this.ActivePic.Size = new System.Drawing.Size(20, 20);
            this.ActivePic.TabIndex = 6;
            this.ActivePic.TabStop = false;
            // 
            // SalesBtn
            // 
            this.SalesBtn.Location = new System.Drawing.Point(565, 46);
            this.SalesBtn.Name = "SalesBtn";
            this.SalesBtn.Size = new System.Drawing.Size(75, 22);
            this.SalesBtn.TabIndex = 7;
            this.SalesBtn.Text = "Продажи";
            this.SalesBtn.UseVisualStyleBackColor = true;
            // 
            // DeleteBtn
            // 
            this.DeleteBtn.Location = new System.Drawing.Point(646, 46);
            this.DeleteBtn.Name = "DeleteBtn";
            this.DeleteBtn.Size = new System.Drawing.Size(75, 22);
            this.DeleteBtn.TabIndex = 8;
            this.DeleteBtn.Text = "Удалить";
            this.DeleteBtn.UseVisualStyleBackColor = true;
            // 
            // ProductUserCtrl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.ProductPic);
            this.Controls.Add(this.TitleLbl);
            this.Controls.Add(this.DescriptionTxt);
            this.Controls.Add(this.ManufacturerLbl);
            this.Controls.Add(this.CostLbl);
            this.Controls.Add(this.SummaLbl);
            this.Controls.Add(this.ActivePic);
            this.Controls.Add(this.SalesBtn);
            this.Controls.Add(this.DeleteBtn);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Name = "ProductUserCtrl";
            this.Size = new System.Drawing.Size(730, 81);
            ((System.ComponentModel.ISupportInitialize)(this.ProductPic)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ActivePic)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox ProductPic;
        private System.Windows.Forms.Label TitleLbl;
        private System.Windows.Forms.TextBox DescriptionTxt;
        private System.Windows.Forms.Label ManufacturerLbl;
        private System.Windows.Forms.Label CostLbl;
        private System.Windows.Forms.Label SummaLbl;
        private System.Windows.Forms.PictureBox ActivePic;
        private System.Windows.Forms.Button SalesBtn;
        private System.Windows.Forms.Button DeleteBtn;
    }
}
