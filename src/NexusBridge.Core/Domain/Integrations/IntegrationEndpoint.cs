using NexusBridge.Core.Common;

namespace NexusBridge.Core.Domain.Integrations;

/// <summary>
/// Represents a configured upstream or downstream endpoint the gateway integrates with.
/// </summary>
public class IntegrationEndpoint : Entity
{
    private IntegrationEndpoint()
    {
    }

    private IntegrationEndpoint(Guid id, string name, ProtocolType protocol, string address)
    {
        Id = id;
        Name = name;
        Protocol = protocol;
        Address = address;
    }

    public string Name { get; private set; } = string.Empty;
    public ProtocolType Protocol { get; private set; }
    public string Address { get; private set; } = string.Empty;

    public static Result<IntegrationEndpoint> Create(string name, ProtocolType protocol, string address)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result.Failure<IntegrationEndpoint>("Integration endpoint name is required.");
        }

        if (string.IsNullOrWhiteSpace(address))
        {
            return Result.Failure<IntegrationEndpoint>("Integration endpoint address is required.");
        }

        return Result.Success(new IntegrationEndpoint(Guid.NewGuid(), name, protocol, address));
    }
}
