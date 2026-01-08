using ErrorProducingResourceServer.Domain;
using ErrorProducingResourceServer.Domain.Validation;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SharedKernel;

namespace ErrorProducingResourceServer.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ValuesController(ValueValidator validations) : ControllerBase
{
    [HttpPost]
    public IActionResult Post([FromBody] ValueModel model)
    {
        validations.ValidateAndThrow(model);
        return Ok(model);
    }
}
