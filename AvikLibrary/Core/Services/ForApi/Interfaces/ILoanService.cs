using AvikLibrary.Api.v1.dto.Loan;

namespace AvikLibrary.Core.Services.ForApi.Interfaces
{
    public interface ILoanService
    {
        Task<GetLoanResponse> GetLoanByIdAsync(int loanId);
        Task<GetLoansResponse> GetAllLoansAsync(int page, int pageSize);
        Task<PostLoanResponse> CreateLoanAsync(PostLoanRequest request);
    }
}
