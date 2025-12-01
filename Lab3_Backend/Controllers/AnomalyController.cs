using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class CheckController : ControllerBase
{
    private readonly AnomalyService _service;

    public CheckController(AnomalyService service)
    {
        _service = service;
    }

    [HttpPost]
    public IActionResult Verify([FromBody] CheckRequest req)
    {
        float gas = req.CertificateId.EndsWith("BAD") ? 250000 : 35000;

        float score = _service.CheckAnomaly(gas);

        Console.WriteLine($"[Request] ID: {req.CertificateId} | Gas: {gas} | ML Score: {score:F2}");

        bool isSuspicious = score > 0.5 || gas > 100000;

        return Ok(new
        {
            status = isSuspicious ? "suspicious" : "verified",
            score = score,
            gasUsed = gas
        });
    }
}