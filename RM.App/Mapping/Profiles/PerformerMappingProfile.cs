using AutoMapper;
using RM.Api.DTOs.Requests;
using RM.Api.DTOs.Responses;
using RM.App.Models;

namespace RM.App.Mapping.Profiles
{
    /// <summary>
    /// Профиль AutoMapper для настроек преобразований между:
    /// <list type="bullet">
    ///   <item><see cref="PerformerResponse"/> (из Api)</item>
    ///   <item><see cref="PerformerCreationRequest"/> (запрос создания, из Api)</item>
    ///   <item><see cref="Performer"/> (из <see cref="Models"/>)</item>
    /// </list>
    /// </summary>
    public class PerformerMappingProfile : Profile
    {
        /// <summary>
        /// Инициализирует экземпляр <see cref="PerformerMappingProfile"/>.
        /// </summary>
        public PerformerMappingProfile()
        {
            CreateMap<PerformerResponse, Performer>();
            CreateMap<Performer, PerformerCreationRequest>()
                .ForMember(destination => destination.PassportIssueDate,
                           options => options.MapFrom(source => source.PassportIssueDate ?? default))
                .ForMember(destination => destination.PassportBirthDate,
                           options => options.MapFrom(source => source.PassportBirthDate ?? default));
        }
    }
}
