using UnityEngine;

namespace PresidentSimulator.UI
{
    public sealed class PanelBackdrop : MonoBehaviour
    {
        private const int DepthBits = 16;
        private static readonly int BackdropId = Shader.PropertyToID("_PanelBackdrop");
        private static readonly int EnabledId = Shader.PropertyToID("_PanelBackdropOn");

        [SerializeField] private Camera _source;
        [SerializeField] private Camera _capture;
        [SerializeField, Range(1, 8)] private int _downscale = 4;

        private RenderTexture _texture;

        private void OnEnable() => Rebuild();

        private void OnDisable()
        {
            Shader.SetGlobalFloat(EnabledId, 0f);
            _capture.targetTexture = null;
            Release();
        }

        private void LateUpdate()
        {
            if (_texture == null || _texture.width != Width || _texture.height != Height)
                Rebuild();

            _capture.fieldOfView = _source.fieldOfView;
            _capture.nearClipPlane = _source.nearClipPlane;
            _capture.farClipPlane = _source.farClipPlane;
        }

        private int Width => Mathf.Max(1, Screen.width / _downscale);

        private int Height => Mathf.Max(1, Screen.height / _downscale);

        private void Rebuild()
        {
            _capture.targetTexture = null;
            Release();
            _texture = new RenderTexture(Width, Height, DepthBits)
            {
                name = nameof(PanelBackdrop),
                filterMode = FilterMode.Trilinear,
                useMipMap = true,
                autoGenerateMips = true,
                wrapMode = TextureWrapMode.Clamp
            };
            _capture.targetTexture = _texture;
            Shader.SetGlobalTexture(BackdropId, _texture);
            Shader.SetGlobalFloat(EnabledId, 1f);
        }

        private void Release()
        {
            if (_texture == null)
                return;

            _texture.Release();
            Destroy(_texture);
            _texture = null;
        }
    }
}
