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
                Assert.AreNotEqual(now, simulationTime.ToAbsoluteDateTime());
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

                
                Assert.AreEqual(time1, time2, "Expected both SimulationTime instances to be equal.");
                Assert.AreNotEqual(time1, differentTime, "Expected different SimulationTime instances to be unequal.");
            }

            [Test]
            public void SimulationTime_ComparisonOperators_WorksCorrectly()
            {
                var earlier = new SimulationTime(new DateTime(2025, 3, 10, 11, 59, 59));
                var later = new SimulationTime(new DateTime(2025, 3, 10, 12, 0, 0));

                Assert.IsTrue(earlier < later, "Expected earlier time to be less than later.");
                Assert.IsTrue(later > earlier, "Expected later time to be greater than earlier.");
                Assert.IsTrue(earlier <= later, "Expected earlier time to be less than or equal to later.");
                Assert.IsTrue(later >= earlier, "Expected later time to be greater than or equal to earlier.");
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
            public void SimulationTime_WhenSubtractedWithAnotherSimulationTime_ShouldReturnCorrectDifference()//4
            {
                var time1 = new SimulationTime(new DateTime(2010, 8, 23, 9, 4, 49));
                var time2 = new SimulationTime(new DateTime(2010, 8, 23, 9, 4, 50));
                
                var difference = time2 - time1;
                Assert.That(difference, Is.EqualTo(TimeSpan.FromSeconds(1)));
            }
        }

        public class MillisecondRepresentationTests
        {
            [Test]
            public void SimulationTime_MillisecondsRepresentation_WorksCorrectly()//4
            {
                var time = new SimulationTime(new DateTime(2025, 3, 10, 12, 0, 0));
                
                long milliseconds = time.TotalMilliseconds;
                
                Assert.AreEqual(new DateTime(2025, 3, 10, 12, 0, 0).Ticks / 10000, milliseconds, "Milliseconds representation is incorrect.");
            }

            [Test]
            public void SimulationTime_NextMillisecondCalculation_WorksCorrectly()//ez javitva
            {
                var time = new SimulationTime(new DateTime(2025, 3, 10, 12, 0, 0));
                var expectedNext = new SimulationTime(time.ToAbsoluteDateTime().AddMilliseconds(1));
                var nextMillisecond = time.NextMillisec;
                
                Assert.That(nextMillisecond, Is.EqualTo(expectedNext));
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


