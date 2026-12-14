using System;
using UnityEditor;
using UnityEngine;

public static class ResearchTracePhaseTwo
{
    [MenuItem("ResearchTrace/Verify Phase 2 walking routes")]
    public static void VerifyWalkingRoutes()
    {
        var visitor = GameObject.Find("Reception visitor");
        if (!EditorApplication.isPlaying || visitor == null ||
            !visitor.TryGetComponent(out CharacterController controller))
            throw new InvalidOperationException("Open the ResearchTrace scene and start Play Mode first.");

        Vector3 originalPosition = visitor.transform.position;
        try
        {
            Place(controller, new Vector3(0, -.02f, -9.1f));
            WalkTo(controller, -7.25f, -9.1f);
            WalkTo(controller, -7.25f, 15.5f);
            foreach (float x in new[] { -22f, -11f, 0f, 11f, 22f })
            {
                WalkTo(controller, x, 15.5f);
                WalkTo(controller, x, 23f);
                WalkTo(controller, x, 15.5f);
            }

            WalkTo(controller, 26.7f, 15.5f);
            CollisionFlags impact = controller.Move(Vector3.right * 2);
            if ((impact & CollisionFlags.Sides) == 0 || controller.transform.position.x >= 27.5f)
                throw new InvalidOperationException("The concourse perimeter did not stop the visitor.");

            WalkTo(controller, 7.25f, 15.5f);
            WalkTo(controller, 7.25f, 7f);
            WalkTo(controller, 0, 7f);
            WalkTo(controller, 0, -9.1f);
            Debug.Log("ResearchTrace Phase 2 walking routes passed: all five rooms, both reception passages, supported floors and concourse perimeter collision.");
        }
        finally
        {
            Place(controller, originalPosition);
        }
    }

    private static void WalkTo(CharacterController controller, float x, float z)
    {
        Vector3 target = new(x, 0, z);
        Vector3 start = controller.transform.position;
        Vector3 direction = target - new Vector3(start.x, 0, start.z);
        int steps = Mathf.Max(1, Mathf.CeilToInt(direction.magnitude / .2f));
        for (int step = 0; step < steps; step++)
        {
            controller.Move(direction / steps + Vector3.down * .07f);
            Vector3 position = controller.transform.position;
            if (position.y < -.15f)
                throw new InvalidOperationException($"The visitor fell below the floor near {position}.");
        }

        Vector3 finish = controller.transform.position;
        if (Vector2.Distance(new Vector2(finish.x, finish.z), new Vector2(x, z)) > .20f)
            throw new InvalidOperationException($"The route to ({x}, {z}) was blocked near {finish}.");
    }

    private static void Place(CharacterController controller, Vector3 position)
    {
        controller.enabled = false;
        controller.transform.position = position;
        controller.enabled = true;
        Physics.SyncTransforms();
    }
}
