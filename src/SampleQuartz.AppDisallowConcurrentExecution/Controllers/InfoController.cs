using Microsoft.AspNetCore.Mvc;
using SampleQuartz.ServiceDefaults.Controllers;

namespace SampleQuartz.AppDisallowConcurrentExecution.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InfoController : InfoControllerBase;
