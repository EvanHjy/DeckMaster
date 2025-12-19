using DeckMaster.Data;
using DeckMaster.Models;
using DeckMaster.Repositories;
using DeckMaster.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace PayPalDemo.Controllers
{
    public class ShopController : Controller
    {
        private readonly ProductRepo _productRepo;
        private readonly TransRepo _transRepo;

        // Constructor receives the context through dependency injection.
        public ShopController(ApplicationDbContext context, ProductRepo productRepo, TransRepo transRepo)
        {
            _productRepo = productRepo;
            _transRepo = transRepo;
        }

        public IActionResult Index()
        {
            IEnumerable<ProductVM> products = _productRepo.GetAllProducts();

            return View("Index", products);
        }

        public IActionResult PayPalConfirmation(PayPalConfirmationModel model)
        {
            var userEmail = User.Identity.Name;

            var mapToEnetiy = new UserTransaction
            {
                UserEmail = userEmail,
                TansId = model.TransactionId,
                Amount = model.Amount,
                PayerDetail = model.PayerName,
            };

            _transRepo.SaveTransHis(mapToEnetiy);

            return View(model);
        }

    }
}
