using Core.View;
using UnityEngine;

namespace Features.Connection
{
    [RequireComponent(typeof(LineRenderer))]
    [RequireComponent(typeof(BoxCollider))]
    public class ConnectionView : BaseView
    {
        private LineRenderer _lineRenderer;
        private BoxCollider _collider;

        private Vector3 _fromPos;
        private Vector3 _toPos;

        private void Awake()
        {
            _lineRenderer = GetComponent<LineRenderer>();
            _collider = GetComponent<BoxCollider>();
        }

        public void UpdateFromPosition(Vector3 pos)
        {
            _fromPos = pos;
            UpdateLine();
        }

        public void UpdateToPosition(Vector3 pos)
        {
            _toPos = pos;
            UpdateLine();
        }

        private void UpdateLine()
        {
            _lineRenderer.positionCount = 2;
            _lineRenderer.SetPosition(0, _fromPos);
            _lineRenderer.SetPosition(1, _toPos);

            UpdateCollider();
        }

        private void UpdateCollider()
        {
            var midPoint = (_fromPos + _toPos) / 2f;
            transform.position = midPoint;

            var direction = _toPos - _fromPos;
            var length = direction.magnitude;

            _collider.size = new Vector3(0.1f, 0.1f, length);
            _collider.center = Vector3.zero;

            transform.rotation = Quaternion.LookRotation(direction);
        }
    }
}