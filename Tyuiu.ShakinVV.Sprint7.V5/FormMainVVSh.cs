using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Tyuiu.ShakinVV.Sprint7.V5.Lib;

namespace Tyuiu.ShakinVV.Sprint7.V5
{
    public partial class FormMainVVSh : Form
    {
        private readonly DataService ds = new DataService();
        private List<ProductVVSh> products = new List<ProductVVSh>();
        private readonly BindingSource bsVVSh = new BindingSource();

        public FormMainVVSh()
        {
            InitializeComponent();

            dataGridViewDataVVSh.DataSource = bsVVSh;
            dataGridViewDataVVSh.ReadOnly = false;
            dataGridViewDataVVSh.CellEndEdit += dataGridViewDataVVSh_CellEndEdit;
            dataGridViewDataVVSh.DataError += dataGridViewDataVVSh_DataError;

            comboBoxSortVVSh.Items.AddRange(new object[] { "По коду", "По названию", "По остатку" });
            comboBoxSortVVSh.SelectedIndex = 0;

            toolStripButtonOpenVVSh.ToolTipText = "Открыть CSV-файл с товарами";
            toolStripButtonSaveVVSh.ToolTipText = "Сохранить товары в CSV-файл";
            toolStripButtonAddVVSh.ToolTipText = "Добавить новый товар";
            toolStripButtonDeleteVVSh.ToolTipText = "Удалить выбранный товар";
            toolStripButtonStatsVVSh.ToolTipText = "Показать статистику";
            toolStripButtonChartVVSh.ToolTipText = "Показать гистограмму";
            toolStripButtonHelpVVSh.ToolTipText = "О программе и руководство";

            ApplyFiltersVVSh();
        }

        private void dataGridViewDataVVSh_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            BeginInvoke(new Action(() =>
            {
                ApplyFiltersVVSh();
            }));
        }

        private void dataGridViewDataVVSh_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            MessageBox.Show("Некорректное значение в ячейке. Проверьте числовые поля.", "Ошибка ввода",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void buttonOpenVVSh_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    products = ds.LoadFromFile(ofd.FileName);
                    ApplyFiltersVVSh();
                }
            }
        }

        private void buttonSaveVVSh_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                sfd.FileName = "Products.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    ds.SaveToFile(sfd.FileName, products);
                    MessageBox.Show("Файл сохранён.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void buttonAddVVSh_Click(object sender, EventArgs e)
        {
            using (var form = new FormProductVVSh())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    products.Add(form.Product);
                    ApplyFiltersVVSh();
                }
            }
        }

        private void buttonDeleteVVSh_Click(object sender, EventArgs e)
        {
            if (dataGridViewDataVVSh.CurrentRow == null)
                return;

            var item = dataGridViewDataVVSh.CurrentRow.DataBoundItem as ProductVVSh;
            if (item != null)
            {
                products.Remove(item);
                ApplyFiltersVVSh();
            }
        }

        private void buttonStatsVVSh_Click(object sender, EventArgs e)
        {
            if (products.Count == 0)
            {
                MessageBox.Show("Нет данных для статистики.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (var form = new FormStatsVVSh(products))
                form.ShowDialog();
        }

        private void buttonChartVVSh_Click(object sender, EventArgs e)
        {
            if (products.Count == 0)
            {
                MessageBox.Show("Нет данных для графика.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (var form = new FormChartVVSh(products))
                form.ShowDialog();
        }

        private void buttonHelpVVSh_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Оптовая база — управление товарами.\n\n" +
                "Краткое руководство пользователя:\n" +
                "1. «Открыть» — загрузить CSV-файл.\n" +
                "2. «Добавить» — добавить товар.\n" +
                "3. «Удалить» — удалить выбранную строку.\n" +
                "4. Ячейки таблицы можно редактировать напрямую.\n" +
                "5. Поиск, сортировка и фильтр по поставщику работают сразу.\n" +
                "6. «Статистика» и «График» показывают сводные данные.\n" +
                "7. «Сохранить» — записать текущий список в CSV.\n\n" +
                "Разработал: Шакин В.В.",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void menuItemExitVVSh_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void textBoxSearchVVSh_TextChanged(object sender, EventArgs e)
        {
            ApplyFiltersVVSh();
        }

        private void comboBoxSortVVSh_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFiltersVVSh();
        }

        private void textBoxFilterSupplierVVSh_TextChanged(object sender, EventArgs e)
        {
            ApplyFiltersVVSh();
        }

        private void ApplyFiltersVVSh()
        {
            IEnumerable<ProductVVSh> query = products;

            string search = textBoxSearchVVSh.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p =>
                    p.NameVVSh.ToLower().Contains(search) ||
                    p.NoteVVSh.ToLower().Contains(search));
            }

            string supplier = textBoxFilterSupplierVVSh.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(supplier))
            {
                query = query.Where(p =>
                    p.SupplierNameVVSh.ToLower().Contains(supplier));
            }

            switch (comboBoxSortVVSh.SelectedIndex)
            {
                case 0:
                    query = query.OrderBy(p => p.CodeVVSh); 
                    break;
                case 1:
                    query = query.OrderBy(p => p.NameVVSh);
                    break;
                case 2:
                    query = query.OrderBy(p => p.StockVVSh);
                    break;
            }

            bsVVSh.DataSource = null;
            bsVVSh.DataSource = query.ToList();

            if (dataGridViewDataVVSh.Columns.Contains("CodeVVSh"))
            {
                dataGridViewDataVVSh.Columns["CodeVVSh"].HeaderText = "Код товара";
                dataGridViewDataVVSh.Columns["NameVVSh"].HeaderText = "Название";
                dataGridViewDataVVSh.Columns["StockVVSh"].HeaderText = "Остаток";
                dataGridViewDataVVSh.Columns["PriceVVSh"].HeaderText = "Цена";
                dataGridViewDataVVSh.Columns["NoteVVSh"].HeaderText = "Примечание";
                dataGridViewDataVVSh.Columns["SupplierNumVVSh"].HeaderText = "№ поставщика";
                dataGridViewDataVVSh.Columns["SupplierNameVVSh"].HeaderText = "Поставщик";
                dataGridViewDataVVSh.Columns["SupplyDateVVSh"].HeaderText = "Срок поставки";
                dataGridViewDataVVSh.Columns["SupplyQtyVVSh"].HeaderText = "Кол-во в поставке";
            }
        }
    }
}