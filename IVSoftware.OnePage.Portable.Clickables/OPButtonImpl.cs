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
