using Microsoft.AspNetCore.Mvc;
using SampleNLog.ServiceDefaults.Controllers;

namespace SampleNLog.AppConsole.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InfoController : InfoControllerBase;
