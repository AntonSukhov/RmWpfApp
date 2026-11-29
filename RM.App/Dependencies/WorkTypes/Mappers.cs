using Infrastructure.Mapping.Interfaces;
using RM.Api.DTOs.Responses;
using RM.App.Models;
using System;

namespace RM.App.Dependencies.WorkTypes
{
    /// <summary>
    /// Мапперы, используемые моделью представления видов работ.
    /// </summary>
    public class Mappers
    {
        /// <summary>
        /// Получает преобразователь <see cref="WorkTypeResponse"/> в <see cref="WorkType"/>.
        /// </summary>
        /// <value>Маппер вида работы.</value>
        public IMapper<WorkTypeResponse, WorkType> WorkTypeMapper { get; }

        /// <summary>
        /// Получает преобразователь <see cref="WorkUnitResponse"/> в <see cref="WorkUnit"/>.
        /// </summary>
        /// <value>Маппер единицы работы.</value>
        public IMapper<WorkUnitResponse, WorkUnit> WorkUnitMapper { get; }

        /// <summary>
        /// Инициализирует экземпляр <see cref="Mappers"/>.
        /// </summary>
        /// <param name="workTypeMapper">Маппер вида работы.</param>
        /// <param name="workUnitMapper">Маппер единицы работы.</param>
        public Mappers(IMapper<WorkTypeResponse, WorkType> workTypeMapper,
                       IMapper<WorkUnitResponse, WorkUnit> workUnitMapper)
        {
            WorkTypeMapper = workTypeMapper
                ?? throw new ArgumentNullException(nameof(workTypeMapper));
            WorkUnitMapper = workUnitMapper
                ?? throw new ArgumentNullException(nameof(workUnitMapper));
        }
    }
}
