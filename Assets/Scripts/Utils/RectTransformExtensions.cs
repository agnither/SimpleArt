using UnityEngine;

namespace Utils
{
    public static class RectTransformExtensions
    {
        private static Vector3[] _corners = new Vector3[4];
        
        public static Rect GetWorldRect(this RectTransform rectTransform)
        {
            rectTransform.GetWorldCorners(_corners);

            float minX = Mathf.Min(_corners[0].x, _corners[1].x, _corners[2].x, _corners[3].x);
            float minY = Mathf.Min(_corners[0].y, _corners[1].y, _corners[2].y, _corners[3].y);
            float maxX = Mathf.Max(_corners[0].x, _corners[1].x, _corners[2].x, _corners[3].x);
            float maxY = Mathf.Max(_corners[0].y, _corners[1].y, _corners[2].y, _corners[3].y);

            Vector2 position = new Vector2(minX, minY);
            Vector2 size = new Vector2(maxX - minX, maxY - minY);
        
            return new Rect(position, size);
        }
    }
}