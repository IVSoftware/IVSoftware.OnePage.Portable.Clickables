using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.Portable.Common.Exceptions;
using System.Windows.Input;

namespace IVSoftware.OnePage.Portable.Clickables
{
    public partial class OPClickableStackImpl
    {
        /// <summary>
        /// Retains the command executed for descendant input independently of platform presentation.
        /// </summary>
        /// <remarks>
        /// Null disables command execution. The shared sink invokes the portable stack's
        /// handler before descendant subscribers. The stack owns CanExecute and Execute.
        /// Commands receive the original event arguments and choose whether to handle them.
        /// </remarks>
        public ICommand? ItemClickedCommand
        {
            get => _itemClickedCommand;
            set
            {
                if (!ReferenceEquals(_itemClickedCommand, value))
                {
                    _itemClickedCommand = value;
                    OnPropertyChanged();
                }
            }
        }
        ICommand? _itemClickedCommand;

        private void OnDescendantClickableEvent(object? sender, ClickableEventArgs e)
        {
            if (sender is IOnePageClickable opc)
            {
                var command = ItemClickedCommand;
                var context = new ItemClickedCommandContext(opc, e);
                if (e.CanExecuteDefault && command?.CanExecute(context) == true)
                {
                    command.Execute(context);
                }
            }
            else
            {
                this.ThrowHard<InvalidCastException>($"Expecting {nameof(IOnePageClickable)}");
            }
        }
    }
}
