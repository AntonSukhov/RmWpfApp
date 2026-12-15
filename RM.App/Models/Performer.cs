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

        /// <summary>
        /// Получает или задает серию паспорта исполнителя.
        /// </summary>
        /// <value>Серия паспорта исполнителя.</value>
        public string PassportSeries
        {
            get => GetValue<string>();
            set => SetValue(value);
        }

        /// <summary>
        /// Получает или задает место выдачи паспорта исполнителя.
        /// </summary>
        /// <value>Место выдачи паспорта исполнителя.</value>
        public string PassportIssuePlace
        {
            get => GetValue<string>();
            set => SetValue(value);
        }

        /// <summary>
        /// Получает или задает дату выдачи паспорта исполнителя.
        /// </summary>
        /// <value>Дата выдачи паспорта исполнителя.</value>
        public DateTime? PassportIssueDate
        {
            get => GetValue<DateTime?>();
            set => SetValue(value);
        }

        /// <summary>
        /// Получает или задает код подразделения паспорта исполнителя.
        /// </summary>
        /// <value>Код подразделения паспорта исполнителя.</value>
        public string PassportDepartmentCode
        {
            get => GetValue<string>();
            set => SetValue(value);
        }

        /// <summary>
        /// Получает или задает место рождения в паспорте исполнителя.
        /// </summary>
        /// <value>Место рождения в паспорте исполнителя.</value>
        public string PassportBirthPlace
        {
            get => GetValue<string>();
            set => SetValue(value);
        }

        /// <summary>
        /// Получает или задает дату рождения в паспорте исполнителя.
        /// </summary>
        /// <value>Дата рождения в паспорте исполнителя.</value>
        public DateTime? PassportBirthDate
        {
            get => GetValue<DateTime?>();
            set => SetValue(value);
        }

        /// <summary>
        /// Получает или задает адрес регистрации в паспорте исполнителя.
        /// </summary>
        /// <value>Адрес регистрации в паспорте исполнителя.</value>
        public string PassportRegistrationPlace
        {
            get => GetValue<string>();
            set => SetValue(value);
        }

        /// <summary>
        /// Получает или задает дату и время создания исполнителя.
        /// </summary>
        /// <value>Дата и время создания исполнителя.</value>
        public DateTime CreateDate
        {
            get => GetValue<DateTime>();
            set => SetValue(value);
        }

        /// <summary>
        /// Получает или задает дату и время редактирования исполнителя.
        /// </summary>
        /// <value>Дата и время редактирования исполнителя.</value>
        public DateTime? EditDate
        {
            get => GetValue<DateTime?>();
            set => SetValue(value);
        }

        /// <summary>
        /// Получает или задает создателя исполнителя.
        /// </summary>
        /// <value>Создатель исполнителя.</value>
        public string Creator
        {
            get => GetValue<string>();
            set => SetValue(value);
        }

        /// <summary>
        /// Получает или задает редактора исполнителя.
        /// </summary>
        /// <value>Редактор исполнителя.</value>
        public string Editor
        {
            get => GetValue<string>();
            set => SetValue(value);
        }
    }
}
