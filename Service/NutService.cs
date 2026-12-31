using Microsoft.Extensions.DependencyInjection;
using core.Interfaces;
using core.Models;
using System.Linq;

namespace core.Services
{
    public class NutService : INutService
    {
        private readonly INutRepository repository;
        private readonly int activeUserId;

        public NutService(INutRepository repository, IActiveUser activeUser)
        {
            this.repository = repository;
            this.activeUserId = activeUser.ActiveUser?.Id
                ?? throw new System.InvalidOperationException("Active user is required");
        }

        public List<NutDetails> GetAll() => repository
            .GetAll()
            .Where(n => n.UserId == activeUserId)
            .ToList();

        public NutDetails? Get(int id)
        {
            var nut = repository.Get(id);
            return nut?.UserId == activeUserId ? nut : null;
        }

        public void Add(NutDetails nut)
        {
            nut.UserId = activeUserId;
            repository.Add(nut);
        }

        public void Delete(int id)
        {
            var nut = repository.Get(id);
            if (nut is null || nut.UserId != activeUserId)
                return;

            repository.Delete(id);
        }

        public void Update(int id, NutDetails nut)
        {
            var existingNut = repository.Get(id);
            if (existingNut is null || existingNut.UserId != activeUserId)
                return;

            nut.Id = id;
            nut.UserId = activeUserId;
            repository.Update(nut);
        }

        public int Count => GetAll().Count;
    }

    // מחלקה עליונה (לא מקוננת) — אחרת אי אפשר להגדיר בה extension method
    public static partial class NutExtensions
    {
        public static IServiceCollection AddNut(this IServiceCollection services)
        {
            services.AddSingleton<INutRepository, NutRepository>();
            services.AddScoped<INutService, NutService>();
            return services;
        }
    }
}
