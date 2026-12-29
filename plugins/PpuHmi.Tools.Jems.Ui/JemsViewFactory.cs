using PpuHmi.Tools.Abstractions;
using PpuHmi.Tools.Jems;
using PpuHmi.Tools.Jems.Ui.Views;

namespace PpuHmi.Tools.Jems.Ui;

public sealed class JemsViewFactory : IToolViewFactory
{
    public Type ViewModelType => typeof(JemsViewModel);

    public Type ViewType => typeof(JemsPluginView);

    public object CreateView(object viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);
        if (viewModel is IJemsGetInfo getInfo)
        {
            getInfo.UsePrompt(new MessageBoxJemsPrompt());
        }

        var view = new JemsPluginView();
        view.Attach(viewModel);
        return view;
    }
}
