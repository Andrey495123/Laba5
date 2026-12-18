using Shared;
using System;
using System.Collections.Generic;

namespace Cinema
{
    public class ConsoleView : IView
    {
        public event EventHandler LoadRequested;
        public event EventHandler AddRequested;
        public event EventHandler UpdateRequested;
        public event EventHandler DeleteRequested;
        public event EventHandler AverageRequested;
        public event EventHandler TopDurationRequested;
        public event EventHandler TopGradeRequested;
        public event EventHandler SearchDescriptionRequested;

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                LoadRequested?.Invoke(this, EventArgs.Empty); // обновить список

                Console.WriteLine("1) Добавить фильм");
                Console.WriteLine("2) Изменить фильм");
                Console.WriteLine("3) Удалить фильм");
                Console.WriteLine("4) Топ по длительности");
                Console.WriteLine("5) Средняя длительность");
                Console.WriteLine("6) Топ по оценкам");
                Console.WriteLine("7) Поиск по жанру");
                Console.WriteLine("0) Выход");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": AddRequested?.Invoke(this, EventArgs.Empty); break;
                    case "2": UpdateRequested?.Invoke(this, EventArgs.Empty); break;
                    case "3": DeleteRequested?.Invoke(this, EventArgs.Empty); break;
                    case "4": TopDurationRequested?.Invoke(this, EventArgs.Empty); break;
                    case "5": AverageRequested?.Invoke(this, EventArgs.Empty); break;
                    case "6": TopGradeRequested?.Invoke(this, EventArgs.Empty); break;
                    case "7": SearchDescriptionRequested?.Invoke(this, EventArgs.Empty); break;
                    case "0": return;
                }
                Console.WriteLine("\nНажмите клавишу...");
                Console.ReadKey();
            }
        }

        public void DisplayFilms(List<FilmDto> films)
        {
            if (films.Count == 0) { Console.WriteLine("Список пуст."); return; }
            Console.WriteLine($"{"ID",-5} {"Название",-20} {"Жанр",-15} {"Длит.",-10} {"Оценка"}");
            foreach (var f in films)
                Console.WriteLine($"{f.Id,-5} {f.Title,-20} {f.Description,-15} {f.Duration,-10} {f.Grade}");
        }

        public void ShowMessage(string message) => Console.WriteLine(message);

        public void ClearInputs() { /* в консоли не нужно */ }

        public FilmDto GetInputData()
        {
            try
            {
                Console.Write("ID: "); int id = int.Parse(Console.ReadLine());
                Console.Write("Название: "); string title = Console.ReadLine();
                Console.Write("Жанр: "); string desc = Console.ReadLine();
                Console.Write("Длительность: "); double dur = double.Parse(Console.ReadLine());
                Console.Write("Оценка (0-10): "); double grade = double.Parse(Console.ReadLine());
                if (grade < 0 || grade > 10) { ShowMessage("Оценка 0-10"); return null; }
                return new FilmDto { Id = id, Title = title, Description = desc, Duration = dur, Grade = grade };
            }
            catch { ShowMessage("Ошибка ввода"); return null; }
        }

        public int GetSelectedId()
        {
            Console.Write("Введите ID: ");
            return int.TryParse(Console.ReadLine(), out int id) ? id : -1;
        }
    }
}