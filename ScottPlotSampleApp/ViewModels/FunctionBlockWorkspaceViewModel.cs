using ScottPlot;
using ScottPlot.Interactivity;
using ScottPlot.Interactivity.UserActions;
using ScottPlotSampleApp.Models;
using System.Windows.Input;
using System.Windows.Shapes;
using Key = ScottPlot.Interactivity.Key;
using MouseButton = ScottPlot.Interactivity.MouseButton;

namespace ScottPlotSampleApp.ViewModels
{
    public class FunctionBlockWorkspaceViewModel : BindableBase
    {
        private Shape? _shapeItem;
        public Shape? ShapeItem
        {
            get => _shapeItem;
            set => SetProperty(ref _shapeItem, value);
        }

        private IPlotControl? _plotControl;
        private readonly MyPlot _plot = new MyPlot();

        public FunctionBlockWorkspaceViewModel()
        {
            
        }

        private ICommand _initializePlotControlCommand = null!;
        public ICommand InitializePlotControlCommand => _initializePlotControlCommand ??= new DelegateCommand<IPlotControl>(InitializePlotControl);
        private void InitializePlotControl(IPlotControl control)
        {
            if (control == null)
                return;

            _plotControl = control;
            _plotControl.Reset(_plot);
            _plotControl.Refresh();
            _plotControl.UserInputProcessor.UserActionResponses.Clear();
            _plotControl.UserInputProcessor.UserActionResponses.Add(new MouseAndKeyboardDragPan(StandardMouseButtons.Left, StandardKeys.Control));
            _plotControl.UserInputProcessor.UserActionResponses.Add(new MouseWheelAndKeyboardZoom(StandardKeys.Control));

            _plotControl.UserInputProcessor.UserActionResponses.AddRange(
            [
                // drag events
                //new ScottPlot.Interactivity.UserActionResponses.MouseInteractWithPlottables(StandardMouseButtons.Left),
                //new ScottPlot.Interactivity.UserActionResponses.MouseDragZoomRectangle(StandardMouseButtons.Middle),
                //new ScottPlot.Interactivity.UserActionResponses.MouseDragPan(StandardMouseButtons.Left),
                //new ScottPlot.Interactivity.UserActionResponses.MouseDragZoom(StandardMouseButtons.Right),

                // click events
                //new ScottPlot.Interactivity.UserActionResponses.MouseWheelZoom(StandardKeys.Shift, StandardKeys.Control),
                //new ScottPlot.Interactivity.UserActionResponses.SingleClickAutoscale(StandardMouseButtons.Middle),
                //new ScottPlot.Interactivity.UserActionResponses.SingleClickContextMenu(StandardMouseButtons.Right),
                //new ScottPlot.Interactivity.UserActionResponses.DoubleClickBenchmark(StandardMouseButtons.Left),

                // keypress events
                //new ScottPlot.Interactivity.UserActionResponses.KeyboardPanAndZoom(),
                //new ScottPlot.Interactivity.UserActionResponses.KeyboardAutoscale(StandardKeys.A),
            ]);
        }

        private ICommand _unloadedCommand = null!;
        public ICommand UnloadedCommand => _unloadedCommand ??= new DelegateCommand(Unloaded);
        private void Unloaded()
        {
            if (_plotControl != null)
            {
                _plotControl.Reset();
                _plotControl.Refresh();
                _plotControl = null;
            }
        }

        private ICommand _loadPlotCommand = null!;
        public ICommand LoadPlotCommand => _loadPlotCommand ??= new DelegateCommand(LoadPlot);
        private void LoadPlot()
        {
            // Sin 데이터 생성
            double[] xSin = new double[100];
            double[] ySin = new double[100];
            for (int i = 0; i < 100; i++)
            {
                xSin[i] = i / 10.0;
                ySin[i] = Math.Sin(xSin[i]);
            }

            // Cos 데이터 생성
            double[] xCos = new double[100];
            double[] yCos = new double[100];
            for (int i = 0; i < 100; i++)
            {
                xCos[i] = i / 10.0;
                yCos[i] = Math.Cos(xCos[i]);
            }

            // Plot에 추가
            var sinLine = _plot.Add.Scatter(xSin, ySin);
            sinLine.Label = "Sin(x)";
            sinLine.Color = ScottPlot.Color.FromHex("#FF0000");
            sinLine.LineWidth = 2;

            var cosLine = _plot.Add.Scatter(xCos, yCos);
            cosLine.Label = "Cos(x)";
            cosLine.Color = ScottPlot.Color.FromHex("#0000FF");
            cosLine.LineWidth = 2;

            // 범례 표시
            _plot.ShowLegend();

            // 축 레이블
            _plot.XLabel("X");
            _plot.YLabel("Y");
            _plot.Title("Sin & Cos Functions");

            // 마진 제거
            _plot.Axes.Margins(0, 0);
            _plotControl?.Refresh();
        }

