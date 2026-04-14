using Microsoft.AspNetCore.Mvc;
using LogoIntegrationAPI.Services;
using LogoIntegrationAPI.Models;

namespace LogoIntegrationAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LogoController : ControllerBase
    {
        private readonly LogoService _service;

        public LogoController(LogoService service)
        {
            _service = service;
        }

        // CREATE
        [HttpPost]
        public IActionResult Create([FromBody] LogoRequest request)
        {
            var result = _service.AddLogo(request.Domain);
            return Ok(result);
        }

        // READ ALL
        [HttpGet]
        public IActionResult GetAll()
        {
            var result = _service.GetAll();

            var response = result.Select(x => new LogoResponse
            {
                Id = x.Id,
                Domain = x.Domain,
                LogoUrl = x.LogoUrl
            });

            return Ok(response);
        }

        // READ BY ID
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var logo = _service.GetById(id);

            if (logo == null)
                return NotFound();

            return Ok(new LogoResponse
            {
                Id = logo.Id,
                Domain = logo.Domain,
                LogoUrl = logo.LogoUrl
            });
        }

        // UPDATE
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] LogoRequest request)
        {
            var result = _service.Update(id, request.Domain);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var result = _service.Delete(id);

            if (!result)
                return NotFound();

            return Ok(new { message = "Deleted successfully" });
        }
    }
}