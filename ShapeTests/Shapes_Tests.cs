using ShapeApp;

namespace ShapeTests
{
    public class Tests
    {
        private readonly IShape _sphere = new Sphere(5);
        private readonly IShape _rectangle = new Rectangle(5, 7);
        private readonly IShape _cylinder = new Cylinder(3, 7);
        private readonly IShape _cube = new Cube(5);

        [Test]
        public void TestSphereCalculateArea()
        {
            Assert.That(_sphere.CalculateArea(), Is.EqualTo(314.159).Within(0.001));
        }

        [Test]
        public void TestSphereCalculateVolume()
        {
            Assert.That(_sphere.CalculateVolume(), Is.EqualTo(523.598).Within(0.001));
        }

        [Test]
        public void TestRectangleCalculateArea()
        {
            Assert.That(_rectangle.CalculateArea(), Is.EqualTo(35.0));
        }

        [Test]
        public void TestRectangleCalculateVolume()
        {
            Assert.That(_rectangle.CalculateVolume(), Is.EqualTo(0.0));
        }

        [Test]
        public void TestCylinderCalculateArea()
        {
            Assert.That(_cylinder.CalculateArea(), Is.EqualTo(188.495).Within(0.001));
        }

        [Test]
        public void TestCylinderCalculateVolume()
        {
            Assert.That(_cylinder.CalculateVolume(), Is.EqualTo(197.920).Within(0.001));
        }

        [Test]
        public void TestCubeCalculateArea()
        {
            Assert.That(_cube.CalculateArea(), Is.EqualTo(150.0));
        }

        [Test]
        public void TestCubeCalculateVolume()
        {
            Assert.That(_cube.CalculateVolume(), Is.EqualTo(125.0));
        }

    }
}