using UnityEngine;

namespace Tideshift.Gameplay
{
    [ExecuteAlways, DefaultExecutionOrder(1115)]
    public sealed class ReceivingBasinArt : MonoBehaviour
    {
        [SerializeField] BoxCollider2D waterVolume, westStep, floor, eastWall;
        [SerializeField] MeshFilter fill, surface;
        [SerializeField] Color shallow = new Color(.23f,.64f,.58f,.10f);
        [SerializeField] Color deep = new Color(.085f,.41f,.34f,.48f);
        [SerializeField] Color surfaceColor = new Color(.66f,.92f,.85f,.66f);
        [SerializeField, Min(.002f)] float highlightThickness = .022f;

        static readonly float[] ShoulderColumns = {0, .025f, .06f, .125f, .22f, .36f, .53f, .73f, 1};
        const int DepthRows = 9;
        const int Columns = 11;

        Mesh fillMesh, surfaceMesh;
        Vector3[] fillPositions, surfacePositions;
        Color[] fillColors, surfaceColors;
        Vector4 level;
        float crestY, shoreRun;
        bool dirty = true;

        public float SurfaceAt(float x)
        {
            if (shoreRun <= .0001f) return level.w;
            float t = Mathf.Clamp01((x-level.x)/shoreRun);
            return Mathf.Lerp(crestY,level.w,Mathf.Sqrt(t*(2-t)));
        }

        public float ShoreJoinX => level.x + shoreRun;

        void OnValidate() => dirty = true;

        void LateUpdate()
        {
            if (!waterVolume || !westStep || !floor || !eastWall || !fill || !surface) return;
            Bounds wet = waterVolume.bounds;
            var next = new Vector4(Mathf.Max(wet.min.x,westStep.bounds.max.x),
                Mathf.Min(wet.max.x,eastWall.bounds.min.x),Mathf.Max(wet.min.y,floor.bounds.max.y),wet.max.y);
            float crest = next.w;
            if (!dirty && next == level && Mathf.Approximately(crest,crestY)) return;
            dirty = false;
            level = next;
            crestY = crest;
            if (level.y <= level.x || level.w <= level.z) return;

            EnsureMeshes();
            // The straight part is exactly the gameplay water level. Only the
            // open upper corner bends down to the surveyed spill lip.
            float fall = level.w - crestY;
            shoreRun = Mathf.Min(1.55f,fall*.87f);
            for (int col = 0; col < Columns; col++)
            {
                float x = col < ShoulderColumns.Length
                    ? level.x+shoreRun*ShoulderColumns[col]
                    : col == Columns-2 ? level.y-.36f : level.y;
                float top = SurfaceAt(x);
                for (int row = 0; row < DepthRows; row++)
                {
                    float t = row/(DepthRows-1f);
                    float y = Mathf.Lerp(level.z,top,t);
                    int i = row*Columns+col;
                    fillPositions[i] = fill.transform.InverseTransformPoint(new Vector3(x,y,0));
                    float depth = Mathf.Clamp01((top-y)/3.25f);
                    fillColors[i] = Color.Lerp(shallow,deep,Mathf.SmoothStep(0,1,depth));
                }
                Color rim = surfaceColor;
                if (col == 0 || col == Columns-1) rim.a = 0;
                else if (col == 1) rim.a *= .32f;
                else if (col == 2) rim.a *= .68f;
                surfaceColors[col] = surfaceColors[col+Columns] = rim;
                surfacePositions[col] = surface.transform.InverseTransformPoint(new Vector3(x,top-highlightThickness*.5f,0));
                surfacePositions[col+Columns] = surface.transform.InverseTransformPoint(new Vector3(x,top+highlightThickness*.5f,0));
            }
            Write(fillMesh,fillPositions,fillColors);
            Write(surfaceMesh,surfacePositions,surfaceColors);
        }

        void EnsureMeshes()
        {
            if (fillMesh) return;
            fillPositions = new Vector3[Columns*DepthRows];
            surfacePositions = new Vector3[Columns*2];
            fillColors = new Color[fillPositions.Length];
            surfaceColors = new Color[surfacePositions.Length];
            fillMesh = CreateMesh("Receiving basin / depth gradient",fillPositions,DepthRows);
            surfaceMesh = CreateMesh("Receiving basin / single waterline",surfacePositions,2);
            fill.sharedMesh = fillMesh;
            surface.sharedMesh = surfaceMesh;
        }

        static Mesh CreateMesh(string label, Vector3[] points, int rows)
        {
            var mesh = new Mesh {name=label, hideFlags=HideFlags.DontSave};
            mesh.MarkDynamic();
            mesh.vertices = points;
            var uv = new Vector2[points.Length];
            for (int i = 0; i < uv.Length; i++) uv[i] = Vector2.one*.5f;
            mesh.uv = uv;
            var indices = new int[(rows-1)*(Columns-1)*6];
            int edge = 0;
            for (int row = 0; row < rows-1; row++)
                for (int col = 0; col < Columns-1; col++)
                {
                    int low = row*Columns+col;
                    indices[edge++] = low;
                    indices[edge++] = low+Columns;
                    indices[edge++] = low+1;
                    indices[edge++] = low+1;
                    indices[edge++] = low+Columns;
                    indices[edge++] = low+Columns+1;
                }
            mesh.triangles = indices;
            return mesh;
        }

        static void Write(Mesh mesh, Vector3[] points, Color[] colors)
        {
            mesh.vertices = points;
            mesh.colors = colors;
            mesh.RecalculateBounds();
        }

        void OnDisable()
        {
            Release(ref fillMesh);
            Release(ref surfaceMesh);
            dirty = true;
        }

        void Release(ref Mesh mesh)
        {
            if (!mesh) return;
            if (Application.IsPlaying(gameObject)) Destroy(mesh);
            else DestroyImmediate(mesh);
            mesh = null;
        }
    }
}
