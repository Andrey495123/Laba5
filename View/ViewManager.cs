using System;
using System.Collections.Generic;
using System.Windows;
using Presenter;

namespace View
{
    public class ViewManager
    {
        private readonly Dictionary<BaseViewModel, BaseView> _views =
            new Dictionary<BaseViewModel, BaseView>();

        private ViewModelManager _viewModelManager;

        public void Show()
        {
            _viewModelManager = PresenterBootstrapper.CreateViewModelManager();
            _viewModelManager.ViewModelReady += OnViewModelReady;
            _viewModelManager.Initialize();
        }

        private void OnViewModelReady(BaseViewModel viewModel)
        {
            BaseView view;

            if (!_views.TryGetValue(viewModel, out view))
            {
                view = CreateView(viewModel);
                _views.Add(viewModel, view);
            }

            view.DataContext = viewModel;

            Window window = new Window
            {
                Content = view,
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };

            window.Show();
        }

        private BaseView CreateView(BaseViewModel viewModel)
        {
            if (viewModel is MainViewModel) return new MainView();
            if (viewModel is FilmViewModel) return new FilmView();
            if (viewModel is ReportViewModel) return new ReportView();

            throw new InvalidOperationException("Неизвестная ViewModel");
        }
    }
}