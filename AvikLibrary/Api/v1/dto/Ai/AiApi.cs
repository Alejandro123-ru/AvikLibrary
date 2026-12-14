namespace AvikLibrary.Api.v1.dto.Ai
{
    public class AiApiRequest
    {
        /// <summary> Используемая модель </summary>
        public string model { get; set; } = null!;
        /// <summary> Список сообщений </summary>
        public List<Message> messages { get; set; } = null!;
        /// <summary> Использовать поточный ответ </summary>
        public bool stream { get; set; }
        /// <summary> Повторяющиеся слова </summary>
        public int repetition_penalty { get; set; }

        public class Message
        {
            /// <summary> Роль </summary>
            public string role { get; set; }
            /// <summary> Содержимое </summary>
            public string content { get; set; }
        }
    }

    public class AiApiResponse
    {
        /// <summary> Список вариантов ответов, сгенерированных моделью </summary>
        public List<Choice> choices { get; set; } = null!;
        /// <summary> Временная метка создания ответа (Unix timestamp) </summary>
        public int created { get; set; }
        /// <summary> Модель </summary>
        public string model { get; set; } = null!;
        /// <summary> Тип объекта (обычно "chat.completion" для чат-запросов) </summary>
        public string @object { get; set; } = null!;
        /// <summary> Использование токенов </summary>
        public Usage usage { get; set; }

        public class Usage
        {
            /// <summary> Количество токенов, потраченных на генерацию ответа (completion) </summary>
            public int completion_tokens { get; set; }
            /// <summary> Количество токенов во входном промпте (запросе пользователя) </summary>
            public int prompt_tokens { get; set; }
            /// <summary> Количество токенов, использованных системными сообщениями </summary>
            public int system_tokens { get; set; }
            /// <summary> Общее количество токенов (prompt + completion + system) </summary>
            public int total_tokens { get; set; }
        }

        public class Choice
        {
            /// <summary>
            /// Причина завершения генерации:
            /// "stop" - естественное завершение,
            /// "length" - достигнут лимит токенов,
            /// "content_filter" - фильтр контента и т.д.
            /// </summary>
            public string finish_reason { get; set; } = null!;
            /// <summary> Индекс варианта ответа (начинается с 0) </summary>
            public int index { get; set; }
            /// <summary> Сообщение, сгенерированное моделью </summary>
            public AiApiRequest.Message message { get; set; } = null!;
        }
    }

    public class AiApiGetToken
    {
        /// <summary>
        /// Токен
        /// </summary>
        public string access_token { get; set; } = null!;
        /// <summary>
        /// Срок когда токен истекает
        /// </summary>
        public string expires_at { get; set; } = null!;
    }
}
