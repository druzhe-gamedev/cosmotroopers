using CodeBase.Application.Battle.Player.Camera;
using CodeBase.Core.Factory.Grid;
using CodeBase.Infrastructure;
using UniRx;
using UnityEngine;
using VContainer;

namespace CodeBase.Application.Grid.Interaction
{
    public class Selection
    {
        public Vector2Int StartPosition { get; set; }
        public Vector2Int EndPosition { get; set; }
    }
    
    public class NodesSelectionDelete : MonoBehaviour
    {
        [SerializeField] private int _selectionLength;
        [SerializeField] private GameObject _selectionArea;
        [Inject] private GridMap _gridMap;
        [Inject] private CameraProvider _cameraProvider;
        private Option<Selection> _selection = Option<Selection>.None();
        
        private void Start()
        {
            _selectionArea.SetActive(false);
            Observable.EveryUpdate().Where(_ => Input.GetMouseButton(1) && !_selection.IsNone)
                      .Subscribe();
        }

        private void UpdateSelection()
        {
            if (!InteractionHelper.CheckRaycastFromMousePositionNonUi(_cameraProvider.Camera, out RaycastHit hit))
                return;

            _selectionArea.SetActive(true);
            _selection = Option<Selection>.From(
                new Selection
                {
                    StartPosition = GridHelper.ToGridPosition(hit.point)
                }
            );
        }

        private void Update()
        {
            if (Input.GetMouseButtonUp(1))
            {
                if (!InteractionHelper.CheckRaycastFromMousePositionNonUi(_cameraProvider.Camera, out RaycastHit hit))
                    return;

                Vector2Int pointerPos = GridHelper.ToGridPosition(hit.point);
                
                if(!_selection.IsNone)
                {
                    if(_selection.Value.StartPosition == pointerPos && !_gridMap.FactoryNodes.TryGetValue(pointerPos, out _))
                    _selection = Option<Selection>.None();
                    _selectionArea.SetActive(false);
                    return;
                }
                
                _selection.Value.EndPosition = pointerPos;
            }

            if (Input.GetMouseButtonDown(1))
            {
                if (!InteractionHelper.CheckRaycastFromMousePositionNonUi(_cameraProvider.Camera, out RaycastHit hit))
                    return;

                _selectionArea.SetActive(true);
                _selection = Option<Selection>.From(
                    new Selection
                    {
                        StartPosition = GridHelper.ToGridPosition(hit.point)
                    }
                );
            }
        }
    }
}