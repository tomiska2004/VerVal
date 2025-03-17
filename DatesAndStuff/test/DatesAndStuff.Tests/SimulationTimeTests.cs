using FluentAssertions;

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
            public void SimulationTime_DefaultTimeIsNotCurrentTime()//4
            {
                var now = DateTime.UtcNow;
                var simulationTime = new SimulationTime();

                simulationTime.ToAbsoluteDateTime().Should().NotBe(now);
            }
        }

        public class ComparisonTests
        {
            [Test]
            public void SimulationTime_EqualityComparison_WorksCorrectly()
            {
                var time1 = new SimulationTime(new DateTime(2025, 3, 10, 12, 0, 0));
                var time2 = new SimulationTime(new DateTime(2025, 3, 10, 12, 0, 0));
                var differentTime = new SimulationTime(new DateTime(2025, 3, 10, 12, 0, 1));

                
                time1.Should().Be(time2);
                time1.Should().NotBe(differentTime);
            }

            [Test]
            public void SimulationTime_ComparisonOperators_WorksCorrectly()
            {
                var earlier = new SimulationTime(new DateTime(2025, 3, 10, 11, 59, 59));
                var later = new SimulationTime(new DateTime(2025, 3, 10, 12, 0, 0));

                (earlier < later).Should().BeTrue();
                (later > earlier).Should().BeTrue();
                (earlier <= later).Should().BeTrue();
                (later >= earlier).Should().BeTrue();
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

                result.ToAbsoluteDateTime().Should().Be(expectedDateTime);
            }

            [Test]
            public void SimulationTime_WhenSubtractedWithAnotherSimulationTime_ShouldReturnCorrectDifference()//4
            {
                var time1 = new SimulationTime(new DateTime(2010, 8, 23, 9, 4, 49));
                var time2 = new SimulationTime(new DateTime(2010, 8, 23, 9, 4, 50));
                
                var difference = time2 - time1;
                difference.Should().Be(TimeSpan.FromSeconds(1));
            }
        }

        public class MillisecondRepresentationTests
        {
            [Test]
            public void SimulationTime_MillisecondsRepresentation_WorksCorrectly()//4
            {
                var time = new SimulationTime(new DateTime(2025, 3, 10, 12, 0, 0));
                
                long milliseconds = time.TotalMilliseconds;
                
                milliseconds.Should().Be(new DateTime(2025, 3, 10, 12, 0, 0).Ticks / 10000);
            }

            [Test]
            public void SimulationTime_NextMillisecondCalculation_WorksCorrectly()//ez javitva
            {
                var time = new SimulationTime(new DateTime(2025, 3, 10, 12, 0, 0));
                var expectedNext = new SimulationTime(time.ToAbsoluteDateTime().AddMilliseconds(1));
                var nextMillisecond = time.NextMillisec;
                
                nextMillisecond.Should().Be(expectedNext);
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


