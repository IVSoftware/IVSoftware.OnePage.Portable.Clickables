using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using System;
using System.Collections;
using System.Collections.Specialized;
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
                _itemsSource = value;
                if (_itemsSource is not null) _itemsSource.CollectionChanged += OnItemsChanged;
                ApplyItemCountVisibility();
                OnPropertyChanged();
            }
        }

        private void OnItemsChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (ReferenceEquals(sender, _itemsSource)) ApplyItemCountVisibility();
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
            var fallback = StackConfig.GetOnePageAttribute<OnePageVisibleWhenCountAttribute>();
            foreach (var button in Buttons)
            {
                var rule = button.OnePageId.GetOnePageAttribute<OnePageVisibleWhenCountAttribute>() ?? fallback;
                if (rule is not null)
                    button.IsVisible = count is null || (count >= rule.Minimum && count <= rule.Maximum);
            }
        }
    }
}
