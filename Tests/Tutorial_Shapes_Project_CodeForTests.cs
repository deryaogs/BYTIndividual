using NUnit.Framework;

[TestFixture]
public class ShapeTests
{

    [TestFixture]
    public class CubeTests
    {
        [TestCase(2, 24)]
        [TestCase(3, 54)]
        public void CalculateArea(double side, double expectedArea)
        {
            var cube = new Cube(side);
            var result = cube.CalculateArea();
            Assert.That(result, Is.EqualTo(expectedArea));
        }
        
        [TestCase(2, 8)]
        [TestCase(3, 27)]
        public void CalculateVolume(double side, double expectedArea)
        {
            var cube = new Cube(side);
            var result = cube.CalculateVolume();
            Assert.That(result, Is.EqualTo(expectedArea));
        }
        

        [Test]
        public void CalculateArea_ReturnsZero()
        {
            var cube = new Cube(0);
            Assert.That(cube.CalculateArea(), Is.EqualTo(0));
            Assert.That(cube.CalculateVolume(), Is.EqualTo(0));
        }
    }

    [TestFixture]
    public class RectangleTests
    {
        [TestCase(2, 3, 6)]
        [TestCase(5, 4, 20)]
        [TestCase(0, 10, 0)]
        [TestCase(7.5, 2.5, 18.75)]
        public void CalculateArea(double length, double width, double expectedArea)
        {
            var rectangle = new Rectangle(length, width);
            var result = rectangle.CalculateArea();
            Assert.That(result, Is.EqualTo(expectedArea));
        }

        [Test]
        public void CalculateVolume_ReturnsZero()
        {
            var rectangle = new Rectangle(5, 10);
            var result = rectangle.CalculateVolume();
            Assert.That(result, Is.EqualTo(0));
        }
    }

    [TestFixture]
    public class CylinderTests
    {
        [Test]
        public void CalculateArea()
        {
            var cylinder = new Cylinder(2, 5);
            var expected = 2 * Math.PI * 2 * (2 + 5);
            var result = cylinder.CalculateArea();
            Assert.That(result, Is.EqualTo(expected));
        }
        
        [TestCase(2, 5)]
        [TestCase(3, 10)]
        public void CalculateVolume(double radius, double height)
        {
            var cylinder = new Cylinder(radius, height);
            var expected = Math.PI * Math.Pow(radius, 2) * height; 
            var result = cylinder.CalculateVolume();
            Assert.That(result, Is.EqualTo(expected));
        }
        
        [Test]
        public void CalculateArea_ReturnsZero()
        {
            var cylinder = new Cylinder(0, 0);
            Assert.That(cylinder.CalculateArea(), Is.EqualTo(0));
            Assert.That(cylinder.CalculateVolume(), Is.EqualTo(0));
        }
    }

    [TestFixture]
    public class SphereTests
    {
        [Test]
        public void CalculateArea()
        {
            var sphere = new Sphere(3);
            var expected = 4 * Math.PI * Math.Pow(3, 2); 
            var result = sphere.CalculateArea();
            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(1)]
        [TestCase(2.5)]
        [TestCase(3)]
        [TestCase(10)]
        public void CalculateVolume(double radius)
        {
            var sphere = new Sphere(radius);
            var expected = (4.0 / 3.0) * Math.PI * Math.Pow(radius, 3);
            var result = sphere.CalculateVolume();
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void CalculateArea_ReturnsZero()
        {
            var sphere = new Sphere(0);
            Assert.That(sphere.CalculateArea(), Is.EqualTo(0));
            Assert.That(sphere.CalculateVolume(), Is.EqualTo(0));
        }
    }
    
}