using ATM_Core_WebAPI_Backend.DTO;

namespace ATM_Core_WebAPI_Backend.Services
{
    public interface IAccountService
    {
        Task<(bool Success, string Message, decimal NewBalance)> DepositAsync(
            string accountNumber,
            decimal amount,
            string description
        );
        Task<(bool Success, string Message, decimal RemainingBalance)> WithdrawAsync(
            string accountNumber,
            decimal amount,
            string description
        );
        Task<BalaceResponse> GetBalanceAsync(string accountNumber);
        Task<IEnumerable<MiniStatementResponse>> GetMiniStatementAsync(
            string accountNumber,
            int count = 5
        );
    }
}