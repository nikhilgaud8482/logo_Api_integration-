using LogoIntegrationAPI.Data;
using LogoIntegrationAPI.Models;

namespace LogoIntegrationAPI.Services
{
    public class LogoService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public LogoService(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public Logo AddLogo(string domain)
        {
            var apiKey = _config["LogoApi:Key"];

            var logo = new Logo
            {
                Domain = domain,
                LogoUrl = $"https://img.logo.dev/{domain}?token={apiKey}"
            };

            _context.Logos.Add(logo);
            _context.SaveChanges();

            return logo;
        }

        public List<Logo> GetAll()
        {
            return _context.Logos.ToList();
        }

        public Logo? GetById(int id)
        {
            return _context.Logos.FirstOrDefault(x => x.Id == id);
        }

        public Logo? Update(int id, string domain)
        {
            var logo = _context.Logos.FirstOrDefault(x => x.Id == id);

            if (logo == null) return null;

            var apiKey = _config["LogoApi:Key"];

            logo.Domain = domain;
            logo.LogoUrl = $"https://img.logo.dev/{domain}?token={apiKey}";

            _context.SaveChanges();

            return logo;
        }

        public bool Delete(int id)
        {
            var logo = _context.Logos.FirstOrDefault(x => x.Id == id);

            if (logo == null) return false;

            _context.Logos.Remove(logo);
            _context.SaveChanges();

            return true;
        }
    }
}