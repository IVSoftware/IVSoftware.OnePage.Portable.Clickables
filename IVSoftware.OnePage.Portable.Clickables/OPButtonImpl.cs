using IVSoftware.Portable;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Clickables
{
    partial class OPButtonImpl
    {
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
