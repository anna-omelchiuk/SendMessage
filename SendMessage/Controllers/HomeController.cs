using Microsoft.AspNetCore.Mvc;
using SendMessage.Models;
using SendMessage.EmailService;
using SendMessage.Filters;
using SendMessage.Services;
using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace SendMessage.Controllers
{
    public class HomeController : Controller
    {
        private readonly LetterStore _store;
        private readonly IEmailSender _emailSender;

        public HomeController(LetterStore store, IEmailSender emailSender)
        {
            _store = store;
            _emailSender = emailSender;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new LetterForm());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(LetterForm form)
        {
            if (!ModelState.IsValid)
                return View(form);

            var now = DateTime.Now;
            var deliverAt = form.DeliverIn == "test" ? now.AddMinutes(1) : now.AddMonths(int.Parse(form.DeliverIn));

            var letter = new Letter
            {
                Email = form.Email,
                Text = form.Text,
                CreatedAt = now,
                DeliverAt = deliverAt
            };
            _store.Add(letter);

            var confirm = new Message(
                new[] { letter.Email },
                "SendMessage: ваш лист збережено",
                $"<h2 style='color:#1d3fbf;'>Ваш лист у безпеці!</h2>" +
                $"<p>Ви отримаєте його <b>{deliverAt:dd.MM.yyyy HH:mm}</b>.</p>");
            await _emailSender.SendEmailAsync(confirm);

            return RedirectToAction(nameof(Sent), new { id = letter.Id });
        }

        public IActionResult Sent(Guid id)
        {
            var letter = _store.GetAll().FirstOrDefault(l => l.Id == id);
            if (letter == null) return RedirectToAction(nameof(Index));
            return View(letter);
        }

        public IActionResult Letters()
        {
            var letters = _store.GetAll().OrderByDescending(l => l.CreatedAt).ToList();
            return View(letters);
        }
    }
}
