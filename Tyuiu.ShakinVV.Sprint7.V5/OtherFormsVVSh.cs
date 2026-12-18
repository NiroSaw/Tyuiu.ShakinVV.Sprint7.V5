using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Tyuiu.ShakinVV.Sprint7.V5.Lib;

namespace Tyuiu.ShakinVV.Sprint7.V5
{
    public class FormProductVVSh : Form
    {
        public ProductVVSh Product { get; private set; }

        private TextBox textBoxCodeVVSh;
        private TextBox textBoxNameVVSh;
        private TextBox textBoxStockVVSh;
        private TextBox textBoxPriceVVSh;
        private TextBox textBoxNoteVVSh;
        private TextBox textBoxSupplierNumVVSh;
        private TextBox textBoxSupplierNameVVSh;
        private TextBox textBoxSupplyDateVVSh;
        private TextBox textBoxSupplyQtyVVSh;

        public FormProductVVSh()
        {
            Text = "Добавление товара (Шакин В.В.)";
            ClientSize = new Size(410, 430);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            textBoxCodeVVSh = new TextBox();
            textBoxNameVVSh = new TextBox();
            textBoxStockVVSh = new TextBox();
            textBoxPriceVVSh = new TextBox();
            textBoxNoteVVSh = new TextBox();
            textBoxSupplierNumVVSh = new TextBox();
            textBoxSupplierNameVVSh = new TextBox();
            textBoxSupplyDateVVSh = new TextBox();
            textBoxSupplyQtyVVSh = new TextBox();

            int y = 15;
            AddRow("Код товара:", textBoxCodeVVSh, ref y);
            AddRow("Название:", textBoxNameVVSh, ref y);
            AddRow("Остаток:", textBoxStockVVSh, ref y);
            AddRow("Цена:", textBoxPriceVVSh, ref y);
            AddRow("Примечание:", textBoxNoteVVSh, ref y);
            AddRow("Номер поставщика:", textBoxSupplierNumVVSh, ref y);
            AddRow("ФИО поставщика:", textBoxSupplierNameVVSh, ref y);
            AddRow("Срок поставки:", textBoxSupplyDateVVSh, ref y);
            AddRow("Кол-во в поставке:", textBoxSupplyQtyVVSh, ref y);

            var btnOk = new Button { Text = "ОК", Location = new Point(180, y + 5), Size = new Size(95, 30) };
            btnOk.Click += buttonOkVVSh_Click;
            Controls.Add(btnOk);

            var btnCancel = new Button { Text = "Отмена", Location = new Point(285, y + 5), Size = new Size(95, 30) };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnCancel);
        }

        private void AddRow(string labelText, TextBox tb, ref int y)
        {
            var lbl = new Label { Text = labelText, AutoSize = true, Location = new Point(12, y) };
            tb.Location = new Point(180, y - 3);
            tb.Size = new Size(200, 23);
            Controls.Add(lbl);
            Controls.Add(tb);
            y += 35;
        }

        private void buttonOkVVSh_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxCodeVVSh.Text, out int code) ||
                !int.TryParse(textBoxStockVVSh.Text, out int stock) ||
                !double.TryParse(textBoxPriceVVSh.Text.Replace(',', '.'),
                    NumberStyles.Any, CultureInfo.InvariantCulture, out double price) ||
                !int.TryParse(textBoxSupplierNumVVSh.Text, out int supNum) ||
                !int.TryParse(textBoxSupplyQtyVVSh.Text, out int supQty))
            {
                MessageBox.Show("Проверьте числовые поля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Product = new ProductVVSh
            {
                CodeVVSh = code,
                NameVVSh = textBoxNameVVSh.Text.Trim(),
                StockVVSh = stock,
                PriceVVSh = price,
                NoteVVSh = textBoxNoteVVSh.Text.Trim(),
                SupplierNumVVSh = supNum,
                SupplierNameVVSh = textBoxSupplierNameVVSh.Text.Trim(),
                SupplyDateVVSh = textBoxSupplyDateVVSh.Text.Trim(),
                SupplyQtyVVSh = supQty
            };

            DialogResult = DialogResult.OK;
            Close();
        }
    }

    public class FormStatsVVSh : Form
    {
        public FormStatsVVSh(List<ProductVVSh> data)
        {
            var ds = new DataService();
            Text = "Статистика (Шакин В.В.)";
            ClientSize = new Size(400, 220);
            StartPosition = FormStartPosition.CenterParent;

            var lbl = new Label
            {
                AutoSize = true,
                Location = new Point(20, 20),
                Text =
                    "Количество товаров: " + ds.GetCount(data) + "\n" +
                    "Сумма (цена * остаток): " + ds.GetSum(data).ToString("F2") + "\n" +
                    "Средняя цена: " + ds.GetAveragePrice(data).ToString("F2") + "\n" +
                    "Мин. остаток: " + ds.GetMinStock(data) + "\n" +
                    "Макс. остаток: " + ds.GetMaxStock(data)
            };
            Controls.Add(lbl);
        }
    }

    public class FormChartVVSh : Form
    {
        public FormChartVVSh(List<ProductVVSh> data)
        {
            Text = "Гистограмма остатков (Шакин В.В.)";
            ClientSize = new Size(700, 450);
            StartPosition = FormStartPosition.CenterParent;

            var items = data.Take(10).ToList();
            int max = items.Count == 0 ? 1 : Math.Max(1, items.Max(x => x.StockVVSh));

            int barWidth = 40;
            int gap = 20;
            int x = 20;

            foreach (var p in items)
            {
                int h = (int)((double)p.StockVVSh / max * 300);
                var bar = new Panel
                {
                    BackColor = Color.SteelBlue,
                    Location = new Point(x, 350 - h),
                    Size = new Size(barWidth, h)
                };
                Controls.Add(bar);

                var lbl = new Label
                {
                    Text = p.NameVVSh,
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(x - 10, 360),
                    Size = new Size(barWidth + 20, 30)
                };
                Controls.Add(lbl);

                x += barWidth + gap;
            }
        }
    }
}