using System;
using System.Linq;
using System.Windows.Forms;
using ModelEF;

namespace SalonKrasotyApp
{
    /// <summary>Форма показа рекомендуемых (прикреплённых) товаров выбранного товара.</summary>
    public partial class AttachedProductFrm : Form
    {
        /// <summary>Основной товар, для которого показываются рекомендуемые.</summary>
        public Product prd;

        /// <summary>true, если список рекомендуемых товаров был изменён (главная форма тогда обновит данные).</summary>
        public bool Changed = false;

        public AttachedProductFrm()
        {
            InitializeComponent();
            ConfigureGrid();
            if (Program.AppIcon != null) Icon = Program.AppIcon;
        }

        private void ConfigureGrid()
        {
            AttachedGrid.AutoGenerateColumns = false;
            AttachedGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ID", HeaderText = "ID", Width = 40 });
            AttachedGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Title", HeaderText = "Название", Width = 190 });
            AttachedGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Cost", HeaderText = "Цена", Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });
            AttachedGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Description", HeaderText = "Описание",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }

        private void AttachedProductFrm_Load(object sender, EventArgs e)
        {
            ProdLbl.Text = prd.Title;
            ShowData();
        }

        private void ShowData()
        {
            AttachedGrid.DataSource = prd.Product1
                .OrderBy(p => p.Title)
                .Select(p => new { p.ID, p.Title, p.Cost, p.Description })
                .ToList();
        }

        private void EditBtn_Click(object sender, EventArgs e)
        {
            AddEditAttachedFrm form = new AddEditAttachedFrm();
            form.prd = prd;
            if (form.ShowDialog() == DialogResult.OK)
            {
                Changed = true;
                ShowData();
            }
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            Close();
        }

    }
}
