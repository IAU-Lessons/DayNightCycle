using System;

/// <summary>
/// Float variable reference object.
/// </summary>
[Serializable]
public class FloatReference
{
    public bool useConstant;
    public float ConstantValue;
    public FloatVariable Variable;

    public float Value
    {
        get
        {
            return useConstant ? ConstantValue : Variable.value;
        }
    }
}
