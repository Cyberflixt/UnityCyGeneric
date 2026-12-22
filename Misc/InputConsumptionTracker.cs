using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public static class InputConsumptionTracker
{
    private static readonly HashSet<InputControl> consumedControls = new();
    private static int lastFrame = -1;

    public static bool TryConsume(InputAction.CallbackContext context)
    {
        if (context.control == null)
            return false;

        EnsureFrameCurrent();
        return consumedControls.Add(context.control);
    }

    public static bool IsConsumed(InputAction.CallbackContext context)
    {
        if (context.control == null)
            return false;

        EnsureFrameCurrent();
        return consumedControls.Contains(context.control);
    }

    public static void ResetFrame()
    {
        consumedControls.Clear();
        lastFrame = Time.frameCount;
    }

    private static void EnsureFrameCurrent()
    {
        if (Time.frameCount != lastFrame)
        {
            consumedControls.Clear();
            lastFrame = Time.frameCount;
        }
    }
}
