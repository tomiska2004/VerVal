
namespace DatesAndStuff.Tests
{
    public sealed class SimulationTimeTests
    {
        private SimulationTime sut;

        [OneTimeSetUp]
        public void OneTimeSetupStuff()
        {
            // Runs once before all tests in this class
        }

        [SetUp]
        public void Setup()
        {
            // Runs before each test
            sut = new SimulationTime(new DateTime(2000, 1, 1, 12, 0, 0));
        }

        [TearDown]
        public void TearDown()
        {
            // Runs after each test
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            // Runs once after all tests in this class
        }

        public class ConstructionTests
        {
            [Test]
            public void SimulationTime_DefaultTimeIsNotCurrentTime()
            {
                throw new NotImplementedException();
            }
        }

        public class ComparisonTests
        {
            [Test]
            public void SimulationTime_ComparisonOperations_WorkCorrectly()
            {
                throw new NotImplementedException();
            }
        }

        public class TimeSpanArithmeticTests
        {
            private SimulationTime sut;

            [SetUp]
            public void Setup()
            {
                sut = new SimulationTime(new DateTime(2010, 8, 23, 9, 4, 49));
            }

            [Test]
            public void SimulationTime_WhenAddedWithTimeSpan_ShouldShiftCorrectly()
            {
                var ts = TimeSpan.FromMilliseconds(4544313);
                var result = sut + ts;
                var expectedDateTime = sut.ToAbsoluteDateTime() + ts;

                Assert.AreEqual(expectedDateTime, result.ToAbsoluteDateTime());
            }

            [Test]
            public void SimulationTime_WhenSubtractedWithAnotherSimulationTime_ShouldReturnCorrectDifference()
            {
                throw new NotImplementedException();
            }
        }

        public class MillisecondRepresentationTests
        {
            [Test]
            public void SimulationTime_MillisecondsRepresentation_WorksCorrectly()
            {
                throw new NotImplementedException();
            }

            [Test]
            public void SimulationTime_NextMillisecondCalculation_WorksCorrectly()
            {
                throw new NotImplementedException();
            }
        }

        public class AddTimeTests
        {
            [Test]
            public void SimulationTime_WhenMillisecondsAdded_ShouldRemainEqual()
            {
                throw new NotImplementedException();
            }

            [Test]
            public void SimulationTime_WhenSecondsAdded_ShouldRemainEqual()
            {
                throw new NotImplementedException();
            }

            [Test]
            public void SimulationTime_WhenTimeSpanAdded_ShouldRemainEqual()
            {
                throw new NotImplementedException();
            }
        }

        public class ToStringTests
        {
            [Test]
            public void SimulationTime_ToString_ShouldReturnCorrectFormat()
            {
                throw new NotImplementedException();
            }
        }

        public class OrderTests
        {
            [Test]
            public void RegisterOrder_SignedInUserSendsOrder_OrderIsRegistered()
            {
                throw new NotImplementedException();
            }
        }
    }
}


