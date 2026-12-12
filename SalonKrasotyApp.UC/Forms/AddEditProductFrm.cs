using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ModelEF;

namespace SalonKrasotyApp
{
    /// <summary>Форма добавления / изменения товара.</summary>
    public partial class AddEditProductFrm : Form
    {
        /// <summary>Редактируемый товар. Если null — выполняется добавление нового товара.</summary>
        public Product prod = null;

        // относительный путь к выбранному изображению (хранится в Product.MainImagePath)
        private string imagePath = null;

        public AddEditProductFrm()
        {
            InitializeComponent();
            if (Program.AppIcon != null) Icon = Program.AppIcon;
        }

        private void AddEditProductFrm_Load(object sender, EventArgs e)
        {
            // список производителей + пункт «не указан»
            List<Manufacturer> list = Program.db.Manufacturer.OrderBy(m => m.Name).ToList();
            list.Insert(0, new Manufacturer { ID = 0, Name = "(не указан)" });
            ManufacturerCmb.DisplayMember = "Name";
            ManufacturerCmb.ValueMember = "ID";
            ManufacturerCmb.DataSource = list;

            if (prod == null)
            {
                Text = "Добавление товара";
                IdValueLbl.Text = "(новый)";
                IsActiveChk.Checked = true;
                ManufacturerCmb.SelectedIndex = 0;
                ProductPic.Image = Properties.Resources.beauty_logo;
            }
            else
            {
                Text = "Изменение товара";
                IdValueLbl.Text = prod.ID.ToString();
                TitleTxt.Text = prod.Title;
                CostNum.Value = prod.Cost;
                DescriptionTxt.Text = prod.Description;
                IsActiveChk.Checked = prod.IsActive;
                ManufacturerCmb.SelectedValue = prod.ManufacturerID ?? 0;
                imagePath = prod.MainImagePath;
                ProductPic.Image = ImageHelper.LoadProductImage(imagePath);
            }
        }

        private void ChoosePicBtn_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "Выбор изображения товара";
                dlg.Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                if (dlg.ShowDialog() != DialogResult.OK) return;

                try
                {
                    // копируем файл в папку с картинками рядом с exe-файлом
                    string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Program.ImagesDir);
                    Directory.CreateDirectory(dir);
                    string name = Path.GetFileName(dlg.FileName);
                    string target = Path.Combine(dir, name);
                    if (!File.Exists(target))
                        File.Copy(dlg.FileName, target);
                    else if (!string.Equals(Path.GetFullPath(dlg.FileName), Path.GetFullPath(target),
                                            StringComparison.OrdinalIgnoreCase))
                    {
                        // файл с таким именем уже есть — добавляем уникальный суффикс
                        name = Path.GetFileNameWithoutExtension(name) + "_" +
                               DateTime.Now.ToString("yyyyMMddHHmmss") + Path.GetExtension(name);
                        target = Path.Combine(dir, name);
                        File.Copy(dlg.FileName, target);
                    }
                    imagePath = Path.Combine(Program.ImagesDir, name);
                    ProductPic.Image = ImageHelper.LoadProductImage(imagePath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Не удалось загрузить изображение: " + ex.Message,
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            // ----- проверка введённых данных -----
            string title = TitleTxt.Text.Trim();
            if (title == "")
            {
                MessageBox.Show("Введите наименование товара!", "Проверка данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TitleTxt.Focus();
                return;
            }
            if (CostNum.Value < 0)
            {
                MessageBox.Show("Стоимость товара не может быть отрицательной!", "Проверка данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int currentId = prod == null ? 0 : prod.ID;
            if (Program.db.Product.Any(p => p.Title == title && p.ID != currentId))
            {
                MessageBox.Show("Товар с таким наименованием уже существует!", "Проверка данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ----- запись данных в объект -----
            bool isNew = (prod == null);
            Product p2 = isNew ? new Product() : prod;
            p2.Title = title;
            p2.Cost = CostNum.Value;
            p2.Description = DescriptionTxt.Text;
            p2.IsActive = IsActiveChk.Checked;
            int manId = Convert.ToInt32(ManufacturerCmb.SelectedValue);
            p2.ManufacturerID = manId == 0 ? (int?)null : manId;
            p2.MainImagePath = imagePath;

            try
            {
                if (isNew) Program.db.Product.Add(p2);
                Program.db.SaveChanges();
                DialogResult = DialogResult.OK;   // закрывает форму
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить товар: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Program.ResetDb();
            }
        }
    }
}
