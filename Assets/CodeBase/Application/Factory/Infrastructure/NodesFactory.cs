using CodeBase.Application.Factory.Config;
using CodeBase.Application.Factory.View;
using CodeBase.Application.Grid.Interaction;
using CodeBase.Core.Factory;
using CodeBase.Core.Factory.Grid;
using CodeBase.Core.Mathematics;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using Vector2Int = CodeBase.Core.Mathematics.Vector2Int;

namespace CodeBase.Application.Factory.Infrastructure
{
    public class NodesFactory
    {
        [Inject] private IObjectResolver _objectResolver;
        
        public bool TryInstantiateNode(ValidNodePositioning nodePositioning, FactoryNodeAsset nodeAsset, NodeRotation nodeRotation, GridMap gridMap)
        {
            FactoryNode node = nodeAsset.CreateNode(gridMap, nodePositioning.NodePositioning);
            if (!gridMap.TryAddNode(node))
                return false;
            
            FactoryNodeView factoryNodeView = _objectResolver.Instantiate(nodeAsset.FactoryNodeView);
            Vector2Int position = nodePositioning.NodePositioning.Position;
            factoryNodeView.transform.position = new Vector3(position.X, nodePositioning.Y, position.Y);
            
            Vector2Int lookVector = nodeRotation.ToVector();
            Vector3 forward = Vector3.right * lookVector.X + Vector3.forward * lookVector.Y;
            factoryNodeView.transform.forward = forward;
            
            factoryNodeView.Setup(node);
            return true;
        }
    }
}