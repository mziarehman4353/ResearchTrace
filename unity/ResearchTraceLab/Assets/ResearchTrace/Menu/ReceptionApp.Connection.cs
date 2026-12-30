using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace ResearchTrace.Foundation
{
    public sealed partial class ReceptionApp
    {
        private string exhibitUrl = InstituteUrl + "/api/v1/exhibits/jakarta";
        private string exhibitToken = "";
        private string connectionMessage = "For a private study, replace the sample URL with the exhibit URL from your dashboard and paste the matching token.";
        private UnityWebRequest connectionRequest;

        private void DrawConnectionPanel(float height)
        {
            var panel = new Rect(28, 105, 545, height - 132);
            DrawPanel(panel, new Color(.035f, .11f, .085f, .98f));
            float x = panel.x + 24;
            float y = panel.y + 20;
            GUI.Label(new Rect(x, y, 495, 42), "Study connection", researchHeading);
            GUI.Label(new Rect(x, y + 47, 495, 29), $"{AirQualityStudy.SourceLabel} · Revision {AirQualityStudy.Revision}", text);
            GUI.Label(new Rect(x, y + 91, 495, 26), "Exhibit URL", text);
            exhibitUrl = GUI.TextField(new Rect(x, y + 121, 390, 35), exhibitUrl, 1024);
            if (DrawButton(new Rect(x + 400, y + 121, 95, 35), "Paste", secondary))
            {
                GUI.FocusControl(null);
                exhibitUrl = GUIUtility.systemCopyBuffer.Trim();
            }
            GUI.Label(new Rect(x, y + 172, 495, 26), "Read-only token for private projects", text);
            exhibitToken = GUI.PasswordField(new Rect(x, y + 203, 390, 35), exhibitToken, '•', 128);
            if (DrawButton(new Rect(x + 400, y + 203, 95, 35), "Paste", secondary))
            {
                GUI.FocusControl(null);
                exhibitToken = GUIUtility.systemCopyBuffer.Trim();
            }
            GUI.Label(new Rect(x, y + 258, 495, 91), connectionMessage, text);

            bool enabled = GUI.enabled;
            GUI.enabled = enabled && connectionRequest == null;
            if (DrawButton(new Rect(x, y + 358, 171, 43), "Refresh exhibit", primary))
                StartCoroutine(RefreshStudy(exhibitUrl, exhibitToken));
            if (DrawButton(new Rect(x + 185, y + 358, 200, 43), "Use offline study", secondary))
            {
                exhibitUrl = InstituteUrl + "/api/v1/exhibits/jakarta";
                exhibitToken = "";
                AirQualityStudy.UseBundled();
                connectionMessage = "Bundled Jakarta study restored.";
            }
            GUI.enabled = enabled;
            if (DrawButton(new Rect(x, panel.yMax - 60, 226, 42), "Back to directory", secondary))
                SetState(ScreenState.Navigation);
        }

        private static bool TryPlatformAddress(string address, out Uri uri) =>
            Uri.TryCreate(address.Trim(), UriKind.Absolute, out uri) &&
            string.IsNullOrEmpty(uri.UserInfo) &&
            (uri.Scheme == Uri.UriSchemeHttps || (uri.Scheme == Uri.UriSchemeHttp && uri.IsLoopback));

        private IEnumerator RefreshStudy(string address, string token)
        {
            if (!TryPlatformAddress(address, out Uri uri))
            {
                connectionMessage = "Use an HTTPS exhibit URL or a local HTTP URL.";
                yield break;
            }

            const string projectPath = "/api/v1/exhibits/projects/";
            bool project = uri.AbsolutePath.StartsWith(projectPath, StringComparison.Ordinal);
            if (project && !Guid.TryParseExact(uri.AbsolutePath.Substring(projectPath.Length), "D", out _))
            {
                connectionMessage = "Paste the complete exhibit URL from the research dashboard.";
                yield break;
            }
            if (project && (token.Trim().Length != 64 || !string.IsNullOrEmpty(uri.Query) || !string.IsNullOrEmpty(uri.Fragment)))
            {
                connectionMessage = "Paste the project URL and its 64-character token into separate fields.";
                yield break;
            }
            if (project && !uri.IsLoopback && uri.GetLeftPart(UriPartial.Authority) != InstituteUrl)
            {
                connectionMessage = "Use the project link from " + InstituteUrl + ".";
                yield break;
            }

            AirQualityStudy.UseBundled();
            connectionMessage = "Loading the exhibit from Laravel…";
            using var request = UnityWebRequest.Get(uri);
            connectionRequest = request;
            request.timeout = 25;
            request.redirectLimit = 0;
            request.SetRequestHeader("Accept", "application/json");
            if (project) request.SetRequestHeader("Authorization", $"Bearer {token.Trim()}");
            yield return request.SendWebRequest();
            connectionRequest = null;

            if (request.result != UnityWebRequest.Result.Success)
            {
                connectionMessage = request.responseCode is 401 or 404
                    ? "Exhibit access was denied. Check the URL or generate a new token. Showing the offline study."
                    : "Laravel could not be reached. Showing the offline study.";
                yield break;
            }
            try
            {
                AirQualityStudy.ApplyLive(request.downloadHandler.text);
                connectionMessage = $"Loaded revision {AirQualityStudy.Revision} at {DateTime.UtcNow:HH:mm:ss} UTC.";
            }
            catch (Exception error) when (error is ArgumentException or InvalidOperationException)
            {
                connectionMessage = "The server returned an unsupported exhibit. Showing the offline study.";
            }
        }
    }
}
