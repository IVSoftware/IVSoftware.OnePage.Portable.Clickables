using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;

namespace IVSoftware.OnePage.Portable.Clickables
{
    public partial class OPClickableStackImpl
    {
        private INotifyCollectionChanged? _itemsSource;

        public INotifyCollectionChanged? ItemsSource
        {
            get => _itemsSource;
            set
            {
                if (ReferenceEquals(_itemsSource, value)) return;
                if (value is not null && value is not IEnumerable)
                    throw new ArgumentException("ItemsSource must expose its items for counting.", nameof(value));

                if (_itemsSource is not null) _itemsSource.CollectionChanged -= OnItemsChanged;
                if (_itemsSource is IOnePageSelectionSource previous) previous.PropertyChanged -= OnSelectionChanged;
                _itemsSource = value;
                if (_itemsSource is IOnePageSelectionSource current) current.PropertyChanged += OnSelectionChanged;
                if (_itemsSource is not null) _itemsSource.CollectionChanged += OnItemsChanged;
                ApplyItemCountVisibility();
                OnPropertyChanged();
            }
        }

        private void OnItemsChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (ReferenceEquals(sender, _itemsSource)) ApplyItemCountVisibility();
        }

        private void OnSelectionChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (ReferenceEquals(sender, _itemsSource) &&
                (string.IsNullOrEmpty(e.PropertyName) || e.PropertyName == nameof(IOnePageSelectionSource.SelectedCount)))
                ApplyItemCountVisibility();
        }

        private void ApplyItemCountVisibility()
        {
            if (StackConfig is null) return;
            var count = ItemsSource switch
            {
                ICollection collection => collection.Count,
                IEnumerable items => items.Cast<object>().Count(),
                _ => (int?)null,
            };
            var selected = (ItemsSource as IOnePageSelectionSource)?.SelectedCount ?? 0;
            var fallback = StackConfig.GetOnePageAttribute<OnePageVisibleWhenCountAttribute>();
            foreach (var button in Buttons)
            {
                var rule = button.OnePageId.GetOnePageAttribute<OnePageVisibleWhenCountAttribute>() ?? fallback;
                if (rule is null) continue;
                var value = rule.Selected ? selected : count;
                button.IsVisible = count is null || (value >= rule.Minimum && value <= rule.Maximum);
            }
        }
    }
}
