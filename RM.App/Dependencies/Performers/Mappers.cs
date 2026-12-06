using Infrastructure.Mapping.Interfaces;
using RM.Api.DTOs.Responses;
using RM.App.Models;
using System;

namespace RM.App.Dependencies.Performers
{
    /// <summary>
    /// Мапперы, используемые моделью представления исполнителей договоров.
    /// </summary>
    public class Mappers
    {
        /// <summary>
        /// Получает преобразователь <see cref="PerformerResponse"/> в <see cref="Performer"/>.
        /// </summary>
        /// <value>Маппер исполнителя договора.</value>
        public IMapper<PerformerResponse, Performer> PerformerMapper { get; }

        /// <summary>
        /// Инициализирует экземпляр <see cref="Mappers"/>.
        /// </summary>
        /// <param name="performerMapper">Маппер исполнителя договора.</param>
        public Mappers(IMapper<PerformerResponse, Performer> performerMapper)
        {
            PerformerMapper = performerMapper
                ?? throw new ArgumentNullException(nameof(performerMapper));
        }
    }
}
