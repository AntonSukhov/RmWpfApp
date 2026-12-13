using Infrastructure.Foundation.Bindings;
using RM.Api.Enums;
using System;

namespace RM.App.Models
{
    /// <summary>
    /// Модель исполнителя договора.
    /// </summary>
    public class Performer : NotifyPropertyChangedValueStoreBase
    {
        /// <summary>
        /// Получает или задает ИД исполнителя.
        /// </summary>
        /// <value>ИД исполнителя.</value>
        public Guid Id
        {
            get => GetValue<Guid>();
            set => SetValue(value);
        }

        /// <summary>
        /// Получает или задает ИД истории исполнителя.
        /// </summary>
        /// <value>ИД истории исполнителя.</value>
        public Guid EntityId
        {
            get => GetValue<Guid>();
            set => SetValue(value);
        }

        /// <summary>
        /// Получает или задает фамилию исполнителя.
        /// </summary>
        /// <value>Фамилия исполнителя.</value>
        public string Surname
        {
            get => GetValue<string>();
            set => SetValue(value);
        }

        /// <summary>
        /// Получает или задает имя исполнителя.
        /// </summary>
        /// <value>Имя исполнителя.</value>
        public string Name
        {
            get => GetValue<string>();
            set => SetValue(value);
        }

        /// <summary>
        /// Получает или задает отчество исполнителя.
        /// </summary>
        /// <value>Отчество исполнителя.</value>
        public string Patronymic
        {
            get => GetValue<string>();
            set => SetValue(value);
        }

        /// <summary>
        /// Получает или задает пол исполнителя.
        /// </summary>
        /// <value>Пол исполнителя.</value>
        public GenderEnum Gender
        {
            get => GetValue<GenderEnum>();
            set => SetValue(value);
        }

        /// <summary>
        /// Получает или задает СНИЛС исполнителя.
        /// </summary>
        /// <value>СНИЛС исполнителя.</value>
        public string Snils
        {
            get => GetValue<string>();
            set => SetValue(value);
        }

        /// <summary>
        /// Получает или задает ИНН исполнителя.
        /// </summary>
        /// <value>ИНН исполнителя.</value>
        public string Inn
        {
            get => GetValue<string>();
            set => SetValue(value);
        }

        /// <summary>
        /// Получает или задает номер паспорта исполнителя.
        /// </summary>
        /// <value>Номер паспорта исполнителя.</value>
        public string PassportNumber
        {
            get => GetValue<string>();
            set => SetValue(value);
        }
    }
}
