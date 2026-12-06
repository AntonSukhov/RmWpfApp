using System;

namespace RM.App.Dependencies.Performers
{
    /// <summary>
    /// Контейнер зависимостей, используемых моделью представления исполнителей договоров.
    /// </summary>
    public class Container
    {
        /// <summary>
        /// Получает сервисы.
        /// </summary>
        /// <value>Сервисы.</value>
        public Services Services { get; }

        /// <summary>
        /// Получает преобразователи объектов из одного типа в другой.
        /// </summary>
        /// <value>Мапперы.</value>
        public Mappers Mappers { get; }

        /// <summary>
        /// Инициализирует экземпляр <see cref="Container"/>.
        /// </summary>
        /// <param name="services">Сервисы.</param>
        /// <param name="mappers">Мапперы.</param>
        public Container(Services services,
                         Mappers mappers)
        {
            Services = services
                ?? throw new ArgumentNullException(nameof(services));
            Mappers = mappers
                ?? throw new ArgumentNullException(nameof(mappers));
        }
    }
}
