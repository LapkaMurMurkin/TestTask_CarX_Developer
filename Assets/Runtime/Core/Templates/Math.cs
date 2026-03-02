using Unity.Mathematics;

namespace TestTask_CarX_Developer.Templates
{
    public static class Math
    {
        public static int SolveQuadratic(float a, float b, float c, out float root1, out float root2)
        {
            root1 = 0;
            root2 = 0;

            if (a is 0)
            {
                if (b is 0)
                    return 0;

                root1 = -c / b;
                return 1;
            }

            float discriminant = b * b - 4 * a * c;
            discriminant.Round();
            if (discriminant < 0) return 0; // нет действительных корней

            float sqrtDiscriminant = math.sqrt(discriminant);
            root1 = (-b + sqrtDiscriminant) / (2 * a);
            root2 = (-b - sqrtDiscriminant) / (2 * a);

            return discriminant > 0 ? 2 : 1;
        }

        public static float Round(ref this float value, float eps = 1e-5f)
        {
            if (eps <= 0f)
                return value;

            float factor = 1f / eps;

            return math.round(value * factor) / factor;
        }
    }
}