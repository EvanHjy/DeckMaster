using DeckMaster.Models;
using DeckMaster.Repositories;
using DeckMaster.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Transactions;

namespace DeckMaster.Controllers
{
    [Authorize(Roles = "Manager")]
    public class TransactionController : Controller
    {
        private readonly TransRepo _trans;
        public TransactionController(TransRepo trans)
        {
            _trans = trans;
        }
        public IActionResult Index(string sortOrder, string searchString,int? pageNumber)
        {

                // Determine next sort directions for each column
                ViewBag.EmailSortParm = string.IsNullOrEmpty(sortOrder) || sortOrder == "email_asc"
                                       ? "email_desc"
                                       : "email_asc";

                ViewBag.TransIDSortParm = sortOrder == "transid_asc"
                                       ? "transid_desc"
                                       : "transid_asc";

                ViewBag.AmountSortParm = sortOrder == "price_asc"
                                        ? "price_desc"
                                        : "price_asc";
                ViewBag.PayerSortParm = sortOrder == "payer_asc"
                                        ? "payer_desc"
                                        : "payer_asc";

                ViewBag.CurrentFilter = searchString;

                ViewBag.CurrentSort = sortOrder;

                int pageSize = 5;                  // Number of items per page
                int currentPage = pageNumber ?? 1;


            var details = _trans.GetAllTransactions();     

            if (!string.IsNullOrEmpty(searchString))
            {
                details = details.Where(d=> d.TansId.Contains(searchString)).ToList();
            }
            // Apply sorting based on sortOrder
                switch (sortOrder)
                {
                    case "emailid_desc":
                        details = details.OrderByDescending(p => p.UserEmail).ToList();
                        break;

                    case "emailid_asc":
                        details = details.OrderBy(p => p.UserEmail).ToList();
                        break;
                    case "transid_desc":
                        details = details.OrderByDescending(p => p.TansId).ToList();
                        break;

                    case "transid_asc":
                        details = details.OrderBy(p => p.TansId).ToList();
                        break;

                    case "price_desc":
                        details = details.OrderByDescending(p => p.Amount).ToList();
                        break;

                    case "price_asc":
                        details = details.OrderBy(p => p.Amount).ToList();
                        break;

                    case "payer_desc":
                        details = details.OrderByDescending(p => p.PayerDetail).ToList();
                        break;

                    default:
                        details = details.OrderBy(p => p.PayerDetail).ToList();
                        break;
                }
            var paginatedProducts = PaginatedList<UserTransaction>.Create(details, currentPage, pageSize);

            return View(paginatedProducts);

        }
    }
}
