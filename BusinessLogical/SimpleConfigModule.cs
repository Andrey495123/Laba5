using DataAccessLayer;
using Model;
using Ninject.Modules;

namespace BusinessLogical
{
    public class SimpleConfigModule : NinjectModule
    {
        public override void Load()
        {
            Bind<IRepository<Film>>().To<EntityRepository<Film>>().InSingletonScope();
            Bind<IFilmCrudService>().To<FilmCrudService>().InSingletonScope();
            Bind<IFilmBusinessService>().To<FilmBusinessService>().InSingletonScope();
            Bind<IFilmService>().To<FilmService>().InSingletonScope();


        }
    }
}
