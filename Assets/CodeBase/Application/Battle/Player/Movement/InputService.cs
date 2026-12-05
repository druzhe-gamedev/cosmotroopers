using System;
using UniRx;
using UnityEngine;

namespace CodeBase.Application.Battle.Player.Movement
{
    public class InputService
    {
        public IObservable<Vector2> MovementInput { get; } =
            Observable.EveryUpdate()
                      .Select(_ => Input.GetAxis("Horizontal") * Vector2.right + Input.GetAxis("Vertical") * Vector2.up)
                      .Where(vector2 => vector2 != Vector2.zero);
        public IObservable<Vector2> CameraRotation { get; } = 
            Observable.EveryUpdate()
                      .Select(_ => Input.GetAxis("Mouse X") * Vector2.right - Input.GetAxis("Mouse Y") * Vector2.up)
                      .Where(vector2 => vector2 != Vector2.zero);
        }
}