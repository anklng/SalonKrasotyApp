using System;
using System.Linq;
using System.Windows.Forms;
using ModelEF;

namespace SalonKrasotyApp
{
    /// <summary>Форма показа продаж выбранного товара и выполнения операций CRUD с ними.</summary>
    public partial class ProductSalesFrm : Form
    {
        public Product prd;

        public ProductSalesFrm()
        {
            InitializeComponent();
            ConfigureGrid();
            if (Program.AppIcon != null) Icon = Program.AppIcon;
        }

        private void ConfigureGrid()
        {
            SalesGrid.AutoGenerateColumns = false;
            SalesGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ID", HeaderText = "ID", Width = 50 });
            SalesGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SaleDate", HeaderText = "Дата и время продажи", Width = 170,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy HH:mm" }
            });
            SalesGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "Количество", Width = 90 });
            SalesGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Sum", HeaderText = "Сумма, руб.", Width = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });
        }

        private void ProductSalesFrm_Load(object sender, EventArgs e)
        {
            ProdLbl.Text = "Продажи товара: " + prd.Title;
            ShowData();
        }

        private void ShowData()
        {
            decimal cost = prd.Cost;
            SalesGrid.DataSource = Program.db.ProductSale
                .Where(s => s.ProductID == prd.ID)
                .OrderByDescending(s => s.SaleDate)
                .ToList()
                .Select(s => new { s.ID, s.SaleDate, s.Quantity, Sum = s.Quantity * cost })
                .ToList();
        }

        /// <summary>Возвращает выбранную в таблице продажу или null.</summary>
        private ProductSale GetSelectedSale()
        {
            if (SalesGrid.CurrentRow == null) return null;
            int id = Convert.ToInt32(SalesGrid.CurrentRow.Cells[0].Value);
            return Program.db.ProductSale.Find(id);
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            AddEditSaleFrm form = new AddEditSaleFrm();
            form.prd = prd;
            form.sale = null;
            if (form.ShowDialog() == DialogResult.OK) ShowData();
        }

        private void EditBtn_Click(object sender, EventArgs e)
        {
            ProductSale sale = GetSelectedSale();
            if (sale == null)
            {
                MessageBox.Show("Выберите продажу в таблице.", "Продажи", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            AddEditSaleFrm form = new AddEditSaleFrm();
            form.prd = prd;
            form.sale = sale;
            if (form.ShowDialog() == DialogResult.OK) ShowData();
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            ProductSale sale = GetSelectedSale();
            if (sale == null)
            {
                MessageBox.Show("Выберите продажу в таблице.", "Продажи", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult dr = MessageBox.Show("Удалить выбранную продажу?", "Удаление продажи",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr != DialogResult.Yes) return;

            try
            {
                Program.db.ProductSale.Remove(sale);
                Program.db.SaveChanges();
                ShowData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Program.ResetDb();
            }
        }

        private void CloseBtn_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
