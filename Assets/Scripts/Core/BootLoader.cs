using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DumbassBenkyou
{
    public sealed class BootLoader : MonoBehaviour
    {
        private IEnumerator Start()
        {
            yield return null;
            yield return SceneManager.LoadSceneAsync("Main Room");
        }
    }
}

