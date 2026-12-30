using UnityEngine;

namespace ResearchTrace.Foundation
{
    public sealed partial class ReceptionApp
    {
        private ResearchAssetMotion visitor;
        private Renderer[] visitorRenderers;

        private void InitializeVisitor()
        {
            player.gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
            visitor = ResearchAssetMotion.Place(player.transform, "ResearchVisitor", Vector3.zero, 0, "Idle");
            if (visitor != null) visitorRenderers = visitor.GetComponentsInChildren<Renderer>();
        }

        private void MoveVisitor(Vector2 input, float dt)
        {
            Quaternion orbit = Quaternion.Euler(0, yaw, 0);
            Vector3 movement = orbit * Vector3.ClampMagnitude(new Vector3(input.x, 0, input.y), 1);
            Vector3 before = player.transform.position;
            player.SimpleMove(movement * 2.85f);
            Vector3 travel = player.transform.position - before;
            travel.y = 0;
            if (visitor != null)
            {
                Quaternion facing = movement.sqrMagnitude > .01f ? Quaternion.LookRotation(movement) : orbit;
                float turn = Quaternion.Angle(visitor.transform.rotation, facing);
                visitor.transform.rotation = Quaternion.RotateTowards(visitor.transform.rotation, facing, 420f * dt);
                visitor.AnimateVisitor(dt > 0 ? travel.magnitude / dt : 0, turn);
            }
            PositionVisitorCamera();
        }

        private void PositionVisitorCamera()
        {
            Quaternion orbit = Quaternion.Euler(pitch, yaw, 0);
            Vector3 eye = player.transform.position + Vector3.up * (state == ScreenState.Seated ? 1.20f : 1.63f);
            Vector3 offset = orbit * new Vector3(.43f, .26f, -3.15f);
            float distance = offset.magnitude;
            Vector3 direction = offset / distance;
            if (Physics.SphereCast(eye, .23f, direction, out RaycastHit obstruction, distance,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                distance = Mathf.Max(0, obstruction.distance - .07f);

            view.transform.SetPositionAndRotation(eye + direction * distance, orbit);
            if (visitorRenderers == null) return;
            foreach (Renderer part in visitorRenderers)
                part.forceRenderingOff = distance < .82f;
        }

        private void ReachForStation(Vector3 position)
        {
            if (visitor == null) return;
            Vector3 direction = position - player.transform.position;
            direction.y = 0;
            if (direction.sqrMagnitude > .01f) visitor.transform.rotation = Quaternion.LookRotation(direction);
            visitor.Reach();
        }
    }
}
