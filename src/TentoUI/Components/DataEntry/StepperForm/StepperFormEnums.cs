namespace TentoUI;

/// <summary>
/// Layout orientation for the StepperForm component.
/// </summary>
public enum StepperFormLayout
{
    /// <summary>
    /// Stepper track placed horizontally above the form card.
    /// </summary>
    Horizontal,

    /// <summary>
    /// Stepper track placed vertically on the left side with form fields on the right.
    /// </summary>
    Vertical
}

/// <summary>
/// Internal interface for step registration within StepperForm.
/// </summary>
public interface IStepperFormContext
{
    /// <summary>Registers a step with the parent StepperForm.</summary>
    /// <param name="step">The step component to register.</param>
    void RegisterStep(StepperFormStep step);
    /// <summary>Unregisters a step from the parent StepperForm.</summary>
    /// <param name="step">The step component to unregister.</param>
    void UnregisterStep(StepperFormStep step);
}
