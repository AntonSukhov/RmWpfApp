using RM.App.ViewModels;
using System;

namespace RM.App.Dependencies.WorkTypes
{
    /// <summary>
    /// Контейнер зависимостей, используемых моделью <see cref="WorkTypesViewModel"/>.
    /// </summary>
    public class Container
    {
        /// <summary>
        /// Получает фабрики.
        /// </summary>
        /// <value>Фабрики.</value>
        public Factories Factories { get; }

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
        /// <param name="factories">Фабрики.</param>
        /// <param name="services">Сервисы.</param>
        /// <param name="mappers">Мапперы.</param>
        public Container(Factories factories,
                         Services services,
                         Mappers mappers)
        {
            Factories = factories
                ?? throw new ArgumentNullException(nameof(factories));
            Services = services
                ?? throw new ArgumentNullException(nameof(services));
            Mappers = mappers
                ?? throw new ArgumentNullException(nameof(mappers));
        }
    }
}
