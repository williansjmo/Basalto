using Basalto.Core.Theming;
using FocusOriginType = Basalto.Core.Interaction.FocusOrigin;

namespace Basalto.Core.Interaction;

/// <summary>
/// Headless interaction state for a single control: hover, pressed, dragging, focus and focus-ring visibility,
/// plus the resulting state-layer overlay. Platforms translate pointer, keyboard and focus events into calls
/// on this state machine and paint from its properties.
/// </summary>
/// <remarks>
/// The state machine is intended for the UI thread of a control and is not thread-safe. Pressing follows native
/// button semantics: Enter activates on key down, Space activates on key up, and a pointer press only activates
/// when released inside the control. Disabling the control clears all transient interaction state.
/// </remarks>
public sealed class ControlStateMachine
{
    private bool _isEnabled;
    private bool _isHovered;
    private bool _pointerPressed;
    private bool _enterHeld;
    private bool _spaceHeld;
    private bool _isFocused;
    private bool _isFocusVisible;
    private FocusOriginType _focusOrigin;
    private bool _isDragging;

    /// <summary>
    /// Initializes a new state machine.
    /// </summary>
    /// <param name="isEnabled">Initial enabled state. Defaults to <see langword="true"/>.</param>
    public ControlStateMachine(bool isEnabled = true)
    {
        _isEnabled = isEnabled;
    }

    /// <summary>
    /// Raised once after a public operation changes the observable state (enabled, hover, press, drag, focus or focus visibility).
    /// </summary>
    public event EventHandler? StateChanged;

    /// <summary>Gets or sets a value indicating whether the control accepts interaction. Setting it to <see langword="false"/> clears hover, press, drag and focus.</summary>
    public bool IsEnabled
    {
        get => _isEnabled;
        set => Mutate(() =>
        {
            _isEnabled = value;
            if (!value)
            {
                ClearInteractionState();
            }
        });
    }

    /// <summary>Gets a value indicating whether the control rejects interaction.</summary>
    public bool IsDisabled => !_isEnabled;

    /// <summary>Gets a value indicating whether the pointer is over the control.</summary>
    public bool IsHovered => _isHovered;

    /// <summary>Gets a value indicating whether the control is held down by a pointer or by Enter/Space.</summary>
    public bool IsPressed => _pointerPressed || _enterHeld || _spaceHeld;

    /// <summary>Gets a value indicating whether the control currently has focus.</summary>
    public bool IsFocused => _isFocused;

    /// <summary>Gets a value indicating whether the focus ring should be drawn.</summary>
    public bool IsFocusVisible => _isFocusVisible;

    /// <summary>Gets a value indicating whether a drag operation is in progress.</summary>
    public bool IsDragging => _isDragging;

    /// <summary>Gets the modality that moved focus to the control, or <see langword="null"/> when the control is not focused.</summary>
    public FocusOriginType? FocusOrigin => _isFocused ? _focusOrigin : null;

    /// <summary>
    /// Gets the active state-layer overlay. Priority when enabled is: dragged, pressed, visible focus, hover, none.
    /// Disabled controls have no state layer and use the dedicated disabled tokens instead.
    /// </summary>
    public StateLayerKind ActiveStateLayer
    {
        get
        {
            if (!_isEnabled)
            {
                return StateLayerKind.None;
            }

            if (_isDragging)
            {
                return StateLayerKind.Dragged;
            }

            if (IsPressed)
            {
                return StateLayerKind.Pressed;
            }

            if (_isFocused && _isFocusVisible)
            {
                return StateLayerKind.Focus;
            }

            return _isHovered ? StateLayerKind.Hover : StateLayerKind.None;
        }
    }

    /// <summary>Gets the opacity of <see cref="ActiveStateLayer"/>, or 0 when no overlay is active.</summary>
    public double ActiveStateLayerOpacity => ActiveStateLayer switch
    {
        StateLayerKind.Hover => DesignTokens.StateHover,
        StateLayerKind.Focus => DesignTokens.StateFocus,
        StateLayerKind.Pressed => DesignTokens.StatePressed,
        StateLayerKind.Dragged => DesignTokens.StateDragged,
        _ => 0,
    };

    /// <summary>
    /// Composites <see cref="ActiveStateLayer"/> over a container using the shared state-layer tokens.
    /// Returns <paramref name="container"/> unchanged when no overlay is active.
    /// </summary>
    /// <param name="container">Base container color.</param>
    /// <param name="content">Overlay/content color used for the state layer.</param>
    /// <returns>The composited container color.</returns>
    public BasaltoColor ApplyStateLayer(BasaltoColor container, BasaltoColor content) =>
        ActiveStateLayer == StateLayerKind.None
            ? container
            : DesignTokens.ApplyStateLayer(container, content, ActiveStateLayerOpacity);

    /// <summary>Clears all transient interaction state (hover, press, drag, focus and focus visibility) without changing <see cref="IsEnabled"/>.</summary>
    public void Reset() => Mutate(ClearInteractionState);

    /// <summary>Marks the control as hovered when it is enabled.</summary>
    public void PointerEnter() => Mutate(() =>
    {
        if (_isEnabled)
        {
            _isHovered = true;
        }
    });

    /// <summary>
    /// Marks the pointer as no longer over the control. An active pointer press is cancelled because release outside
    /// must not activate the control.
    /// </summary>
    public void PointerLeave() => Mutate(() =>
    {
        _isHovered = false;
        _pointerPressed = false;
    });

    /// <summary>Starts a primary-pointer press when the control is enabled.</summary>
    public void PointerDown() => Mutate(() =>
    {
        if (_isEnabled)
        {
            _pointerPressed = true;
        }
    });

