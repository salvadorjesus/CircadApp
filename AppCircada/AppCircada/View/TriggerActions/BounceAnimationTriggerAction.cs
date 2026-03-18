namespace AppCircada.View.TriggerActions;

public class BounceAnimationTriggerAction : TriggerAction<VisualElement>
{
    protected async override void Invoke(VisualElement element)
    {
        await element.ScaleToAsync(0.85, 75, Easing.CubicInOut);
        await element.ScaleToAsync(1, 600, Easing.BounceOut);
    }
}
