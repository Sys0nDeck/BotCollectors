using UnityEngine;

public static class TransformExtention
{
    public static void PlaceOnSurface(
        this Transform transform,
        Vector3 position,
        float maxDistance = 50f)
    {
        float offset = 5f;
        Ray ray = new Ray(position + Vector3.up * offset, Vector3.down);
        var hits = Physics.RaycastAll(ray, maxDistance);

        foreach ( var hit in hits)
        {
            if (hit.transform.TryGetComponent<Ground>(out _))
            {
                Vector3 placePosition;

                if (transform.TryGetComponent(out Collider collider))
                {
                    float minY = collider.bounds.min.y;
                    placePosition = new Vector3(hit.point.x, hit.point.y - minY, hit.point.z);
                }
                else
                {
                    placePosition = position;
                }

                transform.position = placePosition;
            }
        }
    }
}