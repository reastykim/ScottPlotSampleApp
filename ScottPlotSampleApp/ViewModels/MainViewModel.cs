using ScottPlot;
using ScottPlotSampleApp.Models;
using ScottPlotSampleApp.Views;
using System.Windows.Input;

namespace ScottPlotSampleApp.ViewModels
{
    public class MainViewModel : BindableBase
    {
        private readonly IRegionManager _regionManager;
        private readonly MyPlot _plot = new MyPlot();

        public MainViewModel(IRegionManager regionManager)
        {
            _regionManager = regionManager;

            
        }

        private ICommand _loadedCommand = null!;
        public ICommand LoadedCommand => _loadedCommand ??= new DelegateCommand(Loaded);
        private void Loaded()
        {
            _regionManager.RegisterViewWithRegion("ContentRegion", nameof(FunctionBlockWorkspaceView));
            _regionManager.RegisterViewWithRegion("ContentRegion", nameof(DummyView));
            //_regionManager.RequestNavigate("ContentRegion", nameof(FunctionBlockWorkspaceView), new NavigationParameters
            //{
            //    { nameof(Plot), _plot }
            //});
            //_regionManager.RequestNavigate("ContentRegion", nameof(DummyView), new NavigationParameters
            //{
            //    { nameof(Plot), _plot }
            //});
        }
    }
}
