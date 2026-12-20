using CarLedger.Application.Shared.Results;
using CarLedger.WebApi.Shared;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.Tests.Shared;

public class ApiControllerTests
{
    [Fact]
    public void FromResult_WithValue_ReturnsOk()
    {
        TestController controller = new();
        Result<string> result = Result<string>.Success("ABC123");

        IActionResult response = controller.Convert(result);

        OkObjectResult ok = Assert.IsType<OkObjectResult>(response);
        Assert.Equal("ABC123", ok.Value);
    }

    [Fact]
    public void FromResult_WithoutValue_ReturnsNoContent()
    {
        TestController controller = new();

        IActionResult response = controller.Convert(Result.Success());

        Assert.IsType<NoContentResult>(response);
    }

    [Theory]
    [InlineData(ErrorType.Validation, 400)]
    [InlineData(ErrorType.NotFound, 404)]
    [InlineData(ErrorType.Conflict, 409)]
    [InlineData(ErrorType.Busy, 503)]
    public void FromResult_WithError_ReturnsProblemWithMatchingStatusAndCode(ErrorType type, int expectedStatus)
    {
        TestController controller = new();
        Error error = new(type, "vehicle.example", "Detalle de ejemplo");

        IActionResult response = controller.Convert(Result.Failure(error));

        ObjectResult objectResult = Assert.IsType<ObjectResult>(response);
        ProblemDetails problem = Assert.IsType<ProblemDetails>(objectResult.Value);
        Assert.Equal(expectedStatus, objectResult.StatusCode);
        Assert.Equal("vehicle.example", problem.Extensions["code"]);
        Assert.Equal("Detalle de ejemplo", problem.Detail);
    }

    private sealed class TestController : ApiController
    {
        public IActionResult Convert(Result result)
        {
            return FromResult(result);
        }

        public IActionResult Convert<T>(Result<T> result)
        {
            return FromResult(result);
        }
    }
}
