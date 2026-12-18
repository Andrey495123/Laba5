using BusinessLogical;
using Shared;
using System;

namespace Presenter
{
    public class ViewModelManager
    {
        private readonly IFilmService _service;

        public event Action<BaseViewModel> ViewModelReady;

        public ViewModelManager(IFilmService service)
        {
            _service = service;
        }

        public void Initialize()
        {
            ViewModelReady?.Invoke(new MainViewModel(this, _service));
        }

        public void ShowFilms()
        {
            ViewModelReady?.Invoke(new FilmViewModel(_service));
        }

        public void ShowReport(Mode mode)
        {
            ViewModelReady?.Invoke(new ReportViewModel(_service, mode));
        }
    }
}