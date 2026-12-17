using Basalto.Core.Interaction;
using Basalto.Core.Theming;

namespace Basalto.Core.Tests.Interaction;

public sealed class ControlStateMachineTests
{
    [Fact]
    public void Constructor_Defaults_IsEnabledWithNoInteractionState()
    {
        var machine = new ControlStateMachine();

        Assert.True(machine.IsEnabled);
        Assert.False(machine.IsDisabled);
        Assert.False(machine.IsHovered);
        Assert.False(machine.IsPressed);
        Assert.False(machine.IsFocused);
        Assert.False(machine.IsFocusVisible);
        Assert.False(machine.IsDragging);
        Assert.Null(machine.FocusOrigin);
        Assert.Equal(StateLayerKind.None, machine.ActiveStateLayer);
        Assert.Equal(0, machine.ActiveStateLayerOpacity);
    }

    [Fact]
    public void Constructor_Disabled_StartsDisabled()
    {
        var machine = new ControlStateMachine(isEnabled: false);

        Assert.False(machine.IsEnabled);
        Assert.True(machine.IsDisabled);
        Assert.Equal(StateLayerKind.None, machine.ActiveStateLayer);
    }

    [Fact]
    public void ShowsFocusRing_IsTrueOnlyForKeyboard()
    {
        Assert.True(FocusOrigin.Keyboard.ShowsFocusRing());
        Assert.False(FocusOrigin.Pointer.ShowsFocusRing());
        Assert.False(FocusOrigin.Programmatic.ShowsFocusRing());
    }

    [Fact]
    public void DisabledMachine_IgnoresPointerKeyboardFocusAndDrag()
    {
        var machine = new ControlStateMachine(isEnabled: false);
        int events = 0;
        machine.StateChanged += (_, _) => events++;

        machine.PointerEnter();
        machine.PointerDown();
        Assert.False(machine.PointerUp());
        machine.Focus(FocusOrigin.Keyboard);
        machine.BeginDrag();
        Assert.False(machine.KeyDown(ControlKey.Enter));
        Assert.False(machine.KeyDown(ControlKey.Space));
        Assert.False(machine.KeyUp(ControlKey.Space));
        Assert.False(machine.KeyUp(ControlKey.Enter));

        Assert.False(machine.IsHovered);
        Assert.False(machine.IsPressed);
        Assert.False(machine.IsFocused);
        Assert.False(machine.IsFocusVisible);
        Assert.False(machine.IsDragging);
        Assert.Null(machine.FocusOrigin);
        Assert.Equal(0, events);
    }

    [Fact]
    public void Focus_Keyboard_ShowsFocusRing()
    {
        var machine = new ControlStateMachine();

        machine.Focus(FocusOrigin.Keyboard);

        Assert.True(machine.IsFocused);
        Assert.True(machine.IsFocusVisible);
        Assert.Equal(FocusOrigin.Keyboard, machine.FocusOrigin);
    }

    [Fact]
    public void Focus_PointerAndProgrammatic_DoNotShowFocusRing()
    {
        var machine = new ControlStateMachine();

        machine.Focus(FocusOrigin.Pointer);
        Assert.True(machine.IsFocused);
        Assert.False(machine.IsFocusVisible);
        Assert.Equal(FocusOrigin.Pointer, machine.FocusOrigin);

        machine.Focus(FocusOrigin.Programmatic);
        Assert.True(machine.IsFocused);
        Assert.False(machine.IsFocusVisible);
        Assert.Equal(FocusOrigin.Programmatic, machine.FocusOrigin);

        machine.Focus(FocusOrigin.Keyboard);
        Assert.True(machine.IsFocusVisible);

        machine.Focus(FocusOrigin.Pointer);
        Assert.False(machine.IsFocusVisible);
        Assert.Equal(FocusOrigin.Pointer, machine.FocusOrigin);
    }

    [Fact]
    public void Focus_DefaultOrigin_IsProgrammatic()
    {
        var machine = new ControlStateMachine();

        machine.Focus();

        Assert.Equal(FocusOrigin.Programmatic, machine.FocusOrigin);
        Assert.False(machine.IsFocusVisible);
    }

    [Fact]
    public void Blur_ClearsFocusState_MatchingNoEventWhenAlreadyBlurred()
    {
        var machine = new ControlStateMachine();
        machine.Focus(FocusOrigin.Keyboard);
        int events = 0;
        machine.StateChanged += (_, _) => events++;

        machine.Blur();

        Assert.False(machine.IsFocused);
        Assert.False(machine.IsFocusVisible);
        Assert.Null(machine.FocusOrigin);
        Assert.Equal(1, events);

        machine.Blur();
        Assert.Equal(1, events);
    }

