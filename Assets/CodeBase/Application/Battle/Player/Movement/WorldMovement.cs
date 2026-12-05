using CodeBase.Application.Battle.Player.Camera;
using UniRx;
using UnityEngine;
using VContainer;

namespace CodeBase.Application.Battle.Player.Movement
{
    public class WorldMovement : MonoBehaviour
    {
        [Inject] private InputService _inputService;
        [Inject] private CameraProvider _cameraProvider;
        [SerializeField] private float _speed;
        [SerializeField] private Vector2 _rotationSpeed;
        [SerializeField] private Vector2 _rotationMultiplier;
        private Vector2 _lookRotation;

        private void Start()
        {
            _inputService.MovementInput
                         .Select(vector => vector.x * transform.right + vector.y * transform.forward)
                         .Subscribe(SetMovement)
                         .AddTo(this);

            _inputService.CameraRotation
                         .Select(vector => vector.x * Vector2.right - vector.y * Vector2.up)
                         .Select(vector => _lookRotation += vector * _rotationMultiplier)
                         .Subscribe(SetRotation)
                         .AddTo(this);
        }

        private void SetMovement(Vector3 vector) =>
            transform.position = Vector3.MoveTowards(
                transform.position,
                vector,
                _speed * Time.deltaTime
            );
        
        private void SetRotation(Vector2 look)
        {
            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                Quaternion.Euler(Vector3.right * look.x),
                _rotationSpeed.x * Time.deltaTime
            );

            Quaternion cameraPos = _cameraProvider.Camera.transform.localRotation;
            _cameraProvider.Camera.transform.localRotation = Quaternion.Lerp(
                cameraPos,
                Quaternion.Euler(Vector3.up * look.y),
                _rotationSpeed.y * Time.deltaTime
            );
        }
    }
}