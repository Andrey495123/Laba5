using BusinessLogical;
using Model;
using Shared;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Input;

namespace Presenter
{
    public class ReportViewModel : BaseViewModel
    {
        private readonly IFilmService _service;
        private readonly Mode _mode;

        public BindingList<FilmDto> Films { get; } = new BindingList<FilmDto>();

        private string _searchKeyword;
        public string SearchKeyword
        {
            get => _searchKeyword;
            set => SetProperty(ref _searchKeyword, value);
        }

        private string _totalTimeText;
        public string TotalTimeText
        {
            get => _totalTimeText;
            set => SetProperty(ref _totalTimeText, value);
        }

        private string _statusMessage;
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        private bool _isSearchVisible;
        public bool IsSearchVisible
        {
            get => _isSearchVisible;
            set => SetProperty(ref _isSearchVisible, value);
        }

        private bool _isTotalTimeVisible;
        public bool IsTotalTimeVisible
        {
            get => _isTotalTimeVisible;
            set => SetProperty(ref _isTotalTimeVisible, value);
        }

        public ICommand SearchCommand { get; }

        public ReportViewModel(IFilmService service, Mode mode)
        {
            _service = service;
            _mode = mode;
            IsSearchVisible = mode == Mode.SearchDescription;
            IsTotalTimeVisible = mode == Mode.Duration;
            SearchCommand = new RelayCommand(Search);
            Load();
        }

        private FilmDto ToDto(Film film) => new FilmDto
        {
            Id = film.Id,
            Title = film.Title,
            Description = film.Description,
            Duration = film.Duration,
            Grade = film.Grade
        };

        private void Load()
        {
            Films.Clear();

            if (_mode == Mode.Grade)
            {
                Fill(_service.TopMoviesGrade());
            }
            else if (_mode == Mode.Duration)
            {
                Fill(_service.TopMoviesDuration());
                TotalTimeText = _service.GetAllTime().ToString("F2");
            }
            else
            {
                StatusMessage = "Введите жанр и нажмите «Найти»";
            }
        }

        private void Fill(List<Film> list)
        {
            foreach (Film f in list)
                Films.Add(ToDto(f));
        }

        private void Search()
        {
            Films.Clear();
            if (string.IsNullOrWhiteSpace(SearchKeyword)) { StatusMessage = "Введите жанр"; return; }
            List<Film> list = _service.SearchMoviesDescription(SearchKeyword);
            if (list.Count == 0) { StatusMessage = "Ничего не найдено"; return; }
            StatusMessage = string.Empty;
            Fill(list);
        }
    }
}