using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusBridge.Core.Domain.Integrations;
using NexusBridge.Core.Features.Integrations;
using NexusBridge.Gateway.Extensions;
using NexusBridge.Gateway.Routing;
using NexusBridge.Services.Contracts;

namespace NexusBridge.Gateway.Controllers;

/// <summary>
/// Entry point for client requests routed through the multi-protocol adapter engine, and for
/// managing the registered integration endpoints via the CQRS/MediatR pipeline.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize]
public class IntegrationsController : ControllerBase
{
    private readonly ProtocolAdapterResolver _adapterResolver;
    private readonly IMediator _mediator;
    private readonly ILogger<IntegrationsController> _logger;

    public IntegrationsController(ProtocolAdapterResolver adapterResolver, IMediator mediator, ILogger<IntegrationsController> logger)
    {
        _adapterResolver = adapterResolver;
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Transforms an inbound payload from one protocol to another via the adapter engine.
    /// </summary>
    [HttpPost("transform")]
    [Authorize(Policy = SecurityExtensions.Policies.IntegrationsWrite)]
    [ProducesResponseType(typeof(TransformationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(TransformationResult), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TransformationResult>> Transform(
        [FromBody] TransformationRequest request,
        CancellationToken cancellationToken)
    {
        var adapter = _adapterResolver.Resolve(request.SourceProtocol);
        var result = await adapter.TransformAsync(request, cancellationToken);

        if (!result.Success)
        {
            _logger.LogWarning("Transformation from {Source} to {Target} failed: {Error}",
                request.SourceProtocol, request.TargetProtocol, result.Error);
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Lists the protocols supported by the adapter engine.
    /// </summary>
    [HttpGet("protocols")]
    [Authorize(Policy = SecurityExtensions.Policies.IntegrationsRead)]
    [ProducesResponseType(typeof(IEnumerable<string>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<string>> GetSupportedProtocols()
    {
        return Ok(Enum.GetNames<ProtocolType>());
    }

    /// <summary>
    /// Registers a new integration endpoint the gateway can route traffic to.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = SecurityExtensions.Policies.IntegrationsWrite)]
    [ProducesResponseType(typeof(IntegrationEndpoint), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IntegrationEndpoint>> Register(
        [FromBody] RegisterIntegrationEndpointCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);
    }

    /// <summary>
    /// Retrieves a single registered integration endpoint by id.
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = SecurityExtensions.Policies.IntegrationsRead)]
    [ProducesResponseType(typeof(IntegrationEndpoint), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IntegrationEndpoint>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var endpoint = await _mediator.Send(new GetIntegrationEndpointQuery(id), cancellationToken);
        return endpoint is null ? NotFound() : Ok(endpoint);
    }

    /// <summary>
    /// Lists every registered integration endpoint.
    /// </summary>
    [HttpGet]
    [Authorize(Policy = SecurityExtensions.Policies.IntegrationsRead)]
    [ProducesResponseType(typeof(IReadOnlyList<IntegrationEndpoint>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<IntegrationEndpoint>>> List(CancellationToken cancellationToken)
    {
        var endpoints = await _mediator.Send(new ListIntegrationEndpointsQuery(), cancellationToken);
        return Ok(endpoints);
    }
}
