using UnityEngine;
using UnityEngine.SceneManagement;

namespace Khelvo.App
{
    /// <summary>First code that runs: sets the frame rate, then opens Home.</summary>
    public sealed class BootLoader : MonoBehaviour
    {
        private const int TargetFrameRate = 60;
        private const string HomeSceneName = "Home";

        private void Start()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = TargetFrameRate;
            SceneManager.LoadScene(HomeSceneName);
        }
    }
}
