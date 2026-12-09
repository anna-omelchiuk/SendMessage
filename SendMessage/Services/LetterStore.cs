using SendMessage.Models;
using System.Text.Json;

namespace SendMessage.Services
{
    public class LetterStore
    {
        private readonly string _path;
        private readonly object _lock = new object();

        public LetterStore(IWebHostEnvironment env)
        {
            _path = Path.Combine(env.ContentRootPath, "letters.json");
        }

        public List<Letter> GetAll()
        {
            lock (_lock)
            {
                if (!File.Exists(_path)) return new List<Letter>();
                var json = File.ReadAllText(_path);
                return JsonSerializer.Deserialize<List<Letter>>(json) ?? new List<Letter>();
            }
        }

        public void Add(Letter letter)
        {
            lock (_lock)
            {
                var letters = GetAll();
                letters.Add(letter);
                Save(letters);
            }
        }

        public void MarkSent(Guid id)
        {
            lock (_lock)
            {
                var letters = GetAll();
                var letter = letters.FirstOrDefault(l => l.Id == id);
                if (letter != null)
                {
                    letter.IsSent = true;
                    Save(letters);
                }
            }
        }

        private void Save(List<Letter> letters)
        {
            var json = JsonSerializer.Serialize(letters, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_path, json);
        }
    }
}
