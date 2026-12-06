using IVSoftware.OnePage.Portable.Clickables.Enums;
using System.Runtime.CompilerServices;

namespace IVSoftware.OnePage.Portable.Clickables
{
    public partial class OPClickableStackImpl
    {
        /// <summary>
        /// Supplies the button spacing that participates in row height.
        /// </summary>
        public EdgeSpacing ButtonMargin
        {
            get => _buttonMargin;
            set
            {
                if (!Equals(_buttonMargin, value))
                {
                    _buttonMargin = value;
                    OnMetricsChanged();
                }
            }
        }
        EdgeSpacing _buttonMargin = new(2);

        /// <summary>
        /// Supplies the container spacing that overlaps the button margin.
        /// </summary>
        public EdgeSpacing ContainerPadding
        {
            get => _containerPadding;
            set
            {
                if (!Equals(_containerPadding, value))
                {
                    _containerPadding = value;
                    OnMetricsChanged();
                }
            }
        }
        EdgeSpacing _containerPadding;

        /// <summary>
        /// Computes one visible row's height independently of row count; null delegates to native styling.
        /// </summary>
        public double? RowHeight => AutoRowHeight is double fraction && _viewportHeight > 0
            ? Math.Max(48, Math.Min(72, _viewportHeight * fraction))
            : null;

        /// <summary>
        /// Fits a square button inside the viewport-sized row; null preserves native styling.
        /// </summary>
        public double? EffectiveButtonHeight => RowHeight is double height
            ? Math.Max(0, height - VerticalSpacing)
            : null;

        private double VerticalSpacing => Math.Max(ButtonMargin.Top, ContainerPadding.Top)
            + Math.Max(ButtonMargin.Bottom, ContainerPadding.Bottom);

        /// <summary>
        /// Accepts measured viewport height from the platform; zero defers auto sizing.
        /// </summary>
        public void UpdateViewportHeight(double height)
        {
            var validHeight = double.IsNaN(height) || double.IsInfinity(height) || height <= 0
                ? 0 : height;
            if (!Equals(_viewportHeight, validHeight))
            {
                var previousRowHeight = RowHeight;
                var previousButtonHeight = EffectiveButtonHeight;
                _viewportHeight = validHeight;
                if (!Equals(previousButtonHeight, EffectiveButtonHeight))
                {
                    OnPropertyChanged(nameof(EffectiveButtonHeight));
                }
                if (!Equals(previousRowHeight, RowHeight))
                {
                    OnPropertyChanged(nameof(RowHeight));
                    OnPropertyChanged(nameof(StackHeight));
                }
            }
        }
        double _viewportHeight;

        /// <summary>
        /// Reserves one horizontal row for Blank or active buttons; Empty and null collapse.
        /// </summary>
        public int RowCount => StackConfig == typeof(Blank) || Buttons.Count > 0 ? 1 : 0;

        /// <summary>
        /// Collapses empty stacks and otherwise requests the viewport-sized row when enabled.
        /// </summary>
        public double? StackHeight => RowCount == 0 ? 0 : RowCount * RowHeight;

        private void OnMetricsChanged([CallerMemberName] string? propertyName = null)
        {
            OnPropertyChanged(propertyName);
            OnPropertyChanged(nameof(EffectiveButtonHeight));
            OnPropertyChanged(nameof(RowHeight));
            OnPropertyChanged(nameof(StackHeight));
        }
    }
}