        private ICommand _clearPlotCommand = null!;
        public ICommand ClearPlotCommand => _clearPlotCommand ?? (_clearPlotCommand = new DelegateCommand(ClearPlot));
        private void ClearPlot()
        {
            _plot.Clear();
            _plotControl?.Refresh();
        }
    }

    public class MouseAndKeyboardDragPan(ScottPlot.Interactivity.MouseButton button, Key key) : IUserActionResponse
    {
        public MouseButton MouseButton { get; } = button;

        public Key Key { get; } = key;

        private MultiAxisLimits? RememberedLimits = null;

        private Pixel MouseDownPixel = Pixel.NaN;

        public void ResetState(IPlotControl plotControl)
        {
            RememberedLimits = null;
            MouseDownPixel = Pixel.NaN;
        }

        public ResponseInfo Execute(IPlotControl plotControl, IUserAction userInput, KeyboardState keys)
        {
            if (userInput is IMouseButtonAction mouseDownAction && mouseDownAction.Button == MouseButton && mouseDownAction.IsPressed && keys.IsPressed(Key))
            {
                var plot = plotControl.GetPlotAtPixel(mouseDownAction.Pixel);

                if (plot != null)
                {
                    RememberedLimits = new(plot);
                    MouseDownPixel = mouseDownAction.Pixel;
                }

                return ResponseInfo.NoActionRequired;
            }

            if (userInput is IMouseButtonAction mouseUpAction && mouseUpAction.Button == MouseButton && !mouseUpAction.IsPressed && RememberedLimits != null)
            {
                RememberedLimits.Recall();

                var plot = RememberedLimits.Plot;

                RememberedLimits = null;
                ApplyToPlot(plot, MouseDownPixel, mouseUpAction.Pixel, keys);

                return ResponseInfo.Refresh;
            }

            if (userInput is IMouseAction mouseAction && RememberedLimits != null)
            {
                var deltaX = Math.Abs(mouseAction.Pixel.X - MouseDownPixel.X);
                var deltaY = Math.Abs(mouseAction.Pixel.Y - MouseDownPixel.Y);
                var maxDragDistance = Math.Max(deltaX, deltaY);

                if (maxDragDistance < 5)
                {
                    return ResponseInfo.NoActionRequired;
                }

                RememberedLimits.Recall();

                var plot = RememberedLimits.Plot;

                ApplyToPlot(plot, MouseDownPixel, mouseAction.Pixel, keys);

                return new ResponseInfo
                {
                    RefreshNeeded = true,
                    IsPrimary = true
                };
            }

            return ResponseInfo.NoActionRequired;
        }

        private void ApplyToPlot(Plot plot, Pixel px1, Pixel px2, KeyboardState keys)
        {
            MouseAxisManipulation.DragPan(plot, px1, px2, false);
        }
    }

    public class MouseWheelAndKeyboardZoom(ScottPlot.Interactivity.Key key) : IUserActionResponse
    {
        public double ZoomFraction { get; set; } = 0.15;

        private double ZoomInFraction => 1 + ZoomFraction;

        private double ZoomOutFraction => 1 / ZoomInFraction;

        public void ResetState(IPlotControl plotControl)
        {
        }

        public ResponseInfo Execute(IPlotControl plotControl, IUserAction userInput, KeyboardState keys)
        {
            if (userInput is MouseWheelUp mouseDownInput)
            {
                var plot = plotControl.GetPlotAtPixel(mouseDownInput.Pixel);

                if (plot == null)
                {
                    return ResponseInfo.NoActionRequired;
                }

                MouseAxisManipulation.MouseWheelZoom(plot, ZoomInFraction, ZoomInFraction, mouseDownInput.Pixel, false);

                return new ResponseInfo
                {
                    RefreshNeeded = true
                };
            }

            if (userInput is MouseWheelDown mouseUpInput)
            {
                var plot = plotControl.GetPlotAtPixel(mouseUpInput.Pixel);

                if (plot == null)
                {
                    return ResponseInfo.NoActionRequired;
                }

                MouseAxisManipulation.MouseWheelZoom(plot, ZoomOutFraction, ZoomOutFraction, mouseUpInput.Pixel, false);

                return new ResponseInfo
                {
                    RefreshNeeded = true
                };
            }

            return ResponseInfo.NoActionRequired;
        }
    }
}
