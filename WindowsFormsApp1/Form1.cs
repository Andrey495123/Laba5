using Shared;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form, IView
    {
        public event EventHandler LoadRequested;
        public event EventHandler AddRequested;
        public event EventHandler UpdateRequested;
        public event EventHandler DeleteRequested;
        public event EventHandler AverageRequested;
        public event EventHandler TopDurationRequested;
        public event EventHandler TopGradeRequested;
        public event EventHandler SearchDescriptionRequested;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e) => LoadRequested?.Invoke(this, EventArgs.Empty);
        private void button1_Click(object sender, EventArgs e) => AddRequested?.Invoke(this, EventArgs.Empty);
        private void buttonChange_Click(object sender, EventArgs e) => UpdateRequested?.Invoke(this, EventArgs.Empty);
        private void buttonRemove_Click(object sender, EventArgs e) => DeleteRequested?.Invoke(this, EventArgs.Empty);
        private void buttonAverage_Click(object sender, EventArgs e) => AverageRequested?.Invoke(this, EventArgs.Empty);
        private void buttonTop_Click_1(object sender, EventArgs e) => TopDurationRequested?.Invoke(this, EventArgs.Empty);
        private void buttonTopGrade_Click(object sender, EventArgs e) => TopGradeRequested?.Invoke(this, EventArgs.Empty);
        private void buttonDiscription_Click(object sender, EventArgs e) => SearchDescriptionRequested?.Invoke(this, EventArgs.Empty);

        public void DisplayFilms(List<FilmDto> films)
        {
            listView1.Items.Clear();
            foreach (FilmDto film in films)
            {
                listView1.Items.Add(new ListViewItem(new[] { film.Id.ToString(), film.Title, film.Duration.ToString(), film.Description, film.Grade.ToString() }));
            }
                
        }

        public void ShowMessage(string message) => MessageBox.Show(message);

        public void ClearInputs()
        {
            textBoxNumber.Clear(); textBoxTitle.Clear(); textBoxDiscription.Clear(); textBoxDuratioin.Clear(); textBox1.Clear();
        }

        public FilmDto GetInputData()
        {
            if (string.IsNullOrWhiteSpace(textBoxNumber.Text) || string.IsNullOrWhiteSpace(textBoxTitle.Text) ||
                string.IsNullOrWhiteSpace(textBoxDuratioin.Text) || string.IsNullOrWhiteSpace(textBoxDiscription.Text) ||
                string.IsNullOrWhiteSpace(textBox1.Text))
            {
                ShowMessage("Необходимо заполнить все поля");
                return null;
            }

            if (!int.TryParse(textBoxNumber.Text, out int id) || !double.TryParse(textBoxDuratioin.Text, out double dur) || !double.TryParse(textBox1.Text, out double grade))
            {
                ShowMessage("Числа введены неверно");
                return null;
            }

            if (grade < 0 || grade > 10) { ShowMessage("Оценка от 0 до 10"); return null; }

            return new FilmDto { Id = id, Title = textBoxTitle.Text, Description = textBoxDiscription.Text, Duration = dur, Grade = grade };
        }

        public int GetSelectedId() => listView1.SelectedItems.Count > 0 ? int.Parse(listView1.SelectedItems[0].SubItems[0].Text) : -1;

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                var item = listView1.SelectedItems[0];
                textBoxNumber.Text = item.SubItems[0].Text;
                textBoxTitle.Text = item.SubItems[1].Text;
                textBoxDuratioin.Text = item.SubItems[2].Text;
                textBoxDiscription.Text = item.SubItems[3].Text;
                textBox1.Text = item.SubItems[4].Text;
            }
            else ClearInputs();
        }
    }
}