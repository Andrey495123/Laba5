namespace BusinessLogical
{
    /// <summary>
    /// Интерфейс для выполнения CRUD-операций (создание, чтение, обновление, удаление) над фильмами.
    /// Отвечает только за изменение данных.
    /// </summary>
    public interface IFilmCrudService
    {
        /// <summary>
        /// Добавляет новый фильм в базу данных.
        /// </summary>
        /// <param name="id">Уникальный идентификатор фильма. Отрицательные значения приводятся к положительным.</param>
        /// <param name="title">Название фильма.</param>
        /// <param name="description">Жанр или краткое описание фильма.</param>
        /// <param name="duration">Продолжительность фильма в минутах.</param>
        /// <param name="grade">Оценка фильма (от 0 до 10).</param>
        void AddFilm(int id, string title, string description, double duration, double grade);

        /// <summary>
        /// Обновляет данные уже существующего фильма.
        /// </summary>
        /// <param name="id">Идентификатор фильма, который нужно изменить.</param>
        /// <param name="title">Новое название фильма.</param>
        /// <param name="description">Новый жанр или описание.</param>
        /// <param name="duration">Новая продолжительность в минутах.</param>
        /// <param name="grade">Новая оценка фильма.</param>
        void UpdateFilm(int id, string title, string description, double duration, double grade);

        /// <summary>
        /// Удаляет фильм из базы данных по его идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор фильма для удаления.</param>
        void RemoveFilm(int id);

        /// <summary>
        /// Проверяет, существует ли фильм с указанным идентификатором.
        /// </summary>
        /// <param name="id">Идентификатор фильма для поиска.</param>
        /// <returns>Возвращает true, если фильм найден, иначе false.</returns>
        bool SearchFilm(int id);
    }
}

