using System;
using System.Windows.Forms;
using ModelEF;

namespace SalonKrasotyApp
{
    /// <summary>Форма добавления / изменения продажи товара.</summary>
    public partial class AddEditSaleFrm : Form
    {
        public Product prd;
        /// <summary>Редактируемая продажа. Если null — добавляется новая.</summary>
        public ProductSale sale = null;

        public AddEditSaleFrm()
        {
            InitializeComponent();
            if (Program.AppIcon != null) Icon = Program.AppIcon;
        }

        private void AddEditSaleFrm_Load(object sender, EventArgs e)
        {
            ProdLbl.Text = prd.Title;
            if (sale == null)
            {
                Text = "Добавление продажи";
                DatePick.Value = DateTime.Now;
                QuantityNum.Value = 1;
            }
            else
            {
                Text = "Изменение продажи";
                DatePick.Value = sale.SaleDate;
                QuantityNum.Value = sale.Quantity;
            }
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            if (DatePick.Value > DateTime.Now.AddMinutes(1))
            {
                MessageBox.Show("Дата продажи не может быть в будущем!", "Проверка данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (sale == null)
                {
                    ProductSale s = new ProductSale();
                    s.ProductID = prd.ID;
                    s.SaleDate = DatePick.Value;
                    s.Quantity = (int)QuantityNum.Value;
                    Program.db.ProductSale.Add(s);
                }
                else
                {
                    sale.SaleDate = DatePick.Value;
                    sale.Quantity = (int)QuantityNum.Value;
                }
                Program.db.SaveChanges();
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Program.ResetDb();
            }
        }
    }
}
