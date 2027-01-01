using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Clickables
{
    partial class OPButtonImpl
    {
        // Membership is a presentation relationship. The destination owns the XML ancestry.
        internal OPMenuDrawerImpl? MenuDrawer { get; set; }

        private protected override IEnumerable<IOnePageClickableSink> AncestorSinks()
        {
            if (MenuDrawer is not { } drawer) return base.AncestorSinks();

            // Visit the presenting drawer, then ascend once. Detached commands have
            // no declaration ancestry and inherit the drawer's application context.
            var source = XOP.Parent is null ? drawer.XOP : XOP;
            return new IOnePageClickableSink[] { drawer }.Concat(Sinks(source.Ancestors().Attributes()));
        }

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

        public OnePageButtonBehavior Behavior
        {
            get => _behavior;
            set
            {
                if (_behavior == value) return;
                _behavior = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(EffectiveGlyph));
            }
        }
        private OnePageButtonBehavior _behavior;

        public bool? IsChecked
        {
            get => _isChecked;
            set
            {
                if (Behavior == OnePageButtonBehavior.Radio && Group is { } group)
                    group.Change(this, value);
                else
                    SetChecked(value);
            }
        }
        private bool? _isChecked;

        internal OPClickableStackImpl.RadioGroup? Group { get; set; }

        internal void SetChecked(bool? value)
        {
            if (_isChecked == value) return;
            _isChecked = value;
            OnPropertyChanged(nameof(IsChecked));
            OnPropertyChanged(nameof(EffectiveGlyph));
        }

        public bool IsRadioBusy => Group != null && IsLocked;

        private protected override WalkQueue GestureQueue => Group?.Queue ?? base.GestureQueue;

        protected override void OnClicked(ClickableEventArgs e)
        {
            base.OnClicked(e);
            // Selection follows accepted physical input, including behind a busy peer.
            if (Behavior == OnePageButtonBehavior.Radio && e.CanExecuteDefault) Toggle();
        }

        protected override void OnClickCompleted(ClickableEventArgs e)
        {
            if (Behavior == OnePageButtonBehavior.Toggle && e.CanExecuteDefault) Toggle();
        }

        /// <summary>Apply the button's checked action without synthesizing pointer input.</summary>
        public void Toggle()
        {
            if (Behavior == OnePageButtonBehavior.Toggle)
                IsChecked = IsChecked != true;
            else if (Behavior == OnePageButtonBehavior.Radio)
                IsChecked = IsChecked != true || Group?.Policy.Behavior != RadioBehavior.Hybrid;
        }

        public Enum? Glyph { get => _glyph; set => SetGlyph(ref _glyph, value); }
        public Enum? GlyphTrue { get => _true; set => SetGlyph(ref _true, value); }
        public Enum? GlyphFalse { get => _false; set => SetGlyph(ref _false, value); }
        public Enum? GlyphIndeterminate { get => _indeterminate; set => SetGlyph(ref _indeterminate, value); }
        private Enum? _glyph, _true, _false, _indeterminate;

        private void SetGlyph(ref Enum? field, Enum? value,
            [System.Runtime.CompilerServices.CallerMemberName] string name = "")
        {
            if (Equals(field, value)) return;
            field = value;
            OnPropertyChanged(name);
            OnPropertyChanged(nameof(EffectiveGlyph));
        }

        /// <summary>Resolve the current state first, with the ordinary glyph as fallback.</summary>
        public Enum? EffectiveGlyph
        {
            get
            {
                if (Behavior != OnePageButtonBehavior.Momentary)
                {
                    var state = IsChecked switch
                    {
                        true => GlyphTrue, false => GlyphFalse, null => GlyphIndeterminate
                    };
                    if (state != null) return state;
                    if (IsChecked.HasValue && Declared(IsChecked) is { } declared) return declared;
                }
                return Glyph ?? Declared(null);

                #region L o c a l F x
                Enum? Declared(bool? state) => OnePageId.GetOnePageAttributes<OnePageGlyphAttribute>()
                    .LastOrDefault(a => a.IsChecked == state)?.Glyph;
                #endregion L o c a l F x
            }
        }
    }
}
