using UnityEngine;
using TMPro;

[ExecuteAlways]
public class CurvedText : MonoBehaviour
{
    public AnimationCurve vertexCurve = new AnimationCurve(
        new Keyframe(0, 0),
        new Keyframe(0.5f, 1f),
        new Keyframe(1, 0)
    );
    public float curveScale = 15f;

    private TMP_Text textComponent;

    void Update()
    {
        if (textComponent == null) textComponent = GetComponent<TMP_Text>();
        if (textComponent == null) return;

        textComponent.ForceMeshUpdate();
        TMP_TextInfo textInfo = textComponent.textInfo;
        int characterCount = textInfo.characterCount;
        if (characterCount == 0) return;

        float boundsMinX = textComponent.bounds.min.x;
        float boundsMaxX = textComponent.bounds.max.x;
        if (Mathf.Approximately(boundsMaxX, boundsMinX)) return;

        for (int i = 0; i < characterCount; i++)
        {
            if (!textInfo.characterInfo[i].isVisible) continue;

            int vertexIndex = textInfo.characterInfo[i].vertexIndex;
            int materialIndex = textInfo.characterInfo[i].materialReferenceIndex;
            Vector3[] vertices = textInfo.meshInfo[materialIndex].vertices;

            Vector3 offset = new Vector2(
                (vertices[vertexIndex + 0].x + vertices[vertexIndex + 2].x) / 2,
                textInfo.characterInfo[i].baseLine
            );

            for (int j = 0; j < 4; j++)
                vertices[vertexIndex + j] -= offset;

            float x0 = (offset.x - boundsMinX) / (boundsMaxX - boundsMinX);
            float x1 = x0 + 0.0001f;
            float y0 = vertexCurve.Evaluate(x0) * curveScale;
            float y1 = vertexCurve.Evaluate(x1) * curveScale;

            Vector3 horizontal = new Vector3(1, 0, 0);
            Vector3 tangent = new Vector3(x1 * (boundsMaxX - boundsMinX) + boundsMinX, y1) -
                              new Vector3(offset.x, y0);

            float angle = Vector3.SignedAngle(horizontal, tangent, Vector3.forward);
            Matrix4x4 matrix = Matrix4x4.TRS(new Vector3(0, y0, 0), Quaternion.Euler(0, 0, angle), Vector3.one);

            for (int j = 0; j < 4; j++)
                vertices[vertexIndex + j] = matrix.MultiplyPoint3x4(vertices[vertexIndex + j]) + offset;
        }

        textComponent.UpdateVertexData();
    }
}
