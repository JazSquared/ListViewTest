using System.Threading;

namespace ListViewTest.Presentation;

public partial record MainModel
{
    public MainModel()
    {
    }

    private readonly IImmutableList<string> _names =
    new string[]
    {
            "NameOne",
            "NameTwo",
            "NameThree"
    }
    .ToImmutableArray();

    public IListState<string> Names => ListState.Value(this, () => _names);
    public IListState<string> Names2 => ListState.Value(this, () => _names);

    // From https://platform.uno/docs/articles/external/uno.extensions/doc/Learn/Mvux/ListStates.html

    public async ValueTask SelectSingleFalse(CancellationToken ct)
    {
        ImmutableList<string> targets = ImmutableList.Create("blabla");
        bool selected = await Names.TrySelectAsync(targets, ct);
    }

    public async ValueTask SelectSingleTrue(CancellationToken ct)
    {
        ImmutableList<string> targets = ImmutableList.Create("NameTwo");
        bool selected = await Names.TrySelectAsync(targets, ct);
    }

    public async ValueTask SelectMultipleFalse(CancellationToken ct)
    {
        IImmutableList<string> targets = ImmutableList.Create("bla", "blabla");
        bool selected = await Names2.TrySelectAsync(targets, ct);
    }

    public async ValueTask SelectMultipleTrue(CancellationToken ct)
    {
        IImmutableList<string> targets = ImmutableList.Create("NameOne", "NameThree");
        bool selected = await Names2.TrySelectAsync(targets, ct);
    }

    public async ValueTask DeselectAll(CancellationToken ct)
    {
        await Names.ClearSelection(ct);
        await Names2.ClearSelection(ct);
    }
}
