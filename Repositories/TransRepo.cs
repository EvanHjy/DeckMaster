using DeckMaster.Data;
using DeckMaster.Models;
using System.Transactions;

namespace DeckMaster.Repositories
{
    public class TransRepo
    {
        private readonly ApplicationDbContext _context;
        public TransRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public void SaveTransHis(UserTransaction payPal)
        {
            _context.Transactions.Add(payPal);
            _context.SaveChanges();
        }

        public IEnumerable<UserTransaction> GetUserTransactions (string email)
        {
            return _context.Transactions.Where(t => t.UserEmail == email)
                                        .Select(t => new UserTransaction
                                        {
                                            UserEmail = t.UserEmail,
                                            TansId = t.TansId,
                                            Amount = t.Amount,
                                            PayerDetail = t.PayerDetail,
                                        }).ToList();
        }

        public IEnumerable<UserTransaction> GetAllTransactions()
        {
            return _context.Transactions.ToList();
        }
    }
}
