using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace pr15
{
    public class IndexEntry
    {
        private Dictionary<string, List<int>> Entries = new Dictionary<string, List<int>>(StringComparer.OrdinalIgnoreCase);
        public void Add(string word, List<int> pages)
        {
            string key = word;

            if (!Entries.ContainsKey(key))
            {
                Entries[key] = new List<int>();
            }

            foreach (int p in pages)
            {
                if (Entries[key].Count < 10 && !Entries[key].Contains(p))
                    Entries[key].Add(p);
            }

            Entries[key].Sort();
        }
        public List<string> GetAll()
        {
            List<string> result = new List<string>();
            foreach (var kvp in Entries.OrderBy(kvp => kvp.Key))
            {
                result.Add($"{kvp.Key}: {string.Join(", ", kvp.Value)}");
            }
            return result;
        }
        public List<int> FindPages(string word)
        {
            return Entries.ContainsKey(word) ? Entries[word] : null;
        }
        public bool Delete(string word)
        {
            return Entries.Remove(word);
        }
        public void LoadFromFile(string path)
        {
            Entries.Clear();
            string[] lines = File.ReadAllLines(path);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split(':');
                if (parts.Length < 2) continue;

                string word = parts[0].Trim();
                string[] pagesStr = parts[1].Trim().Split(',');

                List<int> pages = new List<int>();
                foreach (string p in pagesStr)
                {
                    if (int.TryParse(p.Trim(), out int page) && pages.Count < 10)
                        pages.Add(page);
                }

                if (pages.Count > 0)
                {
                    Add(word, pages);
                }
            }
        }
        public void SaveToFile(string path)
        {
            File.WriteAllLines(path, GetAll());
        }
    }
}
