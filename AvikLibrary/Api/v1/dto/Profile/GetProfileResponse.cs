namespace AvikLibrary.Api.v1.dto.Profile
{
    public class GetProfileResponse
    {
        // === Данные учётной записи ===
        public int UserId { get; set; }
        public string Login { get; set; } = string.Empty; // email
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string FullName { get; set; } = string.Empty;

        // === Роль ===
        public int Role { get; set; } // 0 = библиотекарь, 1 = студент, 2 = преподаватель
        public string RoleName { get; set; } = string.Empty;

        // === Данные читателя (заполняются, если у пользователя есть ReaderId) ===
        public int? ReaderId { get; set; }
        public string? TicketNumber { get; set; } // билет читателя
        public string? ReaderFullName { get; set; }
        public string? Category { get; set; } // student / teacher
        public string? GroupName { get; set; } // только для студента
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public DateTime? RegisteredAt { get; set; }
        public bool IsActive { get; set; }
        public int ReservationCount { get; set; }

        // === Статистика ===
        public ProfileStatistics Statistics { get; set; } = new();

        // === Текущие аренды (только для студента и преподавателя) ===
        public List<ProfileLoanDto> ActiveLoans { get; set; } = new();
    }

    public class ProfileStatistics
    {
        // Общее для всех ролей
        public int BooksTakenTotal { get; set; }
        public int BooksOverdueTotal { get; set; }
        public string? PopularDiscipline { get; set; }

        // Только для библиотекаря
        public int? RequestsReviewedTotal { get; set; }

        // Только для преподавателя
        public int? RequestsCreatedTotal { get; set; }
    }

    public class ProfileLoanDto
    {
        public int LoanId { get; set; }
        public int BookCopyId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public string InventoryNumber { get; set; } = string.Empty;
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; } = string.Empty; // active / overdue
        public decimal? FineAmount { get; set; }
    }
}
