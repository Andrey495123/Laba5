using BusinessLogical;
using Shared;
using System.Windows.Input;

namespace Presenter
{
    public class MainViewModel : BaseViewModel
    {
        private readonly ViewModelManager _manager;
        private readonly IFilmService _service;

        private string _statusMessage;
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ICommand OpenFilmsCommand { get; }
        public ICommand OpenTopDurationCommand { get; }
        public ICommand OpenTopGradeCommand { get; }
        public ICommand OpenSearchCommand { get; }
        public ICommand AverageCommand { get; }

        public MainViewModel(ViewModelManager manager, IFilmService service)
        {
            _manager = manager;
            _service = service;

            OpenFilmsCommand = new RelayCommand(() => _manager.ShowFilms());

            OpenTopDurationCommand = new RelayCommand(() =>
            {
                if (_service.GetFilmCount() == 0) { StatusMessage = "Фильмы не добавлены"; return; }
                _manager.ShowReport(Mode.Duration);
            });

            OpenTopGradeCommand = new RelayCommand(() =>
            {
                if (_service.GetFilmCount() == 0) { StatusMessage = "Фильмы не добавлены"; return; }
                _manager.ShowReport(Mode.Grade);
            });

            OpenSearchCommand = new RelayCommand(() =>
            {
                if (_service.GetFilmCount() == 0) { StatusMessage = "Фильмы не добавлены"; return; }
                _manager.ShowReport(Mode.SearchDescription);
            });

            AverageCommand = new RelayCommand(() =>
            {
                StatusMessage = $"Средняя продолжительность: {_service.AverageDuration():F2}";
            });
        }
    }
}