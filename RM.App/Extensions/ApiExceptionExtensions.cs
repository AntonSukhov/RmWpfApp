using RM.Api.GeneratedApiClients;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace RM.App.Extensions
{
    /// <summary>
    /// Методы расширения для <see cref="ApiException"/>.
    /// </summary>
    public static class ApiExceptionExtensions
    {
        private const int UnprocessableEntityStatusCode = 422;

        /// <summary>
        /// Определяет, является ли ошибка ошибкой валидации входных данных (HTTP 422).
        /// </summary>
        /// <param name="exception">Ошибка вызова API.</param>
        /// <returns><see langword="true"/>, если сервер отклонил данные из-за ошибок валидации.</returns>
        public static bool IsValidationError(this ApiException exception)
            => exception.StatusCode == UnprocessableEntityStatusCode;

        /// <summary>
        /// Формирует текст ошибок валидации из тела ответа (<c>ValidationProblemDetails</c>).
        /// </summary>
        /// <param name="exception">Ошибка вызова API.</param>
        /// <returns>Сообщения по каждому полю, по одному в строке; общее сообщение, если тело ответа не распознано.</returns>
        /// <remarks>
        /// Ошибки приходят в виде словаря «имя поля → список сообщений» в свойстве <c>errors</c>.
        /// Имена полей и сообщения формируются на сервере на русском языке.
        /// </remarks>
        public static string GetValidationErrorsText(this ApiException exception)
        {
            var lines = new List<string>();

            if (!string.IsNullOrWhiteSpace(exception.Response))
            {
                try
                {
                    using (var document = JsonDocument.Parse(exception.Response))
                    {
                        if (document.RootElement.TryGetProperty("errors", out var errors)
                            && errors.ValueKind == JsonValueKind.Object)
                        {
                            foreach (var error in errors.EnumerateObject())
                            {
                                foreach (var message in error.Value.EnumerateArray())
                                {
                                    lines.Add($"{error.Name}: {message}");
                                }
                            }
                        }
                    }
                }
                catch (JsonException)
                {
                    // Тело ответа не является ожидаемым JSON — показывается общее сообщение.
                }
            }

            return lines.Count > 0
                ? string.Join(Environment.NewLine, lines)
                : "Сервер отклонил введённые данные.";
        }
    }
}
