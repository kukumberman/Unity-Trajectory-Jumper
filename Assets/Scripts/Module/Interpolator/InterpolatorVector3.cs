using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InterpolatorVector3 : Interpolator<Vector3>
{
    protected override void HandleValue()
    {
        m_Percentage01 += GetSpeed() * Time.deltaTime;
        float smoothPercentage = GetSmoothPercentage();
        m_CurrentValue = Vector3.Lerp(m_StartValue, m_TargetValue, smoothPercentage);
    }
}
