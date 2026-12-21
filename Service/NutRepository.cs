using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using core.Interfaces;
using core.Models;
using Microsoft.AspNetCore.Hosting;

namespace core.Services
{
    public class NutRepository : INutRepository
    {
        private readonly List<NutDetails> nuts;
        private readonly string filePath;

        public NutRepository(IWebHostEnvironment webHost)
        {
            filePath = Path.Combine(webHost.ContentRootPath, "Data", "Nuts.json");
            using var jsonFile = File.OpenText(filePath);
            nuts = JsonSerializer.Deserialize<List<NutDetails>>(jsonFile.ReadToEnd(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? new List<NutDetails>();
        }

        private void Save() => File.WriteAllText(filePath, JsonSerializer.Serialize(nuts, new JsonSerializerOptions { WriteIndented = true }));

        public List<NutDetails> GetAll() => nuts;

        public NutDetails Get(int id) => nuts.FirstOrDefault(n => n.Id == id);

        public void Add(NutDetails nutDetails)
        {
            nutDetails.Id = nuts.Count == 0 ? 1 : nuts.Max(n => n.Id) + 1;;
            nuts.Add(nutDetails);
            Save();
        }

        public void Delete(int id)
        {
            var nut = Get(id);
            if (nut is null)
                return;

            nuts.Remove(nut);
            Save();
        }

        public void Update(NutDetails nutDetails)
        {
            var index = nuts.FindIndex(n => n.Id == nutDetails.Id);
            if (index == -1)
                return;

            nuts[index] = nutDetails;
            Save();
        }

        public int Count => nuts.Count;
    }
}