using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class CustomRenderPipeline : RenderPipeline
{
    CameraRenderer renderer = new CameraRenderer();    
    
    protected override void Render(ScriptableRenderContext context, Camera[] cameras)
    {
        foreach (Camera camera in cameras)
        {
            renderer.Render(context, camera);
        }
    }

    // Unity 2022
    // protected override void Render(ScriptableRenderContext context, List<Camera> cameras)
    // {
    //     for (int i = 0; i < cameras.Count; i++)
    //     {
    //         renderer.Render(context, cameras[i]);
    //     }
    // }
}