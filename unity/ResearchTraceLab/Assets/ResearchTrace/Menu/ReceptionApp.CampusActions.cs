using System.Collections;
using System.Linq;
using UnityEngine;

namespace ResearchTrace.Foundation
{
    public sealed partial class ReceptionApp
    {
        private CampusAction nearbyCampusAction;
        private bool changingSeat;
        private Vector3 seatExit;
        private string equipmentStatus;

        private CampusAction FindCampusAction()
        {
            CampusAction nearest = null;
            Vector3 eye = player.transform.position + Vector3.up * 1.63f;
            float distance = StationReach * StationReach;
            foreach (CampusAction candidate in environment.CampusActions)
            {
                Vector3 offset = candidate.Target - eye;
                if (offset.sqrMagnitude >= distance || Vector3.Dot(view.transform.forward, offset.normalized) < .86f ||
                    Physics.Linecast(eye, candidate.Target, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                    continue;
                nearest = candidate;
                distance = offset.sqrMagnitude;
            }
            return nearest;
        }

        private bool TryCampusAction()
        {
            if (visitor == null) return false;
            CampusAction action = FindCampusAction();
            if (action == null) return false;
            if (action.IsSeat) SitAt(action);
            else StartCoroutine(DrinkAt(action));
            return true;
        }

        private void SitAt(CampusAction action)
        {
            seatExit = player.transform.position;
            player.enabled = false;
            player.transform.position = action.Seat;
            visitor.transform.rotation = Quaternion.Euler(0, action.SeatHeading, 0);
            visitor.PlayAction("Sit", "Seated");
            SetState(ScreenState.Seated);
            PositionVisitorCamera();
        }

        private IEnumerator StandUp()
        {
            changingSeat = true;
            yield return new WaitForSeconds(visitor.PlayAction("Stand", "Idle"));
            player.transform.position = seatExit;
            player.enabled = true;
            changingSeat = false;
            SetState(ScreenState.Walking);
            PositionVisitorCamera();
        }

        private IEnumerator DrinkAt(CampusAction action)
        {
            SetState(ScreenState.UsingEquipment);
            equipmentStatus = "Filling a cup";
            Vector3 approach = new(action.Target.x, player.transform.position.y, action.Target.z - .66f);
            player.Move(approach - player.transform.position);
            PositionVisitorCamera();
            ReachForStation(action.Target);
            Vector3 cupPosition = action.Cup.transform.position;
            Quaternion cupRotation = action.Cup.transform.rotation;
            action.Cup.SetActive(true);
            float tapTime = action.Cooler.PlayAction("PressTap");
            yield return new WaitForSeconds(tapTime * .24f);
            action.Stream.SetActive(true);
            yield return new WaitForSeconds(tapTime * .50f);
            action.Stream.SetActive(false);
            yield return new WaitForSeconds(tapTime * .26f);

            equipmentStatus = "Drinking water";
            Transform hand = visitor.GetComponentsInChildren<Transform>().FirstOrDefault(part => part.name == "Hand.R");
            float duration = visitor.PlayAction("Drink", "Idle");
            for (float elapsed = 0; elapsed < duration; elapsed += Time.deltaTime)
            {
                if (hand != null)
                {
                    float tilt = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.1f, .65f, elapsed))
                        * (1f - Mathf.InverseLerp(1.2f, 1.9f, elapsed));
                    action.Cup.transform.position = hand.position + Vector3.up * Mathf.Lerp(-.025f, .015f, tilt);
                    action.Cup.transform.rotation = Quaternion.AngleAxis(40f * tilt, visitor.transform.right);
                }
                yield return null;
            }
            action.Cup.SetActive(false);
            action.Cup.transform.SetPositionAndRotation(cupPosition, cupRotation);
            equipmentStatus = null;
            SetState(ScreenState.Walking);
            PositionVisitorCamera();
        }

        private bool UpdateCampusAction()
        {
            if (state is not ScreenState.Seated and not ScreenState.UsingEquipment) return false;
            if (state == ScreenState.Seated && !changingSeat &&
                (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(0)))
                StartCoroutine(StandUp());
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                yaw += Input.GetAxisRaw("Mouse X") * 2.2f;
                pitch = Mathf.Clamp(pitch - Input.GetAxisRaw("Mouse Y") * 2.2f, -55, 65);
                PositionVisitorCamera();
            }
            return true;
        }

        private void DrawCampusPrompt(float width, float height)
        {
            string title = state == ScreenState.Seated ? "Seated" : equipmentStatus ?? nearbyCampusAction?.Title;
            if (title == null) return;
            string instruction = state == ScreenState.Seated
                ? changingSeat ? "Standing up" : "E or left-click to stand"
                : nearbyCampusAction?.Instruction;
            var panel = new Rect((width - 440) / 2, height - 109, 440, 68);
            DrawPanel(panel, new Color(.03f, .09f, .07f, .95f));
            GUI.Label(new Rect(panel.x + 17, panel.y + 8, 406, 24), title, text);
            if (instruction != null)
                GUI.Label(new Rect(panel.x + 17, panel.y + 34, 406, 24), instruction, text);
        }
    }
}
