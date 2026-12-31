using Microsoft.AspNetCore.Mvc;
using SampleNLog.ServiceDefaults.Controllers;

namespace SampleNLog.AppElasticsearch.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LoggersController(ILogger<LoggersController> logger) : LoggersControllerBase(logger);
