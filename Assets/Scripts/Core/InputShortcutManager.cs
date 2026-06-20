using UnityEngine;

namespace DumbassBenkyou
{
    public sealed class InputShortcutManager : MonoBehaviour
    {
        private void Update()
        {
            var control = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
            if (Input.GetKeyDown(KeyCode.Space) && !UIManager.Instance.IsTyping) TimerManager.Instance.Toggle();
            if (Input.GetKeyDown(KeyCode.Escape)) UIManager.Instance.CloseTopOverlay();
            if (control && Input.GetKeyDown(KeyCode.F)) ResolutionManager.Instance.ToggleFullscreen();
            if (control && Input.GetKeyDown(KeyCode.T)) UIManager.Instance.OpenTasks();
            if (control && Input.GetKeyDown(KeyCode.S)) UIManager.Instance.OpenSettings();
            if (control && Input.GetKeyDown(KeyCode.C)) UIManager.Instance.OpenCustomization();
            if (control && Input.GetKeyDown(KeyCode.Q)) AppManager.Instance.RequestQuit();
        }
    }
}
