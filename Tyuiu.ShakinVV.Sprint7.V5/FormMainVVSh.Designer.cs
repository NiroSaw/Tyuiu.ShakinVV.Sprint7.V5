namespace Tyuiu.ShakinVV.Sprint7.V5
{
    partial class FormMainVVSh
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStripMainVVSh = new System.Windows.Forms.MenuStrip();
            this.toolStripMainVVSh = new System.Windows.Forms.ToolStrip();
            this.toolStripButtonOpenVVSh = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonSaveVVSh = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonAddVVSh = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonDeleteVVSh = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonStatsVVSh = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonChartVVSh = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonHelpVVSh = new System.Windows.Forms.ToolStripButton();
            this.menuItemFileVVSh = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemOpenVVSh = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemSaveVVSh = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemExitVVSh = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemActionsVVSh = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemAddVVSh = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemDeleteVVSh = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemStatsVVSh = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemChartVVSh = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemHelpVVSh = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemAboutVVSh = new System.Windows.Forms.ToolStripMenuItem();
            this.panelFilterVVSh = new System.Windows.Forms.Panel();
            this.labelSearchVVSh = new System.Windows.Forms.Label();
            this.textBoxSearchVVSh = new System.Windows.Forms.TextBox();
            this.labelSortVVSh = new System.Windows.Forms.Label();
            this.comboBoxSortVVSh = new System.Windows.Forms.ComboBox();
            this.labelFilterSupplierVVSh = new System.Windows.Forms.Label();
            this.textBoxFilterSupplierVVSh = new System.Windows.Forms.TextBox();
            this.dataGridViewDataVVSh = new System.Windows.Forms.DataGridView();

            this.menuStripMainVVSh.SuspendLayout();
            this.toolStripMainVVSh.SuspendLayout();
            this.panelFilterVVSh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDataVVSh)).BeginInit();
            this.SuspendLayout();

            this.menuStripMainVVSh.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuItemFileVVSh,
                this.menuItemActionsVVSh,
                this.menuItemHelpVVSh
            });
            this.menuStripMainVVSh.Location = new System.Drawing.Point(0, 0);
            this.menuStripMainVVSh.Name = "menuStripMainVVSh";
            this.menuStripMainVVSh.Size = new System.Drawing.Size(1000, 24);
            this.menuStripMainVVSh.TabIndex = 0;

            this.menuItemFileVVSh.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuItemOpenVVSh,
                this.menuItemSaveVVSh,
                this.menuItemExitVVSh
            });
            this.menuItemFileVVSh.Name = "menuItemFileVVSh";
            this.menuItemFileVVSh.Text = "Файл";

            this.menuItemOpenVVSh.Name = "menuItemOpenVVSh";
            this.menuItemOpenVVSh.Text = "Открыть CSV...";
            this.menuItemOpenVVSh.Click += new System.EventHandler(this.buttonOpenVVSh_Click);

            this.menuItemSaveVVSh.Name = "menuItemSaveVVSh";
            this.menuItemSaveVVSh.Text = "Сохранить CSV...";
            this.menuItemSaveVVSh.Click += new System.EventHandler(this.buttonSaveVVSh_Click);

            this.menuItemExitVVSh.Name = "menuItemExitVVSh";
            this.menuItemExitVVSh.Text = "Выход";
            this.menuItemExitVVSh.Click += new System.EventHandler(this.menuItemExitVVSh_Click);

            this.menuItemActionsVVSh.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuItemAddVVSh,
                this.menuItemDeleteVVSh,
                this.menuItemStatsVVSh,
                this.menuItemChartVVSh
            });
            this.menuItemActionsVVSh.Name = "menuItemActionsVVSh";
            this.menuItemActionsVVSh.Text = "Действия";

            this.menuItemAddVVSh.Name = "menuItemAddVVSh";
            this.menuItemAddVVSh.Text = "Добавить товар";
            this.menuItemAddVVSh.Click += new System.EventHandler(this.buttonAddVVSh_Click);

            this.menuItemDeleteVVSh.Name = "menuItemDeleteVVSh";
            this.menuItemDeleteVVSh.Text = "Удалить товар";
            this.menuItemDeleteVVSh.Click += new System.EventHandler(this.buttonDeleteVVSh_Click);

            this.menuItemStatsVVSh.Name = "menuItemStatsVVSh";
            this.menuItemStatsVVSh.Text = "Статистика";
            this.menuItemStatsVVSh.Click += new System.EventHandler(this.buttonStatsVVSh_Click);

            this.menuItemChartVVSh.Name = "menuItemChartVVSh";
            this.menuItemChartVVSh.Text = "График";
            this.menuItemChartVVSh.Click += new System.EventHandler(this.buttonChartVVSh_Click);

            this.menuItemHelpVVSh.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuItemAboutVVSh
            });
            this.menuItemHelpVVSh.Name = "menuItemHelpVVSh";
            this.menuItemHelpVVSh.Text = "Справка";

            this.menuItemAboutVVSh.Name = "menuItemAboutVVSh";
            this.menuItemAboutVVSh.Text = "О программе";
            this.menuItemAboutVVSh.Click += new System.EventHandler(this.buttonHelpVVSh_Click);

            this.toolStripMainVVSh.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.toolStripButtonOpenVVSh,
                this.toolStripButtonSaveVVSh,
                this.toolStripButtonAddVVSh,
                this.toolStripButtonDeleteVVSh,
                this.toolStripButtonStatsVVSh,
                this.toolStripButtonChartVVSh,
                this.toolStripButtonHelpVVSh
            });
            this.toolStripMainVVSh.Location = new System.Drawing.Point(0, 24);
            this.toolStripMainVVSh.Name = "toolStripMainVVSh";
            this.toolStripMainVVSh.Size = new System.Drawing.Size(1000, 25);
            this.toolStripMainVVSh.TabIndex = 1;

            this.toolStripButtonOpenVVSh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonOpenVVSh.Name = "toolStripButtonOpenVVSh";
            this.toolStripButtonOpenVVSh.Text = "Открыть";
            this.toolStripButtonOpenVVSh.Click += new System.EventHandler(this.buttonOpenVVSh_Click);

            this.toolStripButtonSaveVVSh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonSaveVVSh.Name = "toolStripButtonSaveVVSh";
            this.toolStripButtonSaveVVSh.Text = "Сохранить";
            this.toolStripButtonSaveVVSh.Click += new System.EventHandler(this.buttonSaveVVSh_Click);

            this.toolStripButtonAddVVSh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonAddVVSh.Name = "toolStripButtonAddVVSh";
            this.toolStripButtonAddVVSh.Text = "Добавить";
            this.toolStripButtonAddVVSh.Click += new System.EventHandler(this.buttonAddVVSh_Click);

            this.toolStripButtonDeleteVVSh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonDeleteVVSh.Name = "toolStripButtonDeleteVVSh";
            this.toolStripButtonDeleteVVSh.Text = "Удалить";
            this.toolStripButtonDeleteVVSh.Click += new System.EventHandler(this.buttonDeleteVVSh_Click);

            this.toolStripButtonStatsVVSh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonStatsVVSh.Name = "toolStripButtonStatsVVSh";
            this.toolStripButtonStatsVVSh.Text = "Статистика";
            this.toolStripButtonStatsVVSh.Click += new System.EventHandler(this.buttonStatsVVSh_Click);

            this.toolStripButtonChartVVSh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonChartVVSh.Name = "toolStripButtonChartVVSh";
            this.toolStripButtonChartVVSh.Text = "График";
            this.toolStripButtonChartVVSh.Click += new System.EventHandler(this.buttonChartVVSh_Click);

            this.toolStripButtonHelpVVSh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonHelpVVSh.Name = "toolStripButtonHelpVVSh";
            this.toolStripButtonHelpVVSh.Text = "Справка";
            this.toolStripButtonHelpVVSh.Click += new System.EventHandler(this.buttonHelpVVSh_Click);

            this.panelFilterVVSh.Controls.Add(this.labelSearchVVSh);
            this.panelFilterVVSh.Controls.Add(this.textBoxSearchVVSh);
            this.panelFilterVVSh.Controls.Add(this.labelSortVVSh);
            this.panelFilterVVSh.Controls.Add(this.comboBoxSortVVSh);
            this.panelFilterVVSh.Controls.Add(this.labelFilterSupplierVVSh);
            this.panelFilterVVSh.Controls.Add(this.textBoxFilterSupplierVVSh);
            this.panelFilterVVSh.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilterVVSh.Location = new System.Drawing.Point(0, 49);
            this.panelFilterVVSh.Name = "panelFilterVVSh";
            this.panelFilterVVSh.Size = new System.Drawing.Size(1000, 50);
            this.panelFilterVVSh.TabIndex = 2;

            this.labelSearchVVSh.AutoSize = true;
            this.labelSearchVVSh.Location = new System.Drawing.Point(10, 15);
            this.labelSearchVVSh.Name = "labelSearchVVSh";
            this.labelSearchVVSh.Text = "Поиск:";

            this.textBoxSearchVVSh.Location = new System.Drawing.Point(60, 12);
            this.textBoxSearchVVSh.Name = "textBoxSearchVVSh";
            this.textBoxSearchVVSh.Size = new System.Drawing.Size(200, 23);
            this.textBoxSearchVVSh.TextChanged += new System.EventHandler(this.textBoxSearchVVSh_TextChanged);

            this.labelSortVVSh.AutoSize = true;
            this.labelSortVVSh.Location = new System.Drawing.Point(280, 15);
            this.labelSortVVSh.Name = "labelSortVVSh";
            this.labelSortVVSh.Text = "Сортировка:";

            this.comboBoxSortVVSh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxSortVVSh.Location = new System.Drawing.Point(365, 12);
            this.comboBoxSortVVSh.Name = "comboBoxSortVVSh";
            this.comboBoxSortVVSh.Size = new System.Drawing.Size(180, 23);
            this.comboBoxSortVVSh.SelectedIndexChanged += new System.EventHandler(this.comboBoxSortVVSh_SelectedIndexChanged);

            this.labelFilterSupplierVVSh.AutoSize = true;
            this.labelFilterSupplierVVSh.Location = new System.Drawing.Point(565, 15);
            this.labelFilterSupplierVVSh.Name = "labelFilterSupplierVVSh";
            this.labelFilterSupplierVVSh.Text = "Поставщик:";

            this.textBoxFilterSupplierVVSh.Location = new System.Drawing.Point(650, 12);
            this.textBoxFilterSupplierVVSh.Name = "textBoxFilterSupplierVVSh";
            this.textBoxFilterSupplierVVSh.Size = new System.Drawing.Size(200, 23);
            this.textBoxFilterSupplierVVSh.TextChanged += new System.EventHandler(this.textBoxFilterSupplierVVSh_TextChanged);

            this.dataGridViewDataVVSh.AllowUserToAddRows = false;
            this.dataGridViewDataVVSh.AllowUserToDeleteRows = false;
            this.dataGridViewDataVVSh.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewDataVVSh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewDataVVSh.Location = new System.Drawing.Point(0, 99);
            this.dataGridViewDataVVSh.Name = "dataGridViewDataVVSh";
            this.dataGridViewDataVVSh.ReadOnly = true;
            this.dataGridViewDataVVSh.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewDataVVSh.Size = new System.Drawing.Size(1000, 500);
            this.dataGridViewDataVVSh.TabIndex = 3;

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.dataGridViewDataVVSh);
            this.Controls.Add(this.panelFilterVVSh);
            this.Controls.Add(this.toolStripMainVVSh);
            this.Controls.Add(this.menuStripMainVVSh);
            this.MainMenuStrip = this.menuStripMainVVSh;
            this.Name = "FormMainVVSh";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Оптовая база — Управление товарами (Шакин В.В.)";
             
            this.menuStripMainVVSh.ResumeLayout(false);
            this.menuStripMainVVSh.PerformLayout();
            this.toolStripMainVVSh.ResumeLayout(false);
            this.toolStripMainVVSh.PerformLayout();
            this.panelFilterVVSh.ResumeLayout(false);
            this.panelFilterVVSh.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDataVVSh)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.MenuStrip menuStripMainVVSh;
        private System.Windows.Forms.ToolStrip toolStripMainVVSh;
        private System.Windows.Forms.ToolStripButton toolStripButtonOpenVVSh;
        private System.Windows.Forms.ToolStripButton toolStripButtonSaveVVSh;
        private System.Windows.Forms.ToolStripButton toolStripButtonAddVVSh;
        private System.Windows.Forms.ToolStripButton toolStripButtonDeleteVVSh;
        private System.Windows.Forms.ToolStripButton toolStripButtonStatsVVSh;
        private System.Windows.Forms.ToolStripButton toolStripButtonChartVVSh;
        private System.Windows.Forms.ToolStripButton toolStripButtonHelpVVSh;
        private System.Windows.Forms.ToolStripMenuItem menuItemFileVVSh;
        private System.Windows.Forms.ToolStripMenuItem menuItemOpenVVSh;
        private System.Windows.Forms.ToolStripMenuItem menuItemSaveVVSh;
        private System.Windows.Forms.ToolStripMenuItem menuItemExitVVSh;
        private System.Windows.Forms.ToolStripMenuItem menuItemActionsVVSh;
        private System.Windows.Forms.ToolStripMenuItem menuItemAddVVSh;
        private System.Windows.Forms.ToolStripMenuItem menuItemDeleteVVSh;
        private System.Windows.Forms.ToolStripMenuItem menuItemStatsVVSh;
        private System.Windows.Forms.ToolStripMenuItem menuItemChartVVSh;
        private System.Windows.Forms.ToolStripMenuItem menuItemHelpVVSh;
        private System.Windows.Forms.ToolStripMenuItem menuItemAboutVVSh;
        private System.Windows.Forms.Panel panelFilterVVSh;
        private System.Windows.Forms.Label labelSearchVVSh;
        private System.Windows.Forms.TextBox textBoxSearchVVSh;
        private System.Windows.Forms.Label labelSortVVSh;
        private System.Windows.Forms.ComboBox comboBoxSortVVSh;
        private System.Windows.Forms.Label labelFilterSupplierVVSh;
        private System.Windows.Forms.TextBox textBoxFilterSupplierVVSh;
        private System.Windows.Forms.DataGridView dataGridViewDataVVSh;
    }
}