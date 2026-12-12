using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ModelEF;

namespace SalonKrasotyApp
{
    /// <summary>Форма изменения списка рекомендуемых товаров (отметка галочками).</summary>
    public partial class AddEditAttachedFrm : Form
    {
        public Product prd;

        public AddEditAttachedFrm()
        {
            InitializeComponent();
            if (Program.AppIcon != null) Icon = Program.AppIcon;
        }

        private void AddEditAttachedFrm_Load(object sender, EventArgs e)
        {
            ProdLbl.Text = prd.Title;
            ProductList.DisplayMember = "Title";

            // все товары, кроме самого себя
            List<Product> all = Program.db.Product.Where(p => p.ID != prd.ID).OrderBy(p => p.Title).ToList();
            foreach (Product p in all)
            {
                bool isAttached = prd.Product1.Any(a => a.ID == p.ID);
                ProductList.Items.Add(p, isAttached);
            }
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < ProductList.Items.Count; i++)
                {
                    Product p = (Product)ProductList.Items[i];
                    bool isChecked = ProductList.GetItemChecked(i);
                    bool isAttached = prd.Product1.Any(a => a.ID == p.ID);

                    if (isChecked && !isAttached) prd.Product1.Add(p);
                    if (!isChecked && isAttached)
                        prd.Product1.Remove(prd.Product1.First(a => a.ID == p.ID));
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