    [Fact]
    public void Focus_InvalidOrigin_Throws()
    {
        var machine = new ControlStateMachine();

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => machine.Focus((FocusOrigin)99));

        Assert.Equal("origin", exception.ParamName);
    }

    [Fact]
    public void KeyMethods_InvalidKey_Throw()
    {
        var machine = new ControlStateMachine();

        Assert.Equal("key", Assert.Throws<ArgumentOutOfRangeException>(() => machine.KeyDown((ControlKey)99)).ParamName);
        Assert.Equal("key", Assert.Throws<ArgumentOutOfRangeException>(() => machine.KeyUp((ControlKey)99)).ParamName);
    }

    [Fact]
    public void Pointer_HoverPressReleaseInside_Activates()
    {
        var machine = new ControlStateMachine();
        var states = new List<(bool Hovered, bool Pressed)>();
        machine.StateChanged += (_, _) => states.Add((machine.IsHovered, machine.IsPressed));

        machine.PointerEnter();
        machine.PointerDown();
        bool firstRelease = machine.PointerUp(isInside: true);
        bool secondRelease = machine.PointerUp(isInside: true);
        machine.PointerLeave();

        Assert.True(firstRelease);
        Assert.False(secondRelease);
        Assert.False(machine.IsHovered);
        Assert.False(machine.IsPressed);
        Assert.Equal(
            new[]
            {
                (true, false),
                (true, true),
                (true, false),
                (false, false),
            },
            states);
    }

    [Fact]
    public void Pointer_ReleaseOutside_DoesNotActivate()
    {
        var machine = new ControlStateMachine();
        machine.PointerEnter();
        machine.PointerDown();

        bool activated = machine.PointerUp(isInside: false);

        Assert.False(activated);
        Assert.False(machine.IsPressed);
        Assert.True(machine.IsHovered);
    }

    [Fact]
    public void Pointer_LeaveDuringPress_CancelsPress()
    {
        var machine = new ControlStateMachine();
        machine.PointerEnter();
        machine.PointerDown();

        machine.PointerLeave();
        bool activated = machine.PointerUp(isInside: true);

        Assert.False(activated);
        Assert.False(machine.IsHovered);
        Assert.False(machine.IsPressed);
    }

    [Fact]
    public void Pointer_Cancel_ClearsHoverPressAndDrag()
    {
        var machine = new ControlStateMachine();
        machine.PointerEnter();
        machine.PointerDown();
        machine.BeginDrag();

        machine.PointerCancel();

        Assert.False(machine.IsHovered);
        Assert.False(machine.IsPressed);
        Assert.False(machine.IsDragging);
    }

    [Fact]
    public void Keyboard_Space_PressesOnDownAndActivatesOnUp()
    {
        var machine = new ControlStateMachine();

        bool downActivated = machine.KeyDown(ControlKey.Space);
        Assert.False(downActivated);
        Assert.True(machine.IsPressed);
        Assert.Equal(StateLayerKind.Pressed, machine.ActiveStateLayer);

        bool upActivated = machine.KeyUp(ControlKey.Space);
        Assert.True(upActivated);
        Assert.False(machine.IsPressed);
        Assert.Equal(StateLayerKind.None, machine.ActiveStateLayer);

        Assert.False(machine.KeyUp(ControlKey.Space));
    }

    [Fact]
    public void Keyboard_Enter_ActivatesOnDownIncludingRepeat()
    {
        var machine = new ControlStateMachine();
        int events = 0;
        machine.StateChanged += (_, _) => events++;

        Assert.True(machine.KeyDown(ControlKey.Enter));
        Assert.True(machine.IsPressed);
        Assert.Equal(1, events);

        Assert.True(machine.KeyDown(ControlKey.Enter));
        Assert.True(machine.IsPressed);
        Assert.Equal(1, events);

        Assert.False(machine.KeyUp(ControlKey.Enter));
        Assert.False(machine.IsPressed);
        Assert.Equal(2, events);

        Assert.False(machine.KeyUp(ControlKey.Enter));
        Assert.Equal(2, events);
    }

    [Fact]
    public void Keyboard_KeyUpWithoutPress_DoesNotActivate()
    {
        var machine = new ControlStateMachine();

        Assert.False(machine.KeyUp(ControlKey.Space));
        Assert.False(machine.KeyUp(ControlKey.Enter));
        Assert.False(machine.IsPressed);
    }

    [Fact]
    public void Keyboard_Escape_CancelsPressAndDragButKeepsHoverAndFocus()
    {
        var machine = new ControlStateMachine();
        machine.PointerEnter();
        machine.Focus(FocusOrigin.Keyboard);
        machine.PointerDown();
        machine.BeginDrag();
        int events = 0;
        machine.StateChanged += (_, _) => events++;

        Assert.False(machine.KeyDown(ControlKey.Escape));

        Assert.False(machine.IsPressed);
        Assert.False(machine.IsDragging);
        Assert.True(machine.IsHovered);
        Assert.True(machine.IsFocused);
        Assert.True(machine.IsFocusVisible);
        Assert.Equal(1, events);

        machine.KeyDown(ControlKey.Space);
        machine.KeyDown(ControlKey.Escape);
        Assert.False(machine.IsPressed);
        Assert.False(machine.KeyUp(ControlKey.Space));
    }

    [Fact]
    public void Blur_ClearsKeyboardHeldPresses()
    {
        var machine = new ControlStateMachine();
        machine.Focus(FocusOrigin.Keyboard);
        machine.KeyDown(ControlKey.Space);
        machine.KeyDown(ControlKey.Enter);

        machine.Blur();

        Assert.False(machine.IsFocused);
        Assert.False(machine.IsPressed);
        Assert.False(machine.KeyUp(ControlKey.Space));
        Assert.False(machine.IsPressed);
    }

    [Fact]
    public void Blur_KeepsPointerPressAndHover()
    {
        var machine = new ControlStateMachine();
        machine.Focus(FocusOrigin.Keyboard);
        machine.PointerEnter();
        machine.PointerDown();

        machine.Blur();

        Assert.False(machine.IsFocused);
        Assert.True(machine.IsHovered);
        Assert.True(machine.IsPressed);
        Assert.True(machine.PointerUp());
    }

    [Fact]
    public void Disable_ClearsTransientStateAndReenableStartsClean()
    {
        var machine = new ControlStateMachine();
        machine.PointerEnter();
        machine.PointerDown();
        machine.Focus(FocusOrigin.Keyboard);
        machine.BeginDrag();
        int events = 0;
        machine.StateChanged += (_, _) => events++;

        machine.IsEnabled = false;

        Assert.True(machine.IsDisabled);
        Assert.False(machine.IsHovered);
        Assert.False(machine.IsPressed);
        Assert.False(machine.IsFocused);
        Assert.False(machine.IsFocusVisible);
        Assert.False(machine.IsDragging);
        Assert.Null(machine.FocusOrigin);
        Assert.Equal(1, events);

        machine.IsEnabled = false;
        Assert.Equal(1, events);

        machine.IsEnabled = true;
        Assert.Equal(2, events);
        Assert.True(machine.IsEnabled);
        Assert.False(machine.IsHovered);
        Assert.False(machine.IsPressed);
        Assert.False(machine.IsFocused);
        Assert.False(machine.IsDragging);
    }

    [Fact]
    public void StateLayer_Hover_HasHoverOpacity()
    {
        var machine = new ControlStateMachine();
        machine.PointerEnter();

        Assert.Equal(StateLayerKind.Hover, machine.ActiveStateLayer);
        Assert.Equal(DesignTokens.StateHover, machine.ActiveStateLayerOpacity);
        Assert.Equal(0.08, machine.ActiveStateLayerOpacity);
    }

    [Fact]
    public void StateLayer_Priority_DragPressFocusHover()
    {
        var machine = new ControlStateMachine();
        machine.PointerEnter();
        Assert.Equal(StateLayerKind.Hover, machine.ActiveStateLayer);

        machine.Focus(FocusOrigin.Keyboard);
        Assert.Equal(StateLayerKind.Focus, machine.ActiveStateLayer);
        Assert.Equal(DesignTokens.StateFocus, machine.ActiveStateLayerOpacity);

        machine.PointerDown();
        Assert.Equal(StateLayerKind.Pressed, machine.ActiveStateLayer);
        Assert.Equal(DesignTokens.StatePressed, machine.ActiveStateLayerOpacity);

        machine.BeginDrag();
        Assert.Equal(StateLayerKind.Dragged, machine.ActiveStateLayer);
        Assert.Equal(DesignTokens.StateDragged, machine.ActiveStateLayerOpacity);

        machine.EndDrag();
        Assert.False(machine.IsPressed);
        Assert.Equal(StateLayerKind.Focus, machine.ActiveStateLayer);

        machine.KeyDown(ControlKey.Space);
        Assert.Equal(StateLayerKind.Pressed, machine.ActiveStateLayer);

        machine.KeyUp(ControlKey.Space);
        Assert.Equal(StateLayerKind.Focus, machine.ActiveStateLayer);

        machine.Focus(FocusOrigin.Pointer);
        Assert.Equal(StateLayerKind.Hover, machine.ActiveStateLayer);

        machine.PointerLeave();
        Assert.Equal(StateLayerKind.None, machine.ActiveStateLayer);
        Assert.Equal(0, machine.ActiveStateLayerOpacity);
    }

    [Fact]
    public void StateLayer_Disabled_HasNoOverlay()
    {
        var machine = new ControlStateMachine();
        machine.PointerEnter();
        machine.PointerDown();
        machine.Focus(FocusOrigin.Keyboard);
        machine.BeginDrag();

        machine.IsEnabled = false;

        Assert.Equal(StateLayerKind.None, machine.ActiveStateLayer);
        Assert.Equal(0, machine.ActiveStateLayerOpacity);
    }

    [Fact]
    public void ApplyStateLayer_CompositesActiveLayerOverContainer()
    {
        BasaltoColor container = BasaltoColor.FromHex("#FFFFFF");
        BasaltoColor content = BasaltoColor.FromHex("#000000");

        var idle = new ControlStateMachine();
        Assert.Equal(container, idle.ApplyStateLayer(container, content));

        var hover = new ControlStateMachine();
        hover.PointerEnter();
        Assert.Equal(DesignTokens.ApplyHover(container, content), hover.ApplyStateLayer(container, content));

        var focus = new ControlStateMachine();
        focus.Focus(FocusOrigin.Keyboard);
        Assert.Equal(DesignTokens.ApplyFocus(container, content), focus.ApplyStateLayer(container, content));

        var pressed = new ControlStateMachine();
        pressed.PointerDown();
        Assert.Equal(DesignTokens.ApplyPressed(container, content), pressed.ApplyStateLayer(container, content));

        var dragged = new ControlStateMachine();
        dragged.PointerDown();
        dragged.BeginDrag();
        Assert.Equal(DesignTokens.ApplyDragged(container, content), dragged.ApplyStateLayer(container, content));

        var disabled = new ControlStateMachine(isEnabled: false);
        Assert.Equal(container, disabled.ApplyStateLayer(container, content));
    }

    [Fact]
    public void StateChanged_RaisedOnlyWhenObservableStateChanges()
    {
        var machine = new ControlStateMachine();
        int events = 0;
        machine.StateChanged += (_, _) => events++;

        machine.PointerEnter();
        machine.PointerEnter();
        Assert.Equal(1, events);

        machine.PointerDown();
        machine.PointerDown();
        Assert.Equal(2, events);

        machine.PointerUp();
        machine.PointerUp();
        Assert.Equal(3, events);

        machine.Focus(FocusOrigin.Keyboard);
        machine.Focus(FocusOrigin.Keyboard);
        Assert.Equal(4, events);

        machine.Focus(FocusOrigin.Pointer);
        Assert.Equal(5, events);

        machine.BeginDrag();
        machine.BeginDrag();
        Assert.Equal(6, events);

        machine.EndDrag();
        machine.EndDrag();
        Assert.Equal(7, events);

        machine.IsEnabled = true;
        Assert.Equal(7, events);
    }

    [Fact]
    public void Reset_ClearsTransientStateAndKeepsEnabledFlag()
    {
        var machine = new ControlStateMachine();
        machine.PointerEnter();
        machine.PointerDown();
        machine.Focus(FocusOrigin.Keyboard);
        machine.BeginDrag();
        int events = 0;
        machine.StateChanged += (_, _) => events++;

        machine.Reset();

        Assert.True(machine.IsEnabled);
        Assert.False(machine.IsHovered);
        Assert.False(machine.IsPressed);
        Assert.False(machine.IsFocused);
        Assert.False(machine.IsFocusVisible);
        Assert.False(machine.IsDragging);
        Assert.Null(machine.FocusOrigin);
        Assert.Equal(1, events);

        machine.Reset();
        Assert.Equal(1, events);
    }

    [Fact]
    public void Reset_DisabledMachine_StaysDisabled()
    {
        var machine = new ControlStateMachine(isEnabled: false);

        machine.Reset();

        Assert.True(machine.IsDisabled);
        Assert.Equal(StateLayerKind.None, machine.ActiveStateLayer);
    }
}
