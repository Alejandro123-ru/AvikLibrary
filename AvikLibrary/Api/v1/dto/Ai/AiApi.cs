namespace AvikLibrary.Api.v1.dto.Ai
{
    public class AiApiRequest
    {
        public string model { get; set; } = null!;
        public List<Message> messages { get; set; } = null!;
        public bool stream { get; set; }
        public int repetition_penalty { get; set; }

        public class Message
        {
            public string role { get; set; } = null!;
            public string content { get; set; } = null!;
        }
    }

    public class AiApiResponse
    {
        public List<Choice> choices { get; set; } = null!;
        public int created { get; set; }
        public string model { get; set; } = null!;
        public string @object { get; set; } = null!;
        public Usage usage { get; set; } = null!;

        public class Usage
        {
            public int completion_tokens { get; set; }
            public int prompt_tokens { get; set; }
            public int system_tokens { get; set; }
            public int total_tokens { get; set; }
        }

        public class Choice
        {
            public string finish_reason { get; set; } = null!;
            public int index { get; set; }
            public AiApiRequest.Message message { get; set; } = null!; //Ответ модели
        }
    }

}
