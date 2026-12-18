using BusinessLogical;
using Ninject;

namespace Presenter
{
    public static class PresenterBootstrapper
    {
        public static ViewModelManager CreateViewModelManager()
        {
            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            IFilmService service = kernel.Get<IFilmService>();
            return new ViewModelManager(service);
        }
    }
}