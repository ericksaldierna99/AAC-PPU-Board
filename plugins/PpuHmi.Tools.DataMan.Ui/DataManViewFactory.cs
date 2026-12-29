using PpuHmi.Tools.Abstractions;
using PpuHmi.Tools.DataMan.Ui.Views;

namespace PpuHmi.Tools.DataMan.Ui;

public sealed class DataManViewFactory : IToolViewFactory
{
    public Type ViewModelType => typeof(DataManViewModel);

    public Type ViewType => typeof(DataManView);

    public object CreateView(object viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);
        return new DataManView { DataContext = viewModel };
    }
}
