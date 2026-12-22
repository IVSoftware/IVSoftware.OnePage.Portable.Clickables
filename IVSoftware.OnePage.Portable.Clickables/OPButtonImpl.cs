using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.Portable;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Clickables
{
    partial class OPButtonImpl
    {
        /// <summary>
        /// Retains button visibility through the existing portable notification stream.
        /// </summary>
        public bool IsVisible
        {
            get => _isVisible;
            set
            {
                if (!Equals(_isVisible, value))
                {
                    _isVisible = value;
                    OnPropertyChanged();
                }
            }
        }
        bool _isVisible = true;

        /// <summary>
        /// Retains an optional glyph fraction while null preserves the presentation default.
        /// </summary>
        public double? GlyphAutoPadding
        {
            get => _glyphAutoPadding;
            set
            {
                value = value switch
                {
                    double.NaN => null,
                    < 0.5 => 0.5,
                    > 1.0 => 1.0,
                    _ => value,
                };
                if (!Equals(_glyphAutoPadding, value))
                {
                    _glyphAutoPadding = value;
                    OnPropertyChanged();
                }
            }
        }
        double? _glyphAutoPadding;

        public Enum? Glyph
        {
            get => _glyph;
            set
            {
                if (!Equals(_glyph, value))
                {
                    _glyph = value;
                    OnPropertyChanged();
                }
            }
        }
        Enum? _glyph = default;
    }
}
