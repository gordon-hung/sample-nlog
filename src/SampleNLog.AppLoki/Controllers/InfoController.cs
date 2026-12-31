using Microsoft.AspNetCore.Mvc;
using SampleNLog.ServiceDefaults.Controllers;

namespace SampleNLog.AppLoki.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InfoController : InfoControllerBase;