    /// <summary>
    /// Ends a primary-pointer press.
    /// </summary>
    /// <param name="isInside"><see langword="true"/> when the pointer is released inside the control; <see langword="false"/> outside.</param>
    /// <returns><see langword="true"/> when the control was pressed, is enabled and the release happened inside; otherwise <see langword="false"/>.</returns>
    public bool PointerUp(bool isInside = true)
    {
        bool activated = false;
        Mutate(() =>
        {
            activated = _isEnabled && _pointerPressed && isInside;
            _pointerPressed = false;
        });

        return activated;
    }

    /// <summary>Cancels an active pointer interaction (for example <c>pointercancel</c>), clearing hover, pointer press and drag.</summary>
    public void PointerCancel() => Mutate(() =>
    {
        _isHovered = false;
        _pointerPressed = false;
        _isDragging = false;
    });

    /// <summary>
    /// Processes a key down. Enter activates immediately and repeats while held; Space only enters the pressed state
    /// until key up; Escape cancels presses and drags.
    /// </summary>
    /// <param name="key">Key that was pressed.</param>
    /// <returns><see langword="true"/> when the key activates the control on key down (Enter); otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="key"/> is not a defined <see cref="ControlKey"/>.</exception>
    public bool KeyDown(ControlKey key)
    {
        ValidateKey(key);
        bool activated = false;

        Mutate(() =>
        {
            if (!_isEnabled)
            {
                return;
            }

            switch (key)
            {
                case ControlKey.Enter:
                    _enterHeld = true;
                    activated = true;
                    break;
                case ControlKey.Space:
                    _spaceHeld = true;
                    break;
                case ControlKey.Escape:
                    _pointerPressed = false;
                    _enterHeld = false;
                    _spaceHeld = false;
                    _isDragging = false;
                    break;
            }
        });

        return activated;
    }

    /// <summary>
    /// Processes a key up. Space activates on release when it was held while enabled; Enter only clears its pressed state.
    /// </summary>
    /// <param name="key">Key that was released.</param>
    /// <returns><see langword="true"/> when Space was held and activates the control; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="key"/> is not a defined <see cref="ControlKey"/>.</exception>
    public bool KeyUp(ControlKey key)
    {
        ValidateKey(key);
        bool activated = false;

        Mutate(() =>
        {
            switch (key)
            {
                case ControlKey.Enter:
                    _enterHeld = false;
                    break;
                case ControlKey.Space:
                    activated = _isEnabled && _spaceHeld;
                    _spaceHeld = false;
                    break;
                case ControlKey.Escape:
                    break;
            }
        });

        return activated;
    }

    /// <summary>
    /// Focuses the control when it is enabled and records where the focus came from.
    /// </summary>
    /// <param name="origin">Input modality that moved focus. Defaults to <see cref="Basalto.Core.Interaction.FocusOrigin.Programmatic"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="origin"/> is not a defined <see cref="Basalto.Core.Interaction.FocusOrigin"/>.</exception>
    public void Focus(FocusOriginType origin = FocusOriginType.Programmatic)
    {
        ValidateOrigin(origin);
        Mutate(() =>
        {
            if (!_isEnabled)
            {
                return;
            }

            _isFocused = true;
            _focusOrigin = origin;
            _isFocusVisible = origin.ShowsFocusRing();
        });
    }

    /// <summary>
    /// Removes focus and clears keyboard-held presses (Enter/Space) so no key remains visually pressed after focus leaves.
    /// Pointer press and drag state are controlled by their own events.
    /// </summary>
    public void Blur() => Mutate(() =>
    {
        _isFocused = false;
        _isFocusVisible = false;
        _focusOrigin = default;
        _enterHeld = false;
        _spaceHeld = false;
    });

    /// <summary>Starts a drag operation when the control is enabled.</summary>
    public void BeginDrag() => Mutate(() =>
    {
        if (_isEnabled)
        {
            _isDragging = true;
        }
    });

    /// <summary>Ends a drag operation and clears any pointer press that initiated it.</summary>
    public void EndDrag() => Mutate(() =>
    {
        _isDragging = false;
        _pointerPressed = false;
    });

    private static void ValidateKey(ControlKey key)
    {
        if (key is not (ControlKey.Enter or ControlKey.Space or ControlKey.Escape))
        {
            throw new ArgumentOutOfRangeException(nameof(key), key, "Unknown control key.");
        }
    }

    private static void ValidateOrigin(FocusOriginType origin)
    {
        if (origin is not (FocusOriginType.Pointer or FocusOriginType.Keyboard or FocusOriginType.Programmatic))
        {
            throw new ArgumentOutOfRangeException(nameof(origin), origin, "Unknown focus origin.");
        }
    }

    private void ClearInteractionState()
    {
        _isHovered = false;
        _pointerPressed = false;
        _enterHeld = false;
        _spaceHeld = false;
        _isFocused = false;
        _isFocusVisible = false;
        _focusOrigin = default;
        _isDragging = false;
    }

    private void Mutate(Action mutation)
    {
        StateSnapshot before = Capture();
        mutation();
        if (!before.Equals(Capture()))
        {
            StateChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private StateSnapshot Capture() =>
        new(_isEnabled, _isHovered, _pointerPressed, _enterHeld, _spaceHeld, _isFocused, _isFocusVisible, _focusOrigin, _isDragging);

    private readonly record struct StateSnapshot(
        bool IsEnabled,
        bool IsHovered,
        bool PointerPressed,
        bool EnterHeld,
        bool SpaceHeld,
        bool IsFocused,
        bool IsFocusVisible,
        FocusOriginType FocusOrigin,
        bool IsDragging);
}
