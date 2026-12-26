using System.Text.RegularExpressions;
using AvikLibrary.Core.Middleware;

namespace AvikLibrary.Core.Services.ForService
{
    public static class Validator
    {
        public static void StringField(string fieldName, string? field, int length = 0, int minLength = 0)
        {
            if (string.IsNullOrWhiteSpace(field))
                throw new ApiException($"Поле {fieldName} не должно быть пустым!", 400);

            var len = field.Trim().Length;

            if (minLength > 0 && len < minLength)
                throw new ApiException($"Поле {fieldName} должно содержать минимум {minLength} символов!", 400);

            if (length > 0 && len > length)
                throw new ApiException($"Поле {fieldName} не должно превышать {length} символов!", 400);
        }

        // Необязательное строковое поле: проверяет длину, только если значение есть
        public static void OptionalStringField(string fieldName, string? field, int length = 0)
        {
            if (string.IsNullOrWhiteSpace(field)) return;
            if (length > 0 && field.Trim().Length > length)
                throw new ApiException($"Поле {fieldName} не должно превышать {length} символов!", 400);
        }

        // ---------- Числа ----------

        public static void IntField(string fieldName, int value, int min = int.MinValue, int max = int.MaxValue)
        {
            if (value < min || value > max)
                throw new ApiException($"Поле {fieldName} должно быть в диапазоне от {min} до {max}!", 400);
        }

        // Для обязательного int в DTO: null → ошибка, иначе проверка диапазона
        public static void IntField(string fieldName, int? value, int min = int.MinValue, int max = int.MaxValue)
        {
            if (value is null)
                throw new ApiException($"Поле {fieldName} не должно быть пустым!", 400);

            IntField(fieldName, value.Value, min, max);
        }

        public static void PositiveIntField(string fieldName, int? value)
        {
            if (value is null)
                throw new ApiException($"Поле {fieldName} не должно быть пустым!", 400);
            if (value <= 0)
                throw new ApiException($"Поле {fieldName} должно быть положительным числом!", 400);
        }

        public static void DecimalField(string fieldName, decimal? value, decimal min = decimal.MinValue, decimal max = decimal.MaxValue, bool required = false)
        {
            if (value is null)
            {
                if (required)
                    throw new ApiException($"Поле {fieldName} не должно быть пустым!", 400);
                return;
            }
            if (value < min || value > max)
                throw new ApiException($"Поле {fieldName} должно быть в диапазоне от {min} до {max}!", 400);
        }

        public static void YearField(string fieldName, int? value, int minYear = 1450)
        {
            if (value is null)
                throw new ApiException($"Поле {fieldName} не должно быть пустым!", 400);

            var maxYear = DateTime.UtcNow.Year + 1;
            if (value < minYear || value > maxYear)
                throw new ApiException($"Поле {fieldName} должно быть в диапазоне от {minYear} до {maxYear}!", 400);
        }

        // ---------- Форматы ----------

        public static void EmailField(string fieldName, string? field, bool required = true)
        {
            if (string.IsNullOrWhiteSpace(field))
            {
                if (required)
                    throw new ApiException($"Поле {fieldName} не должно быть пустым!", 400);
                return;
            }

            const string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$";
            if (!Regex.IsMatch(field.Trim(), pattern))
                throw new ApiException($"Поле {fieldName} содержит некорректный email!", 400);
        }

        public static void PhoneField(string fieldName, string? field, bool required = true)
        {
            if (string.IsNullOrWhiteSpace(field))
            {
                if (required)
                    throw new ApiException($"Поле {fieldName} не должно быть пустым!", 400);
                return;
            }

            const string pattern = @"^\+?[0-9\s\-()]{7,20}$";
            if (!Regex.IsMatch(field.Trim(), pattern))
                throw new ApiException($"Поле {fieldName} содержит некорректный номер телефона!", 400);
        }

        public static void IsbnField(string fieldName, string? field, bool required = true)
        {
            if (string.IsNullOrWhiteSpace(field))
            {
                if (required)
                    throw new ApiException($"Поле {fieldName} не должно быть пустым!", 400);
                return;
            }

            // Убираем дефисы и пробелы перед валидацией
            var cleaned = field.Trim().Replace("-", "").Replace(" ", "");

            const string pattern = @"^(?:\d{9}[\dXx]|\d{13})$";
            if (!Regex.IsMatch(cleaned, pattern))
                throw new ApiException($"Поле {fieldName} должно быть ISBN-10 или ISBN-13!", 400);
        }

        public static void RegexField(string fieldName, string? field, string pattern, string message, bool required = true)
        {
            if (string.IsNullOrWhiteSpace(field))
            {
                if (required)
                    throw new ApiException($"Поле {fieldName} не должно быть пустым!", 400);
                return;
            }

            if (!Regex.IsMatch(field.Trim(), pattern))
                throw new ApiException($"Поле {fieldName}: {message}", 400);
        }

        // ---------- Даты ----------

        public static void DateField(string fieldName, DateTime? value, bool required = false, DateTime? min = null, DateTime? max = null)
        {
            if (value is null)
            {
                if (required)
                    throw new ApiException($"Поле {fieldName} не должно быть пустым!", 400);
                return;
            }

            if (min.HasValue && value < min)
                throw new ApiException($"Поле {fieldName} не может быть раньше {min:yyyy-MM-dd}!", 400);

            if (max.HasValue && value > max)
                throw new ApiException($"Поле {fieldName} не может быть позже {max:yyyy-MM-dd}!", 400);
        }

        // ---------- Прочее ----------

        public static void NotNull(string fieldName, object? value)
        {
            if (value is null)
                throw new ApiException($"Поле {fieldName} не должно быть пустым!", 400);
        }

        public static void InList<T>(string fieldName, T value, IEnumerable<T> allowed)
        {
            if (value is null || !allowed.Contains(value))
                throw new ApiException($"Поле {fieldName} содержит недопустимое значение!", 400);
        }

        public static void Condition(bool condition, string message)
        {
            if (!condition)
                throw new ApiException(message, 400);
        }
    }
}

