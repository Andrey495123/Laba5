using BusinessLogical;
using Model;
using Shared;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Input;

namespace Presenter
{
    public class FilmViewModel : BaseViewModel
    {
        private readonly IFilmService _service;

        public BindingList<FilmDto> Films { get; } = new BindingList<FilmDto>();

        private FilmDto _selectedFilm;
        public FilmDto SelectedFilm
        {
            get => _selectedFilm;
            set
            {
                if (SetProperty(ref _selectedFilm, value) && value != null)
                {
                    EditId = value.Id;
                    EditTitle = value.Title;
                    EditDescription = value.Description;
                    EditDuration = value.Duration;
                    EditGrade = value.Grade;
                }
            }
        }

        private int _editId;
        public int EditId { get => _editId; set => SetProperty(ref _editId, value); }

        private string _editTitle;
        public string EditTitle { get => _editTitle; set => SetProperty(ref _editTitle, value); }

        private string _editDescription;
        public string EditDescription { get => _editDescription; set => SetProperty(ref _editDescription, value); }

        private double _editDuration;
        public double EditDuration { get => _editDuration; set => SetProperty(ref _editDuration, value); }

        private double _editGrade;
        public double EditGrade { get => _editGrade; set => SetProperty(ref _editGrade, value); }

        private string _statusMessage;
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand RefreshCommand { get; }

        public FilmViewModel(IFilmService service)
        {
            _service = service;
            AddCommand = new RelayCommand(AddFilm);
            UpdateCommand = new RelayCommand(UpdateFilm, () => SelectedFilm != null);
            DeleteCommand = new RelayCommand(DeleteFilm, () => SelectedFilm != null);
            RefreshCommand = new RelayCommand(LoadFilms);
            LoadFilms();
        }

        private FilmDto ToDto(Film film) => new FilmDto
        {
            Id = film.Id,
            Title = film.Title,
            Description = film.Description,
            Duration = film.Duration,
            Grade = film.Grade
        };

        private void LoadFilms()
        {
            Films.Clear();
            List<Film> list = _service.GetAll();
            foreach (Film f in list)
                Films.Add(ToDto(f));
        }

        private void AddFilm()
        {
            if (EditGrade < 0 || EditGrade > 10) { StatusMessage = "Оценка 0-10"; return; }
            if (_service.SearchFilm(EditId)) { StatusMessage = "Фильм уже существует"; return; }

            _service.AddFilm(EditId, EditTitle, EditDescription, EditDuration, EditGrade);
            StatusMessage = "Фильм добавлен";
            LoadFilms();
        }

        private void UpdateFilm()
        {
            if (EditGrade < 0 || EditGrade > 10) { StatusMessage = "Оценка 0-10"; return; }
            _service.UpdateFilm(EditId, EditTitle, EditDescription, EditDuration, EditGrade);
            StatusMessage = "Данные обновлены";
            LoadFilms();
        }

        private void DeleteFilm()
        {
            if (SelectedFilm == null) return;
            _service.RemoveFilm(SelectedFilm.Id);
            StatusMessage = "Фильм удалён";
            SelectedFilm = null;
            LoadFilms();
        }
    }
}