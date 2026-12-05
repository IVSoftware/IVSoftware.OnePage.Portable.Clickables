using IVSoftware.OnePage.Portable.Clickables.Enums;
using System.Runtime.CompilerServices;

namespace IVSoftware.OnePage.Portable.Clickables
{
    public partial class OPClickableStackImpl
    {
        /// <summary>
        /// Retains Hello World's minimum button height in logical layout units.
        /// </summary>
        public double ButtonMinimumHeight => 25;

        /// <summary>
        /// Supplies the effective button height used to reserve a command row.
        /// </summary>
        public double ButtonHeight
        {
            get => _buttonHeight;
            set
            {
                var height = Math.Max(ButtonMinimumHeight, value);
                if (!Equals(_buttonHeight, height))
                {
                    _buttonHeight = height;
                    OnMetricsChanged();
                }
            }
        }
        double _buttonHeight = 50;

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
        /// Reserves one button height plus the larger spacing at each vertical edge.
        /// </summary>
        public double RowHeight => ButtonHeight
            + Math.Max(ButtonMargin.Top, ContainerPadding.Top)
            + Math.Max(ButtonMargin.Bottom, ContainerPadding.Bottom);

        /// <summary>
        /// Reserves one horizontal row for Blank or active buttons; Empty and null collapse.
        /// </summary>
        public int RowCount => StackConfig == typeof(Blank) || Buttons.Count > 0 ? 1 : 0;

        /// <summary>
        /// Publishes the reserved height without requiring child clickables.
        /// </summary>
        public double StackHeight => RowCount * RowHeight;

        private void OnMetricsChanged([CallerMemberName] string? propertyName = null)
        {
            OnPropertyChanged(propertyName);
            OnPropertyChanged(nameof(RowHeight));
            OnPropertyChanged(nameof(StackHeight));
        }
    }
}
