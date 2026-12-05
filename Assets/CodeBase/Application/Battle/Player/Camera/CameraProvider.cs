namespace CodeBase.Application.Battle.Player.Camera
{
    public class CameraProvider
    {
        public UnityEngine.Camera Camera { get; private set; }

        public CameraProvider(UnityEngine.Camera defaultCamera) => Camera = defaultCamera;
    }
}