using System.Net;
using Apps.Vimeo.Connections;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Tests.Vimeo;

[TestClass]
public class ConnectionValidatorTests
{
    [TestMethod]
    public void UnauthorizedMakesTheConnectionInvalid()
    {
        var result = ConnectionValidator.ToValidationResponse(HttpStatusCode.Unauthorized);

        Assert.IsFalse(result.IsValid);
        Assert.IsFalse(string.IsNullOrWhiteSpace(result.Message));
    }

    [TestMethod]
    [DataRow(HttpStatusCode.OK)]
    [DataRow(HttpStatusCode.BadRequest)]
    [DataRow(HttpStatusCode.TooManyRequests)]
    [DataRow(HttpStatusCode.InternalServerError)]
    [DataRow(HttpStatusCode.ServiceUnavailable)]
    public void OtherStatusesKeepTheConnectionValid(HttpStatusCode status)
    {
        Assert.IsTrue(ConnectionValidator.ToValidationResponse(status).IsValid);
    }

    [TestMethod]
    public async Task MissingTokenMakesTheConnectionInvalid()
    {
        var result = await new ConnectionValidator().ValidateConnection([], CancellationToken.None);

        Assert.IsFalse(result.IsValid);
    }
}
