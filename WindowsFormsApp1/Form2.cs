using Shared;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form2 : Form, IReportView
    {
        public event EventHandler LoadRequested;
        public event EventHandler SearchRequested;

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e) => LoadRequested?.Invoke(this, EventArgs.Empty);
        private void button1_Click(object sender, EventArgs e) => SearchRequested?.Invoke(this, EventArgs.Empty);
        private void buttonBack_Click(object sender, EventArgs e) => Close();

        public void ConfigureUI(Mode mode)
        {
            if (mode == Mode.Grade)
            {
                label3.Visible = false; label2.Visible = false; label1.Visible = false;
                textBox1.Visible = false; button1.Visible = false;
            }
            else if (mode == Mode.Duration)
            {
                label3.Visible = false; textBox1.Visible = false; button1.Visible = false;
            }
            else
            {
                label1.Visible = false; label2.Visible = false;
            }
        }

        public void DisplayFilms(List<FilmDto> films)
        {
            listView1.Items.Clear();
            foreach (FilmDto film in films)
            {
                listView1.Items.Add(new ListViewItem(new[] { film.Id.ToString(), film.Title, film.Duration.ToString(), film.Description, film.Grade.ToString() }));
            }
                
        }

        public void ShowMessage(string message) => MessageBox.Show(message);
        public void SetTotalTime(double time) => label2.Text = time.ToString("F2");
        public string GetSearchKeyword() => textBox1.Text;
    }
}