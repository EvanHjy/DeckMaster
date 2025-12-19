namespace DeckMaster.Models
{
    public class UserTransaction
    {
        public int Id { get; set; }
        public string UserEmail { get; set; }
        public string TansId { get; set; }
        public string Amount { get; set; }
        public string PayerDetail { get; set; }
    }
}
