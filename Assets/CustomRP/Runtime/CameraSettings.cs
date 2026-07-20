using System;
using UnityEngine.Rendering;

[Serializable]
public class CameraSettings
{
    public PostFXSettings postFXSettings = default;    
    
    public bool maskLights = false;
    
    public bool overridePostFX = false;

    public bool copyColor = true, copyDepth = true;
    
    [RenderingLayerMaskField]
    public int renderingLayerMask = -1;
    
    [Serializable]
    public struct FinalBlendMode
    {
        public BlendMode source, destination;
    }

    public FinalBlendMode finalBlendMode = new FinalBlendMode
    {
        source = BlendMode.One,
        destination = BlendMode.Zero
    };
}