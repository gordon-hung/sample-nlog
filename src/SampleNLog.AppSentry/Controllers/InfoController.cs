using Microsoft.AspNetCore.Mvc;
using SampleNLog.ServiceDefaults.Controllers;

namespace SampleNLog.AppSentry.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InfoController : InfoControllerBase;
