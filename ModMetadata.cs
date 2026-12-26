using System.Collections.Generic;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SemVer = SemanticVersioning;

namespace TheLocksmith;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "Mattexe.TheLocksmith";
    public string Name { get; init; } = "The Locksmith";
    public string Author { get; init; } = "Matteo";
    public List<string>? Contributors { get; init; } = new() { "Xac" };
    public SemVer.Version Version { get; init; } = new SemVer.Version("2.0.0");
    public SemVer.Range SptVersion { get; init; } = new SemVer.Range("~5.0.0");
    public bool HasPrepatcher { get; init; } = false;
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, SemVer.Range>? ModDependencies { get; init; }
    public string? Url { get; init; }
    public string License { get; init; } = "MIT";
}
