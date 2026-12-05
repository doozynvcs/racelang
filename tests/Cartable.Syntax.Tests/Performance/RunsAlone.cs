using Xunit;

namespace Cartable.Syntax.Tests;

/// <summary>The tests that time their work: they run after the others, alone, so that no test of this project runs beside them.</summary>
[CollectionDefinition(nameof(RunsAlone), DisableParallelization = true)]
public sealed class RunsAlone;
