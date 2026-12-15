using System;

namespace IVSoftware.OnePage.Portable.Clickables
{
    /// <summary>
    /// Owns portable configurable property state for OPClickableStackImpl.
    /// </summary>
    /// <remarks>
    /// Expanded from the canonical bvp snippet; stores state and raises property changes.
    /// Existing Configure methods retain their current behavior.
    /// </remarks>
    public partial class OPClickableStackImpl
    {
        /// <summary>
        /// Retains the portable configuration selection.
        /// </summary>
        public Type? Configuration
        {
            get => _Configuration;
            set
            {
                if(!Equals( _Configuration, value))
                {
                    _Configuration = value;
                    OnPropertyChanged();
                }
            }
        }
        Type? _Configuration = default;

        /// <summary>
        /// Retains the portable preset selection.
        /// </summary>
        public Enum? Preset
        {
            get => _Preset;
            set
            {
                if(!Equals( _Preset, value))
                {
                    _Preset = value;
                    OnPropertyChanged();
                }
            }
        }
        Enum? _Preset = default;
    }
}
