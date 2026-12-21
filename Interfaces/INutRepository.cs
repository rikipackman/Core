using System.Collections.Generic;
using core.Models;

namespace core.Interfaces
{
    public interface INutRepository
    {
        List<NutDetails> GetAll();
        NutDetails Get(int id);
        void Add(NutDetails nut);
        void Delete(int id);
        void Update(NutDetails nut);
        int Count { get; }
    }
}
