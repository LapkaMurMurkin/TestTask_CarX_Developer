using Unity.Mathematics;

namespace TestTask_CarX_Developer.Templates
{
    public class Math
    {
        public static int SolveQuadratic(float a, float b, float c, out float root1, out float root2)
        {
            float discriminant = b * b - 4 * a * c;
            if (discriminant < 0)
            {
                root1 = 0;
                root2 = 0;
                return 0;
            }

            root1 = (-b + math.sqrt(discriminant)) / (2 * a);
            root2 = (-b - math.sqrt(discriminant)) / (2 * a);

            return discriminant > 0 ? 2 : 1;
        }
    }
}