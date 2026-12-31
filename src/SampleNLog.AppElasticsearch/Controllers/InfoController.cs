using Microsoft.AspNetCore.Mvc;
using SampleNLog.ServiceDefaults.Controllers;

namespace SampleNLog.AppElasticsearch.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InfoController : InfoControllerBase;
