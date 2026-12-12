using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ModelEF;

namespace SalonKrasotyApp
{
    /// <summary>
    /// Пользовательский элемент управления (ПЭУ) — «плитка» товара (листинги 3.48–3.50 учебника).
    /// </summary>
    public partial class ProductUserCtrl : UserControl
    {
        // цвета фона
        private static readonly Color ColorNormal = Color.White;          // обычный товар
        private static readonly Color ColorInactive = Color.LightGray;    // товар не активен
        private static readonly Color ColorSelected = Color.LightSteelBlue; // товар выбран (правая кнопка мыши)

        private decimal _cost;
        private bool _isActive = true;

        public ProductUserCtrl()
        {
            InitializeComponent();
            HookMouseClick();
        }

        // ===================== 1. Описание свойств (листинг 3.48) =====================
        // 1. ID объекта
        public int ID { get; set; }

        // 2. название товара
        public string Title
        {
            get { return TitleLbl.Text; }
            set { TitleLbl.Text = value; }
        }

        // 3. описание товара
        public string Description
        {
            set { DescriptionTxt.Text = value; }
        }

        // 4. стоимость товара
        public decimal Cost
        {
            get { return _cost; }
            set { _cost = value; CostLbl.Text = "Цена: " + value.ToString("N2") + " руб."; }
        }

        // 5. производитель товара
        public string Manufacturer
        {
            get { return ManufacturerLbl.Text; }
            set { ManufacturerLbl.Text = value; }
        }

        // 6. сумма продаж товара за 30 дней
        public decimal SummaSale
        {
            set { SummaLbl.Text = "Продано: " + value.ToString("N2") + " руб."; }
        }

        // 7. изображение
        public Image Picture
        {
            set { ProductPic.Image = value; }
        }

        // активность товара (для фильтрации/отображения)
        public bool IsActive
        {
            get { return _isActive; }
        }

        // ===================== 2. Конструктор с параметром (листинг 3.49) =====================
        public ProductUserCtrl(Product prd)
        {
            // инициализация, чтобы создать все ЭУ
            InitializeComponent();
            HookMouseClick();

            // задаём ПЭУ свойства из объекта Product и других коллекций модели
            ID = prd.ID;
            // название товара + количество рекомендуемых в скобках
            Title = $"{prd.Title} ({prd.Product1.Count})";
            Description = prd.Description;

            // название производителя (может быть NULL)
            if (prd.ManufacturerID.HasValue)
                Manufacturer = prd.Manufacturer.Name;
            else
                Manufacturer = "";

            Cost = prd.Cost;
            Picture = ImageHelper.LoadProductImage(prd.MainImagePath);

            // сумма продаж за последние 30 дней
            DateTime today = DateTime.Now;
            DateTime date1 = today.AddDays(-30);
            int nSale = prd.ProductSale
                           .Where(s => s.SaleDate >= date1 && s.SaleDate <= today)
                           .Sum(x => x.Quantity);
            SummaSale = nSale * prd.Cost;

            // если товар не активен — красный квадрат (ActivePic) и серый фон
            _isActive = prd.IsActive;
            if (!prd.IsActive)
                ActivePic.BackColor = Color.Red;

            // проверяем — выбран этот товар или нет
            UpdateBackColor();
        }

        /// <summary>Фон: выбран — LightSteelBlue, не активен — LightGray, иначе белый.</summary>
        public void UpdateBackColor()
        {
            if (MainFrm.lstSelectedIdData.IndexOf(ID) != -1)
                BackColor = ColorSelected;
            else if (!_isActive)
                BackColor = ColorInactive;
            else
                BackColor = ColorNormal;
        }

        // Щелчок по дочерним элементам (картинка, подписи) не вызывает MouseClick у самого ПЭУ,
        // поэтому подписываем на тот же обработчик все дочерние элементы, кроме кнопок.
        private void HookMouseClick()
        {
            foreach (Control c in Controls)
            {
                if (!(c is Button))
                    c.MouseClick += ProductUserCtrl_MouseClick;
            }
        }

        // ===================== 3. События (листинг 3.50) =====================
        // задаём сигнатуру обработчика события
        public delegate void MyHandler(string message, int id);
        public event MyHandler Notify;
        private void ProductUserCtrl_MouseClick(object sender, MouseEventArgs e)
        {
            
            if (Notify != null)
            {
                if (e.Button == MouseButtons.Right)
                {   
                    if (MainFrm.lstSelectedIdData.IndexOf(ID) != -1)
                        MainFrm.lstSelectedIdData.Remove(ID);   
                    else
                        MainFrm.lstSelectedIdData.Add(ID);      
                    UpdateBackColor();
                    Notify("выбрать", ID);
                }
                if (e.Button == MouseButtons.Left)
                {
                    Notify("изменить", ID);
                }
            }
        }

        // обработчик события для кнопки «Продажи»
        private void SalesBtn_Click(object sender, EventArgs e)
        {
            if (Notify != null) Notify("продажи", ID);
        }

        // обработчик события для кнопки «Удалить»
        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (Notify != null) Notify("удалить", ID);
        }
    }
}
