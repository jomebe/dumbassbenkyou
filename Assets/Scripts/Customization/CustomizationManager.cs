using System;
using UnityEngine;

namespace DumbassBenkyou
{
    public sealed class CustomizationManager : MonoBehaviour
    {
        public static CustomizationManager Instance { get; private set; }
        public event Action Changed;
        public CustomizationData Data => SaveManager.Instance.Data.customization;
        private void Awake() => Instance = this;

        public bool IsUnlocked(string item) => SaveManager.Instance.Data.unlockedItems.Contains(item) || SaveManager.Instance.Data.level >= RequiredLevel(item);

        public bool TryApply(string category, string value)
        {
            if (!IsUnlocked(value))
            {
                NotificationManager.Instance.Show("Still locked", UnlockText(value));
                return false;
            }
            switch (category)
            {
                case "Lighting": Data.lighting = value; break;
                case "Position": Data.characterPosition = value; break;
                case "Theme": Data.uiTheme = value; break;
                case "Particles": Data.particles = value; break;
                case "Companion Outfit": Data.companionOutfit = value; break;
                case "Companion Hair": Data.companionHair = value; break;
                default: return false;
            }
            ApplyCurrent(); SaveManager.Instance.Save(); Changed?.Invoke(); return true;
        }

        public void ApplyCurrent()
        {
            if (ProceduralRoomBuilder.Instance == null || !ProceduralRoomBuilder.Instance.IsBuilt) return;
            ProceduralRoomBuilder.Instance.SetLighting(Data.lighting);
            ProceduralRoomBuilder.Instance.SetCharacterPosition(Data.characterPosition);
            ProceduralRoomBuilder.Instance.SetParticles(Data.particles);
            UIManager.Instance?.ApplyTheme(Data.uiTheme);
            ProceduralRoomBuilder.Instance.Companion?.ApplyOutfitsAndHair();
        }

        public string UnlockText(string item)
        {
            return $"Reach level {RequiredLevel(item)} to unlock {item}.";
        }

        public int RequiredLevel(string item) => item switch { "Night" => 2, "Rainy" => 3, "Window" => 4, "Soft Blue" => 5, "Rain" => 6, "Morning" => 7, "Chair/Sofa" => 8, "Stars" => 9, "Soft Green" => 10, _ => 1 };
    }
}
