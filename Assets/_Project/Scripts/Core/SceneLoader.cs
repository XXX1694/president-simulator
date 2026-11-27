using UnityEngine;
using UnityEngine.SceneManagement;

namespace PresidentSimulator.Core
{
    public static class SceneLoader
    {
        public static async Awaitable LoadAsync(string sceneName)
        {
            var operation = SceneManager.LoadSceneAsync(sceneName);
            while (operation is { isDone: false })
                await Awaitable.NextFrameAsync();
        }
    }
}
