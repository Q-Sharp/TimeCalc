using Avalonia.Headless;
using Xunit;

namespace TimeCalc.Tests;

public sealed class HeadlessFixture : IAsyncDisposable
{
    public HeadlessUnitTestSession Session { get; } = HeadlessUnitTestSession.StartNew(typeof(HeadlessApp));

    public ValueTask DisposeAsync() => Session.DisposeAsync();
}

[CollectionDefinition(Name)]
public sealed class HeadlessCollectionDefinition : ICollectionFixture<HeadlessFixture>
{
    public const string Name = "Headless";
}
