using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VisualSelectTracker : MonoBehaviour
{
    public Image image;
    public VisualSelect trackerFor = VisualSelect.brackets;

    public static List<VisualSelectTracker> allTrackers = new();
    public static Dictionary<VisualSelect, VisualSelectTracker> trackers = new();

    private RectTransform thisRect;
    private RectTransform targetRect;
    private bool visible;
    private double timeStart;

    void Start()
    {
        thisRect = GetComponent<RectTransform>();
        trackers[trackerFor] = this;
        allTrackers.Add(this);
        image.SetAlpha(0);
        visible = false;
    }

    public static void MoveTrackersTo(RectTransform rect, VisualSelect type)
    {
        foreach (VisualSelectTracker tracker in allTrackers)
        {
            tracker.MoveTo(rect, tracker.trackerFor == type);
        }
    }

    public static void MoveTrackersOutTo(RectTransform rect)
    {
        foreach (VisualSelectTracker tracker in allTrackers)
        {
            tracker.MoveTo(rect, false);
        }
    }

    public void MoveTo(RectTransform rect, bool activate)
    {
        if (activate)
            visible = true;
        else if (visible)
            visible = false;
        else
            return;
        
        targetRect = rect;
        visible = activate;
        timeStart = Time.unscaledTimeAsDouble;
    }

    private void Update()
    {
        if (targetRect != null)
        {
            float animTime = (float)(Time.unscaledTimeAsDouble - timeStart);
            float delta = Mathf.Clamp01(Time.unscaledDeltaTime * 10 * (1 + animTime * 10));

            Vector3 targetSize = targetRect.sizeDelta;
            Vector3 padding = new(20, 20, 0);
            thisRect.position = Vector3.Lerp(thisRect.position, targetRect.position, delta);
            thisRect.sizeDelta = Vector2.Lerp(thisRect.sizeDelta, targetSize + padding, delta);
        }
        image.LerpAlpha(visible ? 1 : 0, Time.unscaledDeltaTime * 5);
    }
}
