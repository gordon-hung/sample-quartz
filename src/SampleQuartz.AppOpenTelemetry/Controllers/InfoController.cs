using Microsoft.AspNetCore.Mvc;
using SampleQuartz.ServiceDefaults.Controllers;

namespace SampleQuartz.AppOpenTelemetry.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InfoController : InfoControllerBase;
