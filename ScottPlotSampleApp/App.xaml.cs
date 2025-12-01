using ScottPlotSampleApp.ViewModels;
using ScottPlotSampleApp.Views;
using System.Windows;

namespace ScottPlotSampleApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : PrismApplication
    {
        protected override Window CreateShell()
        {
            return Container.Resolve<MainWindow>();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterForNavigation<MainWindow, MainViewModel>();
            containerRegistry.RegisterForNavigation<FunctionBlockWorkspaceView, FunctionBlockWorkspaceViewModel>();
            containerRegistry.RegisterForNavigation<DummyView, DummyViewModel>();
        }
    }

}
