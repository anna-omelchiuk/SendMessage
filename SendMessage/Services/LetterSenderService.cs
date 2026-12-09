using SendMessage.EmailService;
using System.Net;

namespace SendMessage.Services
{
    public class LetterSenderService : BackgroundService
    {
        private readonly LetterStore _store;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<LetterSenderService> _logger;

        public LetterSenderService(LetterStore store, IServiceScopeFactory scopeFactory, ILogger<LetterSenderService> logger)
        {
            _store = store;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var dueLetters = _store.GetAll().Where(l => !l.IsSent && l.DeliverAt <= DateTime.Now).ToList();

                foreach (var letter in dueLetters)
                {
                    try
                    {
                        using var scope = _scopeFactory.CreateScope();
                        var sender = scope.ServiceProvider.GetRequiredService<IEmailSender>();

                        var body =
                            $"<h2 style='color:#1d3fbf;'>Лист від тебе з минулого</h2>" +
                            $"<p style='color:gray;'>Написано {letter.CreatedAt:dd.MM.yyyy HH:mm}</p>" +
                            $"<div style='font-size:16px;white-space:pre-wrap;'>{WebUtility.HtmlEncode(letter.Text)}</div>";

                        await sender.SendEmailAsync(new Message(
                            new[] { letter.Email },
                            "Лист від тебе з минулого — FutureMe",
                            body));

                        _store.MarkSent(letter.Id);
                        _logger.LogInformation("Лист {Id} надіслано на {Email}", letter.Id, letter.Email);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Не вдалося надіслати лист {Id}", letter.Id);
                    }
                }

                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }
    }
}
