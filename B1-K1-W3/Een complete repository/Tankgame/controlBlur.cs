using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class controlBlur : MonoBehaviour
{
    public Volume globalVolume;
    private DepthOfField dof;

    private bool toggleDof;
    public float focusDistance;
    
    public void ToggleBackgroungUI()
    {
        toggleDof = !toggleDof;
        if (globalVolume.profile.TryGet(out dof))
        {
            dof.active = toggleDof;
            dof.focusDistance.value = focusDistance;
            Debug.Log("Toggled background blur: " + toggleDof);
        }
    }
}
