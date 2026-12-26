using System.Diagnostics.CodeAnalysis;
using System;
using System.IO;
using PressToShape.App.Services;
using PressToShape.App.Settings;
using Xunit;

namespace PressToShape.App.Tests;

// The test changes environment variables of the process, so nothing else may run at the same time.
[CollectionDefinition(Name, DisableParallelization = true)]
[SuppressMessage("Naming", "CA1711:Identifiers should not have incorrect suffix", Justification = "An xUnit collection definition.")]
public sealed class DefaultPathCollection
{
    public const string Name = "Environment";
}

[Collection(DefaultPathCollection.Name)]
public sealed class DefaultPathTests
{
    [Fact]
    public void DefaultPaths_UserFoldersDoNotExistYet_AreStillInThem()
    {
        var config = Environment.GetEnvironmentVariable("XDG_CONFIG_HOME");
        var data = Environment.GetEnvironmentVariable("XDG_DATA_HOME");
        var missing = Path.Combine(Path.GetTempPath(), "PressToShape-missing-" + Guid.NewGuid().ToString("N"));
        try
        {
            Environment.SetEnvironmentVariable("XDG_CONFIG_HOME", missing);
            Environment.SetEnvironmentVariable("XDG_DATA_HOME", missing);

            // Only Linux reads these variables. Windows has its folders in any case.
            Assert.True(Path.IsPathFullyQualified(JsonFileSettingsStore.DefaultPath));
            Assert.True(Path.IsPathFullyQualified(LocalRecoveryStore.DefaultFolder));
        }
        finally
        {
            Environment.SetEnvironmentVariable("XDG_CONFIG_HOME", config);
            Environment.SetEnvironmentVariable("XDG_DATA_HOME", data);
        }
    }
}
