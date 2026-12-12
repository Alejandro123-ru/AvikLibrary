using AvikLibrary.Api.v1.dto.Loan;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AvikLibrary.Core.Services.ForApi.Interfaces
{
    public interface ILoanService
    {
        Task<List<GetLoanResponse>> GetAllLoans(int page, int pageSize, int? readerId, bool? overdueOnly);
        Task<GetLoanResponse?> GetLoanById(int id);
        Task CreateLoan(CreateLoan dto);
        Task ReturnLoan(ReturnLoan dto);
        Task DeleteLoan(int id);
    }
}