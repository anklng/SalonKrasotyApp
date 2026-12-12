using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ModelEF;

namespace SalonKrasotyApp
{
    /// <summary>
    /// Главная форма. Способ разработки «UserControls» (раздел 3.7 учебника).
    /// </summary>
    public partial class MainFrm : Form
    {
        // коллекция ID выбранных товаров (листинг 3.56) — статическая и открытая, доступна всем формам и ПЭУ
        static public List<int> lstSelectedIdData = new List<int>();

        // коллекция всех объектов типа ProductUserCtrl после фильтрации/поиска/сортировки
        List<ProductUserCtrl> lstFormatData = new List<ProductUserCtrl>();

        // ---- параметры постраничного показа (3.7.7) ----
        int nDataInPage = 20;
        int nPageCurrent = 1;
        int nPageAll = 1;
        int nPageFirst = 1;

        bool isLoading = true;

        public MainFrm()
        {
            InitializeComponent();
            if (Program.AppIcon != null) Icon = Program.AppIcon;
        }

        // ======================= Загрузка формы (листинги 3.42, 3.51) =======================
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
            // подготавливаем данные для показа
            Podgotovka();
        }

        // ============== Подготовка данных: фильтрация, поиск, сортировка (листинги 3.52, 3.60) ==============
        /// <param name="keepPage">true — после изменения данных остаться на текущей странице</param>
        public void Podgotovka(bool keepPage = false)
        {
            string filtr = FiltrCmb.Text;
            string search = SearchTxt.Text.Trim();
            string sort = SortCmb.Text;

            // освобождаем прежние плитки (они содержат изображения)
            ProductFlowPnl.Controls.Clear();
            foreach (ProductUserCtrl old in lstFormatData) old.Dispose();
            lstFormatData.Clear();

            // создаём пользовательские ЭУ: для каждого объекта Product — свой ПЭУ
            foreach (Product prd in Program.db.Product.ToList())
            {
                ProductUserCtrl puc = new ProductUserCtrl(prd);
                // подключаем обработчик события Notify (листинг 3.55)
                puc.Notify += ProductNotify;
                lstFormatData.Add(puc);
            }

            // фильтрация по производителю
            if (filtr != "Все производители" && filtr != "")
            {
                lstFormatData = lstFormatData.Where(p => p.Manufacturer == filtr).ToList();
            }

            // поиск по заданной строке (без учёта регистра)
            if (search != "")
            {
                lstFormatData = lstFormatData
                    .Where(p => p.Title.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();
            }

            // сортировка (название товара в ПЭУ содержит « (N)» — для сортировки берём как есть)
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

            // ---------- значения для постраничного показа (листинг 3.60) ----------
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

            // показ данных текущей страницы и кнопок страниц
            ShowData();
            ShowButtons(nPageFirst, nPageCurrent);
            UpdateSelectionButtons();
        }

        // ============== Показ выбранной страницы (листинг 3.61) ==============
        private void ShowData()
        {
            int nDataMax = lstFormatData.Count;
            int beginProdNumber = (nPageCurrent - 1) * nDataInPage;
            int endProdNumber = beginProdNumber + nDataInPage;
            if (endProdNumber > nDataMax) endProdNumber = nDataMax;

            // очищаем контейнер и заполняем его плитками текущей страницы
            ProductFlowPnl.Controls.Clear();
            for (int j = beginProdNumber; j < endProdNumber; j++)
            {
                ProductFlowPnl.Controls.Add(lstFormatData[j]);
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

        // ============== Кнопки перехода по страницам: < 1 2 3 4 > ==============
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

        // ======================= Фильтрация, поиск, сортировка =======================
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

        /// <summary>Кнопки групповых операций видны, только если выбран хотя бы один товар.</summary>
        private void UpdateSelectionButtons()
        {
            bool any = lstSelectedIdData.Count > 0;
            CostChangeBtn.Visible = any;
            AttachedProductBtn.Visible = any;
        }

        // ======================= Добавление товара (листинг 3.53) =======================
        private void AddProductBtn_Click(object sender, EventArgs e)
        {
            AddEditProductFrm form = new AddEditProductFrm();
            form.prod = null;
            DialogResult dr = form.ShowDialog();
            if (dr == DialogResult.OK)
            {
                Podgotovka();
            }
        }

        // ======================= Обработчик событий Notify от ПЭУ (листинги 3.54, 3.57, 3.59) =======================
        private void ProductNotify(string message, int id)
        {
            // операция изменения товара — если выполнен щелчок левой клавишей мыши
            if (message == "изменить")
            {
                // показываем окно «Изменение товара»; ищем товар, по которому выполнен щелчок
                Product prod = Program.db.Product.Find(id);
                AddEditProductFrm form = new AddEditProductFrm();
                form.prod = prod;
                DialogResult dr = form.ShowDialog();
                if (dr == DialogResult.OK)
                {
                    Podgotovka(true);
                }
                return;
            }

            // операция удаления — если нажата кнопка «Удалить» в ПЭУ
            if (message == "удалить")
            {
                Product prod = Program.db.Product.Find(id);
                string str = $"Вы действительно хотите удалить - {prod.Title}";
                DialogResult dr = MessageBox.Show(str, "Удаление товара",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (dr == DialogResult.Yes)
                {
                    // проверяем — есть ли данные о продажах товара?
                    if (prod.ProductSale.Count > 0)
                    {
                        MessageBox.Show("Данный товар удалить нельзя, так как есть данные о продажах!",
                            "Удаление товара", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    try
                    {
                        // убираем связи «рекомендуемые товары» (сами рекомендуемые товары НЕ удаляем!)
                        prod.Product1.Clear();
                        prod.Product2.Clear();
                        // удаляем товар из коллекции
                        Program.db.Product.Remove(prod);
                        Program.db.SaveChanges();
                        // если товар был выбран — убираем из списка выбранных
                        lstSelectedIdData.Remove(id);
                        MessageBox.Show($"Товар - {prod.Title} успешно удален!", "Удаление товара",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Podgotovka(true);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Произошла ошибка - " + ex.Message, "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Program.ResetDb();
                    }
                }
                return;
            }

            // если нажата правая клавиша мыши — товар выбран (листинг 3.57)
            if (message == "выбрать")
            {
                UpdateSelectionButtons();
                return;
            }

            // если нажата кнопка «Продажи» (листинг 3.59)
            if (message == "продажи")
            {
                // ищем в модели объект Product с переданным ID
                Product prod = Program.db.Product.Find(id);
                // показываем форму для работы с данными о продажах
                ProductSalesFrm form = new ProductSalesFrm();
                form.prd = prod;
                form.ShowDialog();
                // сумма продаж могла измениться
                Podgotovka(true);
                return;
            }
        }

        // ======================= Групповое изменение стоимости (3.7.4) =======================
        private void CostChangeBtn_Click(object sender, EventArgs e)
        {
            CostChangeFrm frm = new CostChangeFrm();
            frm.ProductIds = new List<int>(lstSelectedIdData);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Podgotovka(true);
            }
        }

        // ======================= Рекомендуемые товары (листинг 3.58) =======================
        private void AttachedProductBtn_Click(object sender, EventArgs e)
        {
            if (lstSelectedIdData.Count == 0) return;
            // определяем ID первого выбранного товара
            int id = lstSelectedIdData[0];
            // ищем объект Product с таким ID
            Product prod = Program.db.Product.Find(id);
            // показываем форму для работы с рекомендуемыми товарами
            AttachedProductFrm form = new AttachedProductFrm();
            form.prd = prod;
            form.ShowDialog();
            if (form.Changed)
            {
                // если данные изменились — перерисовываем ПЭУ
                Podgotovka(true);
            }
        }
    }
}
