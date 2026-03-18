namespace AppCircada.View.TriggerActions;

class ShakeAnimationTriggerAction : TriggerAction<VisualElement>
{
    protected async override void Invoke(VisualElement element)
    {
        await element.ScaleToAsync(0.85, 75, Easing.CubicInOut);
        await element.TranslateToAsync(-10,0,70,Easing.CubicInOut);
        await element.TranslateToAsync(10, 0, 70, Easing.CubicInOut);
        await element.TranslateToAsync(-10, 0, 70, Easing.CubicInOut);
        await element.TranslateToAsync(10, 0, 70, Easing.CubicInOut);
        await element.TranslateToAsync(0, 0, 70, Easing.CubicInOut);
        await element.ScaleToAsync(1, 75, Easing.CubicIn);
    }
}
