using Unity.Mathematics;

using UnityEngine;

namespace TestTask_CarX_Developer.Templates
{
    public static class VectorMath
    {
        public static bool FindInterceptionPoint(Vector3 targetPosition, Vector3 interceptorPosition, Vector3 targetVelocity, float interceptorSpeed, out Vector3 interceptionPoint)
        {
            Vector3 directionToTarget = targetPosition - interceptorPosition;
            float speedSqrDelta = math.dot(targetVelocity, targetVelocity) - interceptorSpeed * interceptorSpeed;
            float approachDirection = 2f * Vector3.Dot(directionToTarget, targetVelocity);
            float distanceSqr = Vector3.Dot(directionToTarget, directionToTarget);

            float a, b, c;
            a = speedSqrDelta;
            b = approachDirection;
            c = distanceSqr;

            if (Math.SolveQuadratic(a, b, c, out float root1, out float root2) == 0)
            {
                interceptionPoint = Vector3.zero;
                return false;
            }

            float interceptionTime = Mathf.Min(root1, root2);

            if (interceptionTime < 0f)
                interceptionTime = Mathf.Max(root1, root2);

            if (interceptionTime < 0f)
            {
                interceptionPoint = Vector3.zero;
                return false;
            }

            interceptionPoint = targetPosition + targetVelocity * interceptionTime;
            return true;
        }
    }
}