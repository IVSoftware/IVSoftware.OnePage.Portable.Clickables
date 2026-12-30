using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Events;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Interface.Views.Attributes;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using StdOnePageXElementName = IVSoftware.OnePage.Portable.Interface.Mappable.Enums.StdOnePageXElementName;

namespace IVSoftware.OnePage.Portable.Clickables
{
    partial class OPMenuDrawerImpl
        : IOnePageMenuDrawer
        , IOnePageClickableSink
    {
        private readonly object _presentationGate = new();
        private TaskCompletionSource<bool>? _presentationCompletion;
        private long _presentationId;

        /// <summary>
        /// Waits for closure or supersession of the current presentation; an idle drawer completes immediately.
        /// </summary>
        public TaskAwaiter GetAwaiter()
        {
            lock (_presentationGate)
                return ((Task?)_presentationCompletion?.Task ?? Task.CompletedTask).GetAwaiter();
        }

        /// <summary>
        /// Identifies the presentation whose eventual closure a motion owner may acknowledge.
        /// </summary>
        public long PresentationId
        {
            get { lock (_presentationGate) return _presentationId; }
        }

        /// <summary>
        /// Acknowledges the motion owner's completed close for the matching presentation.
        /// </summary>
        public bool TryCompletePresentation(long presentationId)
        {
            lock (_presentationGate)
                return presentationId == _presentationId
                    && _presentationCompletion?.TrySetResult(true) == true;
        }

        /// <summary>
        /// The selected menu retains ordered references to the actual portable buttons.
        /// </summary>
        public IReadOnlyList<OPButtonImpl> Buttons { get; private set; } = Array.Empty<OPButtonImpl>();

        /// <summary>
        /// Reads the selected configuration's bound type without rebuilding its buttons.
        /// </summary>
        public Type? MenuConfig => this[Edge];

        /// <summary>Projects the accepted navigation target for the displayed menu.</summary>
        public Enum? HighlightedItem
        {
            get => _highlightedItem;
            set
            {
                var next = value is not null && value.GetType() == MenuConfig &&
                    OnePageMenuHighlightAttribute.IsEnabledFor(value) ? value : null;
                if (Equals(_highlightedItem, next)) return;
                _highlightedItem = next;
                OnPropertyChanged();
            }
        }
        private Enum? _highlightedItem;

        /// <summary>
        /// Retains the default declaration independently of the last registered or presented configuration.
        /// </summary>
        public Enum? DefaultPresentedConfiguration
        {
            get => _defaultPresentedConfiguration;
            set
            {
                if (value is not null && !Equals(_defaultPresentedConfiguration, value))
                {
                    Configure(value);
                    _defaultPresentedConfiguration = value;
                    var type = value.GetOnePageAttribute<OnePagePresetAttribute>()?.Value ?? value.GetType();
                    DefaultEdge = type.GetOnePageAttribute<OnePageMenuDrawerEdgeAttribute>()?.Edge ?? MenuDrawerEdge.Left;
                    OnPropertyChanged();
                }
            }
        }
        private Enum? _defaultPresentedConfiguration;

        public MenuDrawerEdge Edge => _edge;
        private MenuDrawerEdge _edge = MenuDrawerEdge.Left;

        /// <summary>
        /// Selects the retained branch used by the next IsPresented open request.
        /// </summary>
        public MenuDrawerEdge DefaultEdge
        {
            get => _defaultEdge;
            set
            {
                if (!Enum.IsDefined(typeof(MenuDrawerEdge), value))
                {
                    this.ThrowHard<ArgumentOutOfRangeException>(nameof(value));
                    return;
                }
                if (_defaultEdge != value)
                {
                    _defaultEdge = value;
                    if (_defaultPresentedConfiguration is { } preset)
                    {
                        var type = preset.GetOnePageAttribute<OnePagePresetAttribute>()?.Value ?? preset.GetType();
                        var edge = type.GetOnePageAttribute<OnePageMenuDrawerEdgeAttribute>()?.Edge ?? MenuDrawerEdge.Left;
                        if (edge != value)
                        {
                            _defaultPresentedConfiguration = null;
                            OnPropertyChanged(nameof(DefaultPresentedConfiguration));
                        }
                    }
                    OnPropertyChanged();
                }
            }
        }
        private MenuDrawerEdge _defaultEdge = MenuDrawerEdge.Left;

        /// <summary>
        /// Opens the declared default or closes the shielded flyout without awaiting an item result.
        /// </summary>
        public bool IsPresented
        {
            get { lock (_presentationGate) return _isPresented; }
            set
            {
                lock (_presentationGate)
                {
                    if (value)
                    {
                        if (_isPresented) return;
                        if (DefaultPresentedConfiguration is { } preset) Configure(preset);
                        else if (this[DefaultEdge] is { } type) Configure(type);
                        if (this[DefaultEdge] is not null)
                        {
                            SetPresented(true);
                        }
                        else
                        {
                            this.ThrowHard<InvalidOperationException>("Configure the default drawer before presenting it.");
                        }
                    }
                    else
                    {
                        TryDismiss();
                    }
                }
            }
        }
        private bool _isPresented;

        public event EventHandler IsPresentedChanged = delegate { };

        public bool IsGestureEnabled
        {
            get => _isGestureEnabled;
            set
            {
                if (_isGestureEnabled == value) return;
                _isGestureEnabled = value;
                OnPropertyChanged();
            }
        }

        private bool _isGestureEnabled = true;

        public void Configure<T>() where T : struct, Enum => Configure(typeof(T));

        public void Configure(Type type) => Configure(type, new ConfigurationChangedEventArgs(type));

        public void Configure(Enum preset)
        {
            if (preset is null)
            {
                this.ThrowHard<ArgumentNullException>(nameof(preset));
                return;
            }
            var type = preset.GetOnePageAttribute<OnePagePresetAttribute>()?.Value ?? preset.GetType();
            Configure(type, new ConfigurationChangedEventArgs(preset));
        }

        private void Configure(Type type, ConfigurationChangedEventArgs e)
        {
            if (type is null || !type.IsEnum)
            {
                this.ThrowHard<ArgumentException>("A menu configuration must be an Enum.");
                return;
            }
            var edge =
                type
                .GetOnePageAttribute<OnePageMenuDrawerEdgeAttribute>()?
                .Edge 
                ?? MenuDrawerEdge.Left;

            var branch = ConfigureBranch(edge, type, out var changed);
            var previousPreset = (branch.Attribute("preset") as XBoundAttribute)?.Tag;
            var presetChanged = e.Preset is not null && !Equals(previousPreset, e.Preset);
            if (e.Preset is { } preset && presetChanged)
            {
                branch.Attribute("preset")?.Remove();
                branch.SetBoundAttributeValue(preset, "preset");
            }

            var selected = Edge != edge;
            SelectBranch(edge, changed);
            if (changed || selected || presetChanged)
                ConfigurationChanged?.Invoke(this, e);
        }

        /// <summary>
        /// Relays descendant input without claiming item actions from the application.
        /// </summary>
        public void SinkClickableEvent(IOnePageClickable sender, ClickableEventArgs e)
        {
            ClickableSink.SinkClickableEvent(sender, e);
        }

        private OPClickableSinkImpl ClickableSink => _clickableSink ??= new(this,
            (sender, e) => OnDescendantClickableEvent((IOnePageClickable)sender!, e));
        private OPClickableSinkImpl? _clickableSink;

        /// <summary>
        /// Relays item input, retaining the shield for declared parents and dismissing released leaves.
        /// </summary>
        /// <remarks>
        /// Release continues walking to application listeners. An old item's release cannot
        /// dismiss a replacement configuration opened by its click.
        /// </remarks>
        protected virtual void OnDescendantClickableEvent(IOnePageClickable sender, ClickableEventArgs e)
        {
            DescendantClickableEvent?.Invoke(sender, e);
            if (e.EventType == ClickableEventType.Released &&
                e.CanExecuteDefault && Buttons.FirstOrDefault(button => ReferenceEquals(button, sender)) is { } item &&
                !(item.OnePageId.GetOnePageAttribute<OnePageTypeAttribute>()?.Type is { } type &&
                    typeof(IOnePageMenuItemWithChildren).IsAssignableFrom(type)))
            {
                TryDismiss();
            }
        }

        public event ClickableEventHandler? DescendantClickableEvent;

        /// <summary>
        /// Selects T's declared content and opens the shielded flyout without creating a result session.
        /// </summary>
        public void Present<T>() where T : struct, Enum
        {
            lock (_presentationGate)
            {
                Configure<T>();
                SetPresented(true);
            }
        }

        /// <summary>
        /// Closes the flyout and reports whether its visibility changed.
        /// </summary>
        public bool TryDismiss()
        {
            lock (_presentationGate)
            {
                var changed = _isPresented;
                SetPresented(false);
                return changed;
            }
        }

        private void SetPresented(bool value)
        {
            if (_isPresented != value)
            {
                if (value)
                {
                    // A newer request supersedes the closing presentation normally.
                    _presentationCompletion?.TrySetResult(true);
                    ++_presentationId;
                    _presentationCompletion = new(TaskCreationOptions.RunContinuationsAsynchronously);
                }
                _isPresented = value;
                OnPropertyChanged(nameof(IsPresented));
                IsPresentedChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Publishes the completed model projection before presentation begins.
        /// </summary>
        private void SelectBranch(MenuDrawerEdge edge, bool configurationChanged)
        {
            var edgeChanged = _edge != edge;
            if (edgeChanged || configurationChanged)
            {
                foreach (var button in Buttons)
                    if (ReferenceEquals(button.MenuDrawer, this)) button.MenuDrawer = null;

                _edge = edge;
                Buttons = FindBranch(edge)?.Annotation<MenuItems>()?.Buttons ?? Array.Empty<OPButtonImpl>();
                foreach (var button in Buttons) button.MenuDrawer = this;
                OnPropertyChanged(nameof(MenuConfig));
                if (edgeChanged) OnPropertyChanged(nameof(Edge));
                OnPropertyChanged(nameof(Buttons));
            }
        }

        /// <summary>
        /// Resolves a retained configuration by its bound edge identity.
        /// </summary>
        private XElement? FindBranch(MenuDrawerEdge edge) => XOP
            .Elements(nameof(StdOnePageXElementName.config))
            .FirstOrDefault(element => Equals(element.ToOPID(), edge));

        /// <summary>
        /// Resolves a declared caption without changing the item's enum identity.
        /// </summary>
        public static string GetItemText(Enum identity) => identity.ToText();
    }
}
