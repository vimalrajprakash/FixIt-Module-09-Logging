
using Microsoft.AspNetCore.Mvc;
using FixIt.Module9.Models;

namespace FixIt.Module9.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicesController : ControllerBase
    {
        private readonly ILogger<ServicesController> _logger;

        // Constructor Dependency Injection
        public ServicesController(
            ILogger<ServicesController> logger)
        {
            _logger = logger;
        }

        // In-memory service data
        private static readonly List<Service> Services = new()
        {
            new Service
            {
                Id = 1,
                Name = "AC Repair",
                Category = "Home Appliances",
                Description = "AC maintenance and repair",
                Price = 1200m,
                IsAvailable = true
            },
            new Service
            {
                Id = 2,
                Name = "TV Repair",
                Category = "Electronics",
                Description = "Television repair service",
                Price = 800m,
                IsAvailable = true
            },
            new Service
            {
                Id = 3,
                Name = "Plumbing",
                Category = "Home Maintenance",
                Description = "Pipe leakage repair",
                Price = 500m,
                IsAvailable = true
            },
            new Service
            {
                Id = 4,
                Name = "Electrical Repair",
                Category = "Electrical",
                Description = "Electrical wiring repair",
                Price = 900m,
                IsAvailable = true
            },
            new Service
            {
                Id = 5,
                Name = "Bike Servicing",
                Category = "Vehicle Repair",
                Description = "Two-wheeler maintenance",
                Price = 1500m,
                IsAvailable = false
            }
        };

        // GET: api/services
        [HttpGet]
        public IActionResult GetAllServices()
        {
            _logger.LogInformation(
                "Retrieving all FixIt services");

            _logger.LogInformation(
                "Successfully retrieved {ServiceCount} services",
                Services.Count);

            return Ok(Services);
        }

        // GET: api/services/1
        [HttpGet("{id:int}")]
        public IActionResult GetServiceById(int id)
        {
            try
            {
                _logger.LogInformation(
                    "Searching for service {ServiceId}", id);

                // Simulate an unexpected exception
                // Only for assignment demonstration
                if (id == -1)
                {
                    throw new InvalidOperationException(
                        "Simulated service retrieval failure.");
                }

                var service = Services.FirstOrDefault(
                    s => s.Id == id);

                // Warning logging
                if (service == null)
                {
                    _logger.LogWarning(
                        "Service {ServiceId} was not found",
                        id);

                    return NotFound(new
                    {
                        Message = "Service not found.",
                        ServiceId = id
                    });
                }

                // Information logging
                _logger.LogInformation(
                    "Service {ServiceId} retrieved successfully: " +
                    "{ServiceName}",
                    service.Id,
                    service.Name);

                return Ok(service);
            }
            catch (Exception ex)
            {
                // Error logging with exception details
                _logger.LogError(
                    ex,
                    "Unexpected error retrieving service {ServiceId}",
                    id);

                return StatusCode(500, new
                {
                    Message = "An unexpected server error occurred."
                });
            }
        }

        // GET: api/services/available
        [HttpGet("available")]
        public IActionResult GetAvailableServices()
        {
            var availableServices = Services
                .Where(s => s.IsAvailable)
                .ToList();

            _logger.LogInformation(
                "Retrieved {ServiceCount} available services",
                availableServices.Count);

            return Ok(availableServices);
        }
    }
}
