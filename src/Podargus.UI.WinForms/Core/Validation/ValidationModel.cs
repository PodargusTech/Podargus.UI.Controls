using System;

namespace Podargus.UI.WinForms.Core.Validation;

public enum ValidationState
{
    Valid,
    Warning,
    Error
}

public sealed class ValidationMessage
{
    public ValidationMessage(string propertyName, string message, ValidationState state)
    {
        PropertyName = propertyName ?? string.Empty;
        Message = message ?? string.Empty;
        State = state;
    }

    public string PropertyName { get; }

    public string Message { get; }

    public ValidationState State { get; }
}

public interface IValidatableControl
{
    ValidationState ValidationState { get; }

    string? ValidationMessage { get; }

    bool Validate();

    event EventHandler? ValidationChanged;
}
