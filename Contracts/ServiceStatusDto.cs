namespace eStore.Contracts;

/// <summary>Public status representation returned by service roots and probes.</summary>
/// <param name="Service">Stable service identifier.</param>
/// <param name="Status">Current process status.</param>
public sealed record ServiceStatusDto(string Service, string Status);
