
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace UchetMaterialov
{
    public partial class Form1 : Form
    {
        private class Material
        {
            public string Name;
            public int Count;
            public string Unit;
        }

        private List<Material> materials = new List<Material>();

        private DataGridView table;
        private TextBox nameBox;
        private TextBox countBox;
        private TextBox unitBox;
        private TextBox searchBox;

        public Form1()
        {
            InitializeComponent();
            CreateInterface();
            AddExamples();
            UpdateTable();
        }

        private void CreateInterface()
        {
            Text = "Учёт учебных материалов";
            Size = new Size(800, 570);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;

            Label title = new Label();
            title.Text = "Учёт учебных материалов";
            title.Font = new Font("Arial", 18, FontStyle.Bold);
            title.Location = new Point(20, 15);
            title.Size = new Size(500, 35);
            Controls.Add(title);

            Label nameLabel = new Label();
            nameLabel.Text = "Название:";
            nameLabel.Location = new Point(20, 70);
            nameLabel.Size = new Size(100, 25);
            Controls.Add(nameLabel);

            nameBox = new TextBox();
            nameBox.Location = new Point(120, 67);
            nameBox.Size = new Size(150, 25);
            Controls.Add(nameBox);

            Label countLabel = new Label();
            countLabel.Text = "Количество:";
            countLabel.Location = new Point(290, 70);
            countLabel.Size = new Size(100, 25);
            Controls.Add(countLabel);

            countBox = new TextBox();
            countBox.Location = new Point(390, 67);
            countBox.Size = new Size(70, 25);
            Controls.Add(countBox);

            Label unitLabel = new Label();
            unitLabel.Text = "Единица:";
            unitLabel.Location = new Point(480, 70);
            unitLabel.Size = new Size(70, 25);
            Controls.Add(unitLabel);

            unitBox = new TextBox();
            unitBox.Location = new Point(550, 67);
            unitBox.Size = new Size(100, 25);
            Controls.Add(unitBox);

            Button addButton = new Button();
            addButton.Text = "Добавить";
            addButton.Location = new Point(670, 65);
            addButton.Size = new Size(100, 30);
            addButton.Click += AddMaterial;
            Controls.Add(addButton);

            Label searchLabel = new Label();
            searchLabel.Text = "Поиск:";
            searchLabel.Location = new Point(20, 115);
            searchLabel.Size = new Size(60, 25);
            Controls.Add(searchLabel);

            searchBox = new TextBox();
            searchBox.Location = new Point(85, 112);
            searchBox.Size = new Size(250, 25);
            searchBox.TextChanged += SearchMaterial;
            Controls.Add(searchBox);

            table = new DataGridView();
            table.Location = new Point(20, 155);
            table.Size = new Size(750, 300);
            table.AllowUserToAddRows = false;
            table.ReadOnly = true;
            table.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            table.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            table.Columns.Add("Name", "Название материала");
            table.Columns.Add("Count", "Количество");
            table.Columns.Add("Unit", "Единица измерения");

            Controls.Add(table);

            Button deleteButton = new Button();
            deleteButton.Text = "Удалить";
            deleteButton.Location = new Point(20, 470);
            deleteButton.Size = new Size(120, 35);
            deleteButton.Click += DeleteMaterial;
            Controls.Add(deleteButton);

            Button editButton = new Button();
            editButton.Text = "Изменить количество";
            editButton.Location = new Point(155, 470);
            editButton.Size = new Size(180, 35);
            editButton.Click += EditMaterial;
            Controls.Add(editButton);

            Button clearButton = new Button();
            clearButton.Text = "Очистить поиск";
            clearButton.Location = new Point(350, 470);
            clearButton.Size = new Size(140, 35);
            clearButton.Click += (s, e) =>
            {
                searchBox.Clear();
            };
            Controls.Add(clearButton);
        }

        private void AddExamples()
        {
            materials.Add(new Material { Name = "Бумага", Count = 100, Unit = "листов" });
            materials.Add(new Material { Name = "Краски", Count = 15, Unit = "наборов" });
            materials.Add(new Material { Name = "Кисти", Count = 20, Unit = "штук" });
            materials.Add(new Material { Name = "Тетради", Count = 50, Unit = "штук" });
        }

        private void UpdateTable(string search = "")
        {
            table.Rows.Clear();

            foreach (Material item in materials)
            {
                if (item.Name.ToLower().Contains(search.ToLower()))
                {
                    int index = table.Rows.Add(
                        item.Name,
                        item.Count,
                        item.Unit
                    );

                    table.Rows[index].Tag = item;
                }
            }
        }

        private void AddMaterial(object sender, EventArgs e)
        {
            string name = nameBox.Text.Trim();
            string unit = unitBox.Text.Trim();

            int count;

            if (name == "" || unit == "" ||
                !int.TryParse(countBox.Text, out count) || count < 0)
            {
                MessageBox.Show("Проверьте правильность введённых данных!");
                return;
            }

            materials.Add(new Material
            {
                Name = name,
                Count = count,
                Unit = unit
            });

            UpdateTable(searchBox.Text);

            nameBox.Clear();
            countBox.Clear();
            unitBox.Clear();

            MessageBox.Show("Материал добавлен!");
        }

        private void DeleteMaterial(object sender, EventArgs e)
        {
            if (table.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите материал!");
                return;
            }

            Material selected = table.SelectedRows[0].Tag as Material;
            materials.Remove(selected);

            UpdateTable(searchBox.Text);
        }

        private void EditMaterial(object sender, EventArgs e)
        {
            if (table.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите материал!");
                return;
            }

            Material selected = table.SelectedRows[0].Tag as Material;

            int newCount;

            if (!int.TryParse(countBox.Text, out newCount) || newCount < 0)
            {
                MessageBox.Show("Введите правильное количество!");
                return;
            }

            selected.Count = newCount;

            UpdateTable(searchBox.Text);
            countBox.Clear();

            MessageBox.Show("Количество успешно изменено!");
        }

        private void SearchMaterial(object sender, EventArgs e)
        {
            UpdateTable(searchBox.Text);
        }
    }
}


