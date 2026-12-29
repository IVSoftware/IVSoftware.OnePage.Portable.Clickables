using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

namespace IVSoftware.OnePage.Portable.Clickables;

public sealed class RadioGroupChangedEventArgs : EventArgs
{
    internal RadioGroupChangedEventArgs(Enum group, Enum? previous, Enum? current)
        => (Group, Previous, Current) = (group, previous, current);

    public Enum Group { get; }
    public Enum? Previous { get; }
    public Enum? Current { get; }
}

public partial class OPClickableStackImpl
{
    /// <summary>Both gesture and programmatic changes publish once after the group settles.</summary>
    public event EventHandler<RadioGroupChangedEventArgs>? RadioGroupChanged;

    private void ConfigureGroups(IEnumerable<OPButtonImpl> buttons)
    {
        foreach (var set in buttons.GroupBy(b => b.OnePageId.GetOnePageAttribute<OnePageGroupAttribute>()?.Group))
        {
            if (set.Key is not { } id) continue;
            var policy = id.GetOnePageAttribute<OnePageRadioAttribute>();
            var group = policy == null ? null : new RadioGroup(this, id, policy);
            foreach (var button in set)
            {
                button.XOP.SetBoundAttributeValue(id, "group");
                if (group == null) continue;
                button.XOP.SetBoundAttributeValue(policy!, "radio");
                button.Group = group;
                button.Behavior = OnePageButtonBehavior.Radio;
                button.SetChecked(false);
            }
        }
    }

    internal sealed class RadioGroup
    {
        private readonly OPClickableStackImpl owner;
        private readonly Enum id;
        internal OnePageRadioAttribute Policy { get; }
        internal bool IsBusy { get; private set; }
        private OPButtonImpl? selected;

        internal RadioGroup(OPClickableStackImpl owner, Enum id, OnePageRadioAttribute policy)
            => (this.owner, this.id, Policy) = (owner, id, policy);

        // Observe the existing click's lifetime. Its caller still owns completion and errors.
        internal void Observe(ClickableEventArgs e)
        {
            if (IsBusy) return;
            var wait = e.GetAwaiter();
            if (wait.IsCompleted) return;
            SetBusy(true);
            wait.OnCompleted(() => SetBusy(false));
        }

        private void SetBusy(bool busy)
        {
            IsBusy = busy;
            foreach (var button in owner.Buttons.Where(b => b.Group == this))
                button.NotifyRadioBusy();
        }

        internal void Change(OPButtonImpl member, bool? value)
        {
            if (member.IsChecked == value) return;
            var previous = selected;
            if (value == true) selected = member;
            else if (member == selected) selected = null;

            // Make before break. A reactive uncheck never manufactures a gesture.
            member.SetChecked(value);
            if (previous == selected) return;
            if (previous != member) previous?.SetChecked(false);
            owner.RadioGroupChanged?.Invoke(owner, new(id, previous?.OnePageId, selected?.OnePageId));
        }
    }
}
