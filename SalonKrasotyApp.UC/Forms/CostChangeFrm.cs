using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ModelEF;

namespace SalonKrasotyApp
{
    /// <summary>Форма групповой операции «Изменить стоимость выбранных товаров на ...».</summary>
    public partial class CostChangeFrm : Form
    {
        /// <summary>ID товаров, стоимость которых нужно изменить.</summary>
        public List<int> ProductIds = new List<int>();

        public CostChangeFrm()
        {
            InitializeComponent();
            if (Program.AppIcon != null) Icon = Program.AppIcon;
        }

        private void CostChangeFrm_Load(object sender, EventArgs e)
        {
            InfoLbl.Text = "Выбрано товаров: " + ProductIds.Count;
        }

        private void ApplyBtn_Click(object sender, EventArgs e)
        {
            decimal delta = DeltaNum.Value;
            List<Product> products = Program.db.Product.Where(p => ProductIds.Contains(p.ID)).ToList();

            // стоимость не может стать отрицательной
            Product bad = products.FirstOrDefault(p => p.Cost + delta < 0);
            if (bad != null)
            {
                MessageBox.Show("Стоимость товара «" + bad.Title + "» станет отрицательной.\n" +
                                "Укажите другое значение.", "Проверка данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (Product p in products)
                p.Cost += delta;

            try
            {
                Program.db.SaveChanges();
                MessageBox.Show("Стоимость изменена у товаров: " + products.Count,
                    "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
