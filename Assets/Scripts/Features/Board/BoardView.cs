using Core.Configs;
using UnityEngine;

namespace Features.Board
{
    [RequireComponent(typeof(MeshRenderer), typeof(MeshFilter))]
    public class BoardView : MonoBehaviour
    {
        private static readonly int Color1 = Shader.PropertyToID("_Color1");
        private static readonly int Color2 = Shader.PropertyToID("_Color2");
        private static readonly int CellSize = Shader.PropertyToID("_CellSize");

        private MaterialPropertyBlock _propertyBlock;
        private CrazyPawnSettings _settings;
        private MeshRenderer _meshRenderer;
        private MeshFilter _meshFilter;

        private void Awake()
        {
            _meshRenderer = GetComponent<MeshRenderer>();
            _meshFilter = GetComponent<MeshFilter>();
            _propertyBlock = new MaterialPropertyBlock();
        }

        public void Initialize(CrazyPawnSettings settings)
        {
            _settings = settings;

            GenerateMesh();
            SetupMaterial();
        }

        private void GenerateMesh()
        {
            var size = _settings.CheckerboardSize;
            const float cellSize = 1.5f;
            var boardLength = size * cellSize;

            var mesh = new Mesh();

            var vertices = new Vector3[]
            {
                new(-boardLength / 2f, 0f, -boardLength / 2f),
                new(boardLength / 2f, 0f, -boardLength / 2f),
                new(-boardLength / 2f, 0f, boardLength / 2f),
                new(boardLength / 2f, 0f, boardLength / 2f)
            };

            var triangles = new[]
            {
                0, 2, 1,
                2, 3, 1
            };

            var uv = new Vector2[]
            {
                new(0, 0),
                new(size, 0),
                new(0, size),
                new(size, size)
            };

            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.uv = uv;
            mesh.RecalculateNormals();

            _meshFilter.mesh = mesh;
        }

        private void SetupMaterial()
        {
            var shader = Shader.Find("Custom/Checkerboard");
            if (shader == null)
            {
                Debug.LogError("Shader 'Custom/Checkerboard' not found. Please add it to the project.");
                return;
            }

            var material = _meshRenderer.sharedMaterial;
            if (material == null || material.shader != shader)
            {
                material = new Material(shader);
                _meshRenderer.sharedMaterial = material;
            }

            _propertyBlock.SetColor(Color1, _settings.BlackCellColor);
            _propertyBlock.SetColor(Color2, _settings.WhiteCellColor);
            _propertyBlock.SetFloat(CellSize, 1.5f);
            _meshRenderer.SetPropertyBlock(_propertyBlock);
        }
    }
}