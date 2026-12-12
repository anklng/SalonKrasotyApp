namespace SalonKrasotyApp
{
    partial class MainFrm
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
            this.components = new System.ComponentModel.Container();
            this.TitleLbl = new System.Windows.Forms.Label();
            this.SearchLbl = new System.Windows.Forms.Label();
            this.SearchTxt = new System.Windows.Forms.TextBox();
            this.SortLbl = new System.Windows.Forms.Label();
            this.SortCmb = new System.Windows.Forms.ComboBox();
            this.DownChk = new System.Windows.Forms.CheckBox();
            this.FiltrLbl = new System.Windows.Forms.Label();
            this.FiltrCmb = new System.Windows.Forms.ComboBox();
            this.newProductDataGridView = new System.Windows.Forms.DataGridView();
            this.RangeLbl = new System.Windows.Forms.Label();
            this.PagePnl = new System.Windows.Forms.FlowLayoutPanel();
            this.AddProductBtn = new System.Windows.Forms.Button();
            this.EditBtn = new System.Windows.Forms.Button();
            this.DeleteBtn = new System.Windows.Forms.Button();
            this.SalesBtn = new System.Windows.Forms.Button();
            this.AttachedProductBtn = new System.Windows.Forms.Button();
            this.CostChangeBtn = new System.Windows.Forms.Button();
            this.newProductBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.newProductBindingSource.DataSource = typeof(SalonKrasotyApp.NewProduct);
            this.SuspendLayout();
            // 
            // TitleLbl
            // 
            this.TitleLbl.AutoSize = false;
            this.TitleLbl.Location = new System.Drawing.Point(12, 6);
            this.TitleLbl.Text = "Товары салона красоты";
            this.TitleLbl.Size = new System.Drawing.Size(760, 28);
            this.TitleLbl.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.TitleLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.TitleLbl.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // 
            // SearchLbl
            // 
            this.SearchLbl.AutoSize = true;
            this.SearchLbl.Location = new System.Drawing.Point(12, 42);
            this.SearchLbl.Text = "Поиск";
            // 
            // SearchTxt
            // 
            this.SearchTxt.Location = new System.Drawing.Point(12, 58);
            this.SearchTxt.Size = new System.Drawing.Size(200, 21);
            this.SearchTxt.TextChanged += this.SearchTxt_TextChanged;
            // 
            // SortLbl
            // 
            this.SortLbl.AutoSize = true;
            this.SortLbl.Location = new System.Drawing.Point(240, 42);
            this.SortLbl.Text = "Сортировка";
            // 
            // SortCmb
            // 
            this.SortCmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.SortCmb.FormattingEnabled = true;
            this.SortCmb.Location = new System.Drawing.Point(240, 58);
            this.SortCmb.Size = new System.Drawing.Size(170, 21);
            this.SortCmb.Items.AddRange(new object[] { "Без сортировки", "Название", "Стоимость" });
            this.SortCmb.SelectedIndexChanged += this.SortCmb_SelectedIndexChanged;
            // 
            // DownChk
            // 
            this.DownChk.AutoSize = true;
            this.DownChk.Location = new System.Drawing.Point(420, 60);
            this.DownChk.Text = "убывание";
            this.DownChk.UseVisualStyleBackColor = true;
            this.DownChk.CheckedChanged += this.DownChk_CheckedChanged;
            // 
            // FiltrLbl
            // 
            this.FiltrLbl.AutoSize = true;
            this.FiltrLbl.Location = new System.Drawing.Point(560, 42);
            this.FiltrLbl.Text = "Фильтрация";
            // 
            // FiltrCmb
            // 
            this.FiltrCmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.FiltrCmb.FormattingEnabled = true;
            this.FiltrCmb.Location = new System.Drawing.Point(560, 58);
            this.FiltrCmb.Size = new System.Drawing.Size(212, 21);
            this.FiltrCmb.SelectedIndexChanged += this.FiltrCmb_SelectedIndexChanged;
            // 
            // newProductDataGridView
            // 
            this.newProductDataGridView.AllowUserToAddRows = false;
            this.newProductDataGridView.AllowUserToDeleteRows = false;
            this.newProductDataGridView.ReadOnly = true;
            this.newProductDataGridView.BackgroundColor = System.Drawing.SystemColors.AppWorkspace;
            this.newProductDataGridView.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.newProductDataGridView.Location = new System.Drawing.Point(12, 90);
            this.newProductDataGridView.Size = new System.Drawing.Size(760, 366);
            this.newProductDataGridView.RowHeadersVisible = false;
            this.newProductDataGridView.MultiSelect = true;
            this.newProductDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.newProductDataGridView.DataSource = this.newProductBindingSource;
            this.newProductDataGridView.CellFormatting += this.newProductDataGridView_CellFormatting;
            this.newProductDataGridView.DataError += this.newProductDataGridView_DataError;
            this.newProductDataGridView.SelectionChanged += this.newProductDataGridView_SelectionChanged;
            // 
            // RangeLbl
            // 
            this.RangeLbl.AutoSize = true;
            this.RangeLbl.Location = new System.Drawing.Point(12, 468);
            this.RangeLbl.Text = "Всего товаров";
            this.RangeLbl.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            // 
            // PagePnl
            // 
            this.PagePnl.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.PagePnl.Location = new System.Drawing.Point(432, 462);
            this.PagePnl.Size = new System.Drawing.Size(340, 30);
            this.PagePnl.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            // 
            // AddProductBtn
            // 
            this.AddProductBtn.Location = new System.Drawing.Point(12, 500);
            this.AddProductBtn.Size = new System.Drawing.Size(108, 28);
            this.AddProductBtn.Text = "Добавить товар";
            this.AddProductBtn.UseVisualStyleBackColor = true;
            this.AddProductBtn.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.AddProductBtn.Click += this.AddProductBtn_Click;
            // 
            // EditBtn
            // 
            this.EditBtn.Location = new System.Drawing.Point(126, 500);
            this.EditBtn.Size = new System.Drawing.Size(108, 28);
            this.EditBtn.Text = "Изменить товар";
            this.EditBtn.UseVisualStyleBackColor = true;
            this.EditBtn.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.EditBtn.Click += this.EditBtn_Click;
            // 
            // DeleteBtn
            // 
            this.DeleteBtn.Location = new System.Drawing.Point(240, 500);
            this.DeleteBtn.Size = new System.Drawing.Size(108, 28);
            this.DeleteBtn.Text = "Удалить товар";
            this.DeleteBtn.UseVisualStyleBackColor = true;
            this.DeleteBtn.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.DeleteBtn.Click += this.DeleteBtn_Click;
            // 
            // SalesBtn
            // 
            this.SalesBtn.Location = new System.Drawing.Point(354, 500);
            this.SalesBtn.Size = new System.Drawing.Size(108, 28);
            this.SalesBtn.Text = "Продажи товара";
            this.SalesBtn.UseVisualStyleBackColor = true;
            this.SalesBtn.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.SalesBtn.Click += this.SalesBtn_Click;
            // 
            // AttachedProductBtn
            // 
            this.AttachedProductBtn.Location = new System.Drawing.Point(468, 500);
            this.AttachedProductBtn.Size = new System.Drawing.Size(140, 28);
            this.AttachedProductBtn.Text = "Рекомендуемые товары";
            this.AttachedProductBtn.UseVisualStyleBackColor = true;
            this.AttachedProductBtn.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.AttachedProductBtn.Click += this.AttachedProductBtn_Click;
            // 
            // CostChangeBtn
            // 
            this.CostChangeBtn.Location = new System.Drawing.Point(614, 500);
            this.CostChangeBtn.Size = new System.Drawing.Size(158, 28);
            this.CostChangeBtn.Text = "Изменить стоимость на ...";
            this.CostChangeBtn.UseVisualStyleBackColor = true;
            this.CostChangeBtn.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.CostChangeBtn.Visible = false;
            this.CostChangeBtn.Click += this.CostChangeBtn_Click;
            this.Controls.Add(this.TitleLbl);
            this.Controls.Add(this.SearchLbl);
            this.Controls.Add(this.SearchTxt);
            this.Controls.Add(this.SortLbl);
            this.Controls.Add(this.SortCmb);
            this.Controls.Add(this.DownChk);
            this.Controls.Add(this.FiltrLbl);
            this.Controls.Add(this.FiltrCmb);
            this.Controls.Add(this.newProductDataGridView);
            this.Controls.Add(this.RangeLbl);
            this.Controls.Add(this.PagePnl);
            this.Controls.Add(this.AddProductBtn);
            this.Controls.Add(this.EditBtn);
            this.Controls.Add(this.DeleteBtn);
            this.Controls.Add(this.SalesBtn);
            this.Controls.Add(this.AttachedProductBtn);
            this.Controls.Add(this.CostChangeBtn);
            // 
            // MainFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 540);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Name = "MainFrm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Информационная система «Салон красоты»";
            this.MinimumSize = new System.Drawing.Size(800, 579);
            this.Load += this.MainFrm_Load;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label TitleLbl;
        private System.Windows.Forms.Label SearchLbl;
        private System.Windows.Forms.TextBox SearchTxt;
        private System.Windows.Forms.Label SortLbl;
        private System.Windows.Forms.ComboBox SortCmb;
        private System.Windows.Forms.CheckBox DownChk;
        private System.Windows.Forms.Label FiltrLbl;
        private System.Windows.Forms.ComboBox FiltrCmb;
        private System.Windows.Forms.DataGridView newProductDataGridView;
        private System.Windows.Forms.Label RangeLbl;
        private System.Windows.Forms.FlowLayoutPanel PagePnl;
        private System.Windows.Forms.Button AddProductBtn;
        private System.Windows.Forms.Button EditBtn;
        private System.Windows.Forms.Button DeleteBtn;
        private System.Windows.Forms.Button SalesBtn;
        private System.Windows.Forms.Button AttachedProductBtn;
        private System.Windows.Forms.Button CostChangeBtn;
        private System.Windows.Forms.BindingSource newProductBindingSource;
    }
}
