using ScottPlot;

namespace ScottPlotSampleApp.Models
{
    public class MyPlot : Plot
    {
        public new void Dispose()
        {
            DataBackground?.Dispose();
            FigureBackground?.Dispose();

            foreach (var disposablePlottable in PlottableList.OfType<IDisposable>())
                disposablePlottable.Dispose();

            PlottableList.Clear();
            PlotControl = null;
        }
    }
}
