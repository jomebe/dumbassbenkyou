using System;
using UnityEngine;

namespace DumbassBenkyou
{
    public sealed class NotificationManager : MonoBehaviour
    {
        public static NotificationManager Instance { get; private set; }
        public event Action<string, string> NotificationRaised;
        private void Awake() => Instance = this;
        public void Show(string title, string message) => NotificationRaised?.Invoke(title, message);
    }
}
