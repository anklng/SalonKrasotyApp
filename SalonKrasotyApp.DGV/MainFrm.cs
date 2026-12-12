using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ModelEF;
namespace SalonKrasotyApp
{
    public partial class MainFrm : Form
    {
        List<NewProduct> lstFormatData = new List<NewProduct>();
        int nDataInPage = 20;   
        int nPageCurrent = 1;   
        int nPageAll = 1;       
        int nPageFirst = 1;     
        bool isLoading = true; 
        public MainFrm()
        {
            InitializeComponent();
            ConfigureGrid();
            if (Program.AppIcon != null) Icon = Program.AppIcon;
        }
        private void ConfigureGrid()
        {
            var g = newProductDataGridView;
            g.AutoGenerateColumns = false;
            g.Columns.Clear();             
            g.RowTemplate.Height = 60;     
            g.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ID", HeaderText = "ID", Width = 40 });
            g.Columns.Add(new DataGridViewImageColumn
            {
                DataPropertyName = "Picture", HeaderText = "Изображение", Width = 80,
                ImageLayout = DataGridViewImageCellLayout.Zoom
            });
            g.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Title", HeaderText = "Название", Width = 190 });
            g.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DopProducts", HeaderText = "Доп. товары", Width = 55 });
            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Description", HeaderText = "Описание", Width = 150,
                DefaultCellStyle = new DataGridViewCellStyle { WrapMode = DataGridViewTriState.True }
            });
            g.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Manufacturer", HeaderText = "Производитель", Width = 100 });
            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Cost", HeaderText = "Цена", Width = 70,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });
            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SummaSale", HeaderText = "Сумма продаж", Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });
            g.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "IsActive", HeaderText = "IsActive", Visible = false });
        }
        private void MainFrm_Load(object sender, EventArgs e)
        {
            SortCmb.SelectedIndex = 0;
            List<string> lstFiltr = Program.db.Manufacturer
                                       .Select(a => a.Name)
                                       .OrderBy(s => s)
                                       .ToList();
            lstFiltr.Insert(0, "Все производители");
            FiltrCmb.DataSource = lstFiltr;
            FiltrCmb.SelectedIndex = 0;
            isLoading = false;
            Podgotovka();
        }
        public void Podgotovka(bool keepPage = false)
        {
            string filtr = FiltrCmb.Text;
            string search = SearchTxt.Text.Trim();
            string sort = SortCmb.Text;

            
            lstFormatData.Clear();
            
            foreach (Product prd in Program.db.Product.ToList())
            {
                NewProduct newPrd = new NewProduct(prd);
                lstFormatData.Add(newPrd);
            }

            
            if (filtr != "Все производители" && filtr != "")
            {
                lstFormatData = lstFormatData.Where(p => p.Manufacturer == filtr).ToList();
            }

            
            if (search != "")
            {
                lstFormatData = lstFormatData
                    .Where(p => p.Title.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();
            }

            
            if (sort != "Без сортировки")
            {
                if (sort == "Название")
                {
                    if (!DownChk.Checked)
                        lstFormatData = lstFormatData.OrderBy(p => p.Title).ToList();
                    else
                        lstFormatData = lstFormatData.OrderByDescending(p => p.Title).ToList();
                }
                if (sort == "Стоимость")
                {
                    if (!DownChk.Checked)
                        lstFormatData = lstFormatData.OrderBy(p => p.Cost).ToList();
                    else
                        lstFormatData = lstFormatData.OrderByDescending(p => p.Cost).ToList();
                }
            }

            
            int oldPage = nPageCurrent;
            nPageCurrent = 1;
            nPageFirst = 1;
           
            nPageAll = lstFormatData.Count / nDataInPage;
            if (nPageAll * nDataInPage < lstFormatData.Count) nPageAll++;
            if (nPageAll == 0) nPageAll = 1;
            if (keepPage)
            {
                nPageCurrent = Math.Min(oldPage, nPageAll);
                if (nPageCurrent > nPageFirst + 3) nPageFirst = nPageCurrent - 3;
            }

            
            ShowData();
            ShowButtons(nPageFirst, nPageCurrent);
        }

        
        private void ShowData()
        {
            
            int nDataMax = lstFormatData.Count;
            
            int beginProdNumber = (nPageCurrent - 1) * nDataInPage;
            int endProdNumber = beginProdNumber + nDataInPage;
            if (endProdNumber > nDataMax) endProdNumber = nDataMax;

            
            newProductBindingSource.List.Clear();
            for (int j = beginProdNumber; j < endProdNumber; j++)
            {
                newProductBindingSource.List.Add(lstFormatData[j]);
            }

            if (nDataMax == 0)
            {
                RangeLbl.Text = "Товары не найдены.";
                if (SearchTxt.Text.Trim() != "")
                    RangeLbl.Text = "Строка «" + SearchTxt.Text.Trim() + "» нигде не найдена!";
            }
            else
            {
                RangeLbl.Text = $"Товары с {beginProdNumber + 1} по " +
                                $"{endProdNumber} (из всего {nDataMax})";
            }
        }

        
        private void ShowButtons(int first, int current)
        {
            PagePnl.Controls.Clear();
            PagePnl.Controls.Add(MakePageButton("<", () => GoToPage(nPageCurrent - 1), false));

            int last = Math.Min(first + 3, nPageAll);
            for (int i = first; i <= last; i++)
            {
                int n = i; 
                PagePnl.Controls.Add(MakePageButton(i.ToString(), () => GoToPage(n), i == current));
            }

            PagePnl.Controls.Add(MakePageButton(">", () => GoToPage(nPageCurrent + 1), false));
        }

        private Button MakePageButton(string text, Action onClick, bool isCurrent)
        {
            Button b = new Button();
            b.Text = text;
            b.Size = new Size(30, 24);
            b.Margin = new Padding(2);
            b.FlatStyle = FlatStyle.Flat;
            if (isCurrent)
            {
                
                b.BackColor = Color.LightSkyBlue;
                b.Font = new Font(b.Font, FontStyle.Bold);
            }
            b.Click += (s, e) => onClick();
            return b;
        }

        private void GoToPage(int n)
        {
            if (n < 1 || n > nPageAll || n == nPageCurrent) return;
            nPageCurrent = n;
            if (n < nPageFirst) nPageFirst = n;
            if (n > nPageFirst + 3) nPageFirst = n - 3;
            ShowData();
            ShowButtons(nPageFirst, nPageCurrent);
        }

        
        private void SearchTxt_TextChanged(object sender, EventArgs e)
        {
            if (!isLoading) Podgotovka();
        }

        private void SortCmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoading) Podgotovka();
        }

        private void DownChk_CheckedChanged(object sender, EventArgs e)
        {
            if (!isLoading) Podgotovka();
        }

        private void FiltrCmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoading) Podgotovka();
        }

        
        private void newProductDataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            
            if (e.RowIndex < 0) return;
            
            if (newProductDataGridView[8, e.RowIndex].Value == null) return;

            bool isactive = (bool)newProductDataGridView[8, e.RowIndex].Value;
            if (isactive == false)
            {
                
                e.CellStyle.BackColor = Color.LightGray;
            }
        }

        private void newProductDataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
           
            e.ThrowException = false;
        }

        private void newProductDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            
            CostChangeBtn.Visible = newProductDataGridView.SelectedRows.Count > 1;
        }

        
        private NewProduct GetCurrent()
        {
            NewProduct np = newProductBindingSource.Current as NewProduct;
            if (np == null)
                MessageBox.Show("Выберите товар в таблице.", "Салон красоты",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            return np;
        }

       
        private void AddProductBtn_Click(object sender, EventArgs e)
        {
            AddEditProductFrm frm = new AddEditProductFrm();
            frm.prod = null;
            if (frm.ShowDialog() == DialogResult.OK)
                Podgotovka();
        }

        
        private void EditBtn_Click(object sender, EventArgs e)
        {
            
            NewProduct newprod = GetCurrent();
            if (newprod == null) return;
            
            Product prod = Program.db.Product.Find(newprod.ID);
            AddEditProductFrm frm = new AddEditProductFrm();
            frm.prod = prod;
           
            DialogResult dr = frm.ShowDialog();
            if (dr == DialogResult.OK)
            {
                
                Podgotovka(true);
            }
        }

       
        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            NewProduct newprod = GetCurrent();
            if (newprod == null) return;
            Product prod = Program.db.Product.Find(newprod.ID);

            DialogResult dr = MessageBox.Show("Вы действительно хотите удалить товар - " + prod.Title,
                "Удаление товара", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr != DialogResult.Yes) return;

            
            if (prod.ProductSale.Count > 0)
            {
                MessageBox.Show("Данный товар удалить нельзя, так как есть данные о продажах!",
                    "Удаление товара", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
               
                prod.Product1.Clear();
                prod.Product2.Clear();
                
                Program.db.Product.Remove(prod);
                
                Program.db.SaveChanges();
                
                Podgotovka(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить товар: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Program.ResetDb();
            }
        }

        
        private void CostChangeBtn_Click(object sender, EventArgs e)
        {
            CostChangeFrm frm = new CostChangeFrm();
            foreach (DataGridViewRow row in newProductDataGridView.SelectedRows)
            {
                NewProduct np = row.DataBoundItem as NewProduct;
                if (np != null) frm.ProductIds.Add(np.ID);
            }
            if (frm.ShowDialog() == DialogResult.OK)
                Podgotovka(true);
        }

       
        private void AttachedProductBtn_Click(object sender, EventArgs e)
        {
            
            NewProduct newprd = GetCurrent();
            if (newprd == null) return;
           
            Product prod = Program.db.Product.Find(newprd.ID);
           
            AttachedProductFrm form = new AttachedProductFrm();
            form.prd = prod;
            form.ShowDialog();
            if (form.Changed)
            {
                Podgotovka(true);
            }
        }

       
        private void SalesBtn_Click(object sender, EventArgs e)
        {
            NewProduct newprd = GetCurrent();
            if (newprd == null) return;
            Product prod = Program.db.Product.Find(newprd.ID);
            ProductSalesFrm form = new ProductSalesFrm();
            form.prd = prod;
            form.ShowDialog();
            
            Podgotovka(true);
        }
    }
}
