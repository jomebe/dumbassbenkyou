using System;
using System.Linq;
using UnityEngine;

namespace DumbassBenkyou
{
    public sealed class TaskManager : MonoBehaviour
    {
        public static TaskManager Instance { get; private set; }
        public event Action Changed;
        public int OpenCount => SaveManager.Instance.Data.tasks.Count(task => !task.completed);

        private void Awake() => Instance = this;

        public void Add(string title, string priority)
        {
            title = title?.Trim();
            if (string.IsNullOrEmpty(title)) return;
            SaveManager.Instance.Data.tasks.Add(new TaskData
            {
                title = title,
                priority = priority,
                createdDate = DateTime.Now.ToString("yyyy-MM-dd")
            });
            Persist();
        }

        public void Edit(string id, string title, string priority)
        {
            var task = Find(id);
            if (task == null || string.IsNullOrWhiteSpace(title)) return;
            task.title = title.Trim(); task.priority = priority;
            Persist();
        }

        public void ToggleComplete(string id)
        {
            var task = Find(id);
            if (task == null) return;
            task.completed = !task.completed;
            if (task.completed)
            {
                ProgressionManager.Instance.CompleteTask();
                DialogueManager.Instance.Say("TaskCompleted");
            }
            Persist();
        }

        public void Delete(string id)
        {
            SaveManager.Instance.Data.tasks.RemoveAll(task => task.id == id);
            Persist();
        }

        private TaskData Find(string id) => SaveManager.Instance.Data.tasks.FirstOrDefault(task => task.id == id);
        private void Persist() { SaveManager.Instance.Save(); Changed?.Invoke(); }
    }
}

