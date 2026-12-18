using UnityEngine;
using UnityEngine.SceneManagement;

namespace PresidentSimulator.Core
{
    public static class SceneLoader
    {
        public static bool ArrivedSeamlessly { get; private set; }

        public static async Awaitable LoadAsync(string sceneName)
        {
            ArrivedSeamlessly = false;
            var operation = SceneManager.LoadSceneAsync(sceneName);
            while (operation is { isDone: false })
                await Awaitable.NextFrameAsync();
        }

        public static AsyncOperation Prepare(string sceneName)
        {
            var operation = SceneManager.LoadSceneAsync(sceneName);
            if (operation != null)
                operation.allowSceneActivation = false;
            return operation;
        }

        public static async Awaitable ActivateAsync(AsyncOperation operation)
        {
            if (operation == null)
                return;

            ArrivedSeamlessly = true;
            operation.allowSceneActivation = true;
            while (!operation.isDone)
                await Awaitable.NextFrameAsync();
        }
    }
}
