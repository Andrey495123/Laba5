using Shared;
using System;
using System.Collections.Generic;

namespace Cinema
{
    public class ConsoleReportView : IReportView
    {
        public event EventHandler LoadRequested;
        public event EventHandler SearchRequested;

        private Mode _mode;

        public void Run()
        {
            LoadRequested?.Invoke(this, EventArgs.Empty);
            if (_mode == Mode.SearchDescription)
            {
                Console.Write("Введите жанр: ");
                SearchRequested?.Invoke(this, EventArgs.Empty);
            }
            Console.ReadKey();
        }

        public void ConfigureUI(Mode mode) => _mode = mode;

        public void DisplayFilms(List<FilmDto> films)
        {
            if (films.Count == 0) { Console.WriteLine("Ничего не найдено."); return; }
            foreach (var f in films)
                Console.WriteLine($"{f.Id} | {f.Title} | {f.Duration} | {f.Description} | {f.Grade}");
        }

        public void ShowMessage(string message) => Console.WriteLine(message);
        public void SetTotalTime(double time) => Console.WriteLine($"Общее время: {time:F2}");
        public string GetSearchKeyword() => Console.ReadLine();
    }
}