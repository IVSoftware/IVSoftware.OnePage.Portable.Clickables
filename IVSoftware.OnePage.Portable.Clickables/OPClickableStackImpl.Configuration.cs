using System;
using IVSoftware.OnePage.Portable.Interface.Mappable;

namespace IVSoftware.OnePage.Portable.Clickables
{
    /// <summary>
    /// Owns portable configurable property state for OPClickableStackImpl.
    /// </summary>
    /// <remarks>
    /// Property assignments invoke the existing Configure overloads before publishing state changes.
    /// </remarks>
    public partial class OPClickableStackImpl : IOnePageBindableConfiguration
    {
        /// <summary>
        /// Applies and retains the portable enum-type configuration selection.
        /// </summary>
        public Type? Configuration
        {
            get => _Configuration;
            set
            {
                if(!Equals( _Configuration, value))
                {
                    _Configuration = value;
                    if (value is not null) Configure(value);
                    OnPropertyChanged();
                }
            }
        }
        Type? _Configuration = default;

        /// <summary>
        /// Applies and retains the portable preset selection.
        /// </summary>
        public Enum? Preset
        {
            get => _Preset;
            set
            {
                if(!Equals( _Preset, value))
                {
                    _Preset = value;
                    if (value is not null) Configure(value);
                    OnPropertyChanged();
                }
            }
        }
        Enum? _Preset = default;
    }
}
