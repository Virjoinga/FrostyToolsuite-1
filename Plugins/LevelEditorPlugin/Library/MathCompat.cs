using System;
using System.Numerics;
using Frosty.Core.Extensions;
using Vortice.Mathematics;

namespace LevelEditorPlugin.Library
{
    public static class MathCompat
    {
        private const float ZeroTolerance = 1e-6f;

        public static Vector3 SafeNormalize(Vector3 v)
        {
            float length = v.Length();
            return length > ZeroTolerance ? v / length : v;
        }

        public static Vector4 SafeNormalize(Vector4 v)
        {
            float length = v.Length();
            return length > ZeroTolerance ? v / length : v;
        }

        public static BoundingBox BoundingBoxFromSphere(BoundingSphere sphere)
        {
            Vector3 radius = new Vector3(sphere.Radius);
            return new BoundingBox(sphere.Center - radius, sphere.Center + radius);
        }

        public static BoundingBox MergeBoundingBoxes(BoundingBox value1, BoundingBox value2)
        {
            return new BoundingBox(Vector3.Min(value1.Min, value2.Min), Vector3.Max(value1.Max, value2.Max));
        }

        public static Plane PlaneFromPointNormal(Vector3 point, Vector3 normal)
        {
            return new Plane(normal, -Vector3.Dot(normal, point));
        }

        public static bool RayIntersectsPlane(Ray ray, Plane plane, out Vector3 point)
        {
            float direction = Vector3.Dot(plane.Normal, ray.Direction);
            if (MathF.Abs(direction) < ZeroTolerance)
            {
                point = Vector3.Zero;
                return false;
            }

            float position = Vector3.Dot(plane.Normal, ray.Position);
            float distance = (-plane.D - position) / direction;
            if (distance < 0.0f)
            {
                point = Vector3.Zero;
                return false;
            }

            point = ray.Position + (ray.Direction * distance);
            return true;
        }

        public static bool RayIntersectsBox(Ray ray, BoundingBox box, out float distance)
        {
            float tMin = 0.0f;
            float tMax = float.MaxValue;

            for (int axis = 0; axis < 3; axis++)
            {
                float position = ray.Position[axis];
                float direction = ray.Direction[axis];
                float min = box.Min[axis];
                float max = box.Max[axis];

                if (MathF.Abs(direction) < ZeroTolerance)
                {
                    if (position < min || position > max)
                    {
                        distance = 0.0f;
                        return false;
                    }
                    continue;
                }

                float inverse = 1.0f / direction;
                float t1 = (min - position) * inverse;
                float t2 = (max - position) * inverse;
                if (t1 > t2)
                {
                    (t1, t2) = (t2, t1);
                }

                tMin = MathF.Max(tMin, t1);
                tMax = MathF.Min(tMax, t2);
                if (tMin > tMax)
                {
                    distance = 0.0f;
                    return false;
                }
            }

            distance = tMin;
            return true;
        }

        public static bool RayIntersectsBox(Ray ray, BoundingBox box)
        {
            return RayIntersectsBox(ray, box, out float _);
        }

        public static bool RayIntersectsBox(Ray ray, BoundingBox box, out Vector3 point)
        {
            if (!RayIntersectsBox(ray, box, out float distance))
            {
                point = Vector3.Zero;
                return false;
            }

            point = ray.Position + (ray.Direction * distance);
            return true;
        }

        public static Ray GetPickRay(int x, int y, float viewportX, float viewportY, float viewportWidth, float viewportHeight, float minDepth, float maxDepth, Matrix4x4 worldViewProjection)
        {
            Matrix4x4.Invert(worldViewProjection, out Matrix4x4 inverse);

            Vector3 Unproject(float z)
            {
                Vector3 v = new Vector3(
                    (((x - viewportX) / viewportWidth) * 2.0f) - 1.0f,
                    -((((y - viewportY) / viewportHeight) * 2.0f) - 1.0f),
                    (z - minDepth) / (maxDepth - minDepth));
                return Vector3.TransformCoordinate(v, inverse);
            }

            Vector3 nearPoint = Unproject(0.0f);
            Vector3 farPoint = Unproject(1.0f);
            Vector3 direction = SafeNormalize(farPoint - nearPoint);
            return new Ray(nearPoint, direction);
        }
    }

    public readonly struct CameraFrustum
    {
        private readonly Plane[] planes;

        public CameraFrustum(Matrix4x4 viewProjection)
        {
            Matrix4x4 m = viewProjection;
            planes = new[]
            {
                new Plane(m.M14 + m.M11, m.M24 + m.M21, m.M34 + m.M31, m.M44 + m.M41),
                new Plane(m.M14 - m.M11, m.M24 - m.M21, m.M34 - m.M31, m.M44 - m.M41),
                new Plane(m.M14 - m.M12, m.M24 - m.M22, m.M34 - m.M32, m.M44 - m.M42),
                new Plane(m.M14 + m.M12, m.M24 + m.M22, m.M34 + m.M32, m.M44 + m.M42),
                new Plane(m.M13, m.M23, m.M33, m.M43),
                new Plane(m.M14 - m.M13, m.M24 - m.M23, m.M34 - m.M33, m.M44 - m.M43),
            };

            for (int i = 0; i < planes.Length; i++)
            {
                planes[i] = Plane.Normalize(planes[i]);
            }
        }

        public static CameraFrustum FromCamera(Vector3 cameraPos, Vector3 lookDir, Vector3 upDir, float fov, float znear, float zfar, float aspect)
        {
            Matrix4x4 view = Matrix4x4.CreateLookAtLeftHanded(cameraPos, cameraPos + MathCompat.SafeNormalize(lookDir), MathCompat.SafeNormalize(upDir));
            Matrix4x4 projection = Matrix4x4.CreatePerspectiveFieldOfViewLeftHanded(fov, aspect, znear, zfar);
            return new CameraFrustum(view * projection);
        }

        public float GetWidthAtDepth(float depth)
        {
            float hAngle = (float)((Math.PI / 2.0) - Math.Acos(Vector3.Dot(planes[4].Normal, planes[0].Normal)));
            return MathF.Tan(hAngle) * depth * 2.0f;
        }

        public float GetHeightAtDepth(float depth)
        {
            float vAngle = (float)((Math.PI / 2.0) - Math.Acos(Vector3.Dot(planes[4].Normal, planes[2].Normal)));
            return MathF.Tan(vAngle) * depth * 2.0f;
        }

        public ContainmentType Contains(BoundingBox box)
        {
            bool intersects = false;
            foreach (Plane plane in planes)
            {
                Vector3 n = plane.Normal;
                Vector3 positive = new Vector3(n.X >= 0 ? box.Max.X : box.Min.X, n.Y >= 0 ? box.Max.Y : box.Min.Y, n.Z >= 0 ? box.Max.Z : box.Min.Z);
                Vector3 negative = new Vector3(n.X >= 0 ? box.Min.X : box.Max.X, n.Y >= 0 ? box.Min.Y : box.Max.Y, n.Z >= 0 ? box.Min.Z : box.Max.Z);

                if (Plane.DotCoordinate(plane, positive) < 0.0f)
                {
                    return ContainmentType.Disjoint;
                }
                if (Plane.DotCoordinate(plane, negative) < 0.0f)
                {
                    intersects = true;
                }
            }

            return intersects ? ContainmentType.Intersects : ContainmentType.Contains;
        }
    }
}
