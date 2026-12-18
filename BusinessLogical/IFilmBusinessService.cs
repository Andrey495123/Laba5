using Model;
using System.Collections.Generic;

namespace BusinessLogical
{
    /// <summary>
    /// Интерфейс для выполнения бизнес-функций: чтения, сортировки, фильтрации и вычислений.
    /// Отвечает только за анализ и получение данных.
    /// </summary>
    public interface IFilmBusinessService
    {
        /// <summary>
        /// Возвращает список всех фильмов из базы данных.
        /// </summary>
        /// <returns>Список объектов Film.</returns>
        List<Film> GetAll();

        /// <summary>
        /// Возвращает общее количество фильмов в базе данных.
        /// </summary>
        /// <returns>Целое число - количество фильмов.</returns>
        int GetFilmCount();

        /// <summary>
        /// Возвращает список фильмов, отсортированных по убыванию продолжительности.
        /// </summary>
        /// <returns>Список объектов Film.</returns>
        List<Film> TopMoviesDuration();

        /// <summary>
        /// Возвращает список фильмов, отсортированных по убыванию оценки.
        /// </summary>
        /// <returns>Список объектов Film.</returns>
        List<Film> TopMoviesGrade();

        /// <summary>
        /// Ищет фильмы, жанр (описание) которых содержит заданное ключевое слово.
        /// Поиск выполняется без учета регистра.
        /// </summary>
        /// <param name="keyword">Слово или фраза для поиска по жанру.</param>
        /// <returns>Список найденных фильмов.</returns>
        List<Film> SearchMoviesDescription(string keyword);

        /// <summary>
        /// Вычисляет среднюю продолжительность всех фильмов.
        /// </summary>
        /// <returns>Средняя продолжительность в минутах. Возвращает 0, если список пуст.</returns>
        double AverageDuration();

        /// <summary>
        /// Вычисляет общую продолжительность всех фильмов (суммарное время).
        /// </summary>
        /// <returns>Общая продолжительность в минутах.</returns>
        double GetAllTime();
    }
}

