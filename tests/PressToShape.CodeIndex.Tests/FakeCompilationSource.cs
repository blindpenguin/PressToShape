using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PressToShape.CodeIndex.Extraction;
using PressToShape.CodeIndex.Loading;
using PressToShape.CodeIndex.Model;

namespace PressToShape.CodeIndex.Tests;

/// <summary>Gives the compilations and load problems that a test made, instead of loading a solution.</summary>
internal sealed class FakeCompilationSource(IReadOnlyList<ProjectCompilation> projects, IReadOnlyList<LoadProblem>? problems = null) : ICompilationSource
{
    public FakeCompilationSource(params ProjectCompilation[] projects)
        : this((IReadOnlyList<ProjectCompilation>)projects)
    {
    }

    public Task<LoadResult> LoadAsync(CancellationToken cancellationToken) => Task.FromResult(new LoadResult(projects, problems ?? []));
}
