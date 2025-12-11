using ServerSide.BLL.DTO;

namespace ServerSide.BLL.Interface
{
    public interface IEmailService
    {
        Task<bool> SendEmailAsync(EmailDto emailDto, CancellationToken cancellationToken = default);
        Task<bool> SendEmailAsync(string to, string subject, string body, bool isHtml = true, CancellationToken cancellationToken = default);
    }
}


