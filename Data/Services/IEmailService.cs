using DeckMaster.Models;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace DeckMaster.Data.Services
{
    public interface IEmailService
    {
        Task<Response> SendSingleEmail(ComposeEmailModel payload);
    }
}
