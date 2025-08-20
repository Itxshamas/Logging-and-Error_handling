using logDemoApplication.Models;
using logDemoApplication.Services;
using Microsoft.AspNetCore.Mvc;

namespace logDemoApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LogDemoController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly ILogger<LogDemoController> _logger;

        public LogDemoController(IProductService productService, ILogger<LogDemoController> logger)
        {
            _productService = productService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            _logger.LogInformation("GetAll endpoint called");
            return Ok(_productService.GetAllProducts());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            _logger.LogInformation("GetById endpoint called with id {Id}", id);
            var product = _productService.GetProductById(id);
            return Ok(product);
        }

        [HttpPost]
        public IActionResult Add(Product product)
        {
            _logger.LogInformation("Add endpoint called");
            _productService.AddProduct(product);
            return Ok(product);
        }
    }
}
