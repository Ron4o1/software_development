using NUnit.Framework;
using System.Text.Json;
using TodoManager;

namespace TodoManager.Test
{
    [TestFixture]
    internal class TodoManagerTest
    {
        private TodoItem todos;

        [SetUp]
        public void SetUp()
        {
            todos = new TodoItem(1,
                "Учебна задача", "",
                DateTime.Today);
        }

        [TestCase(-1, true, true)]
        [TestCase(-1, false, false)]
        [TestCase(1, false, false)]
        [TestCase(1, true, true)]
        [TestCase(0, false, false)]
        [TestCase(0, true, true)]

        public void Deserialize_WithDifferentDueDates_PreservesCompletionStatus(
            int dayFromToday,
            bool savedStatus,
            bool expectedStatus
            )
        {
            //Arrange
            DateTime dueDate = DateTime.Today.AddDays(dayFromToday);

            string json = JsonSerializer.Serialize(new
            {
                Id = 1,
                Title = "Учебна задача",
                Description = "Подготовка за контролно",
                DueDate = dueDate,
                IsCompleted = savedStatus

            });

            //Act
            TodoItem? todo = JsonSerializer.Deserialize<TodoItem>(json);

            //Assert
            Assert.That(todo, Is.Not.Null);
            Assert.That(todo!.IsCompleted, Is.EqualTo(expectedStatus));
            Assert.That(todo.DueDate, Is.EqualTo(dueDate));
        }

        [TestCase("")]
        [TestCase(" ")]
        [TestCase(" A ")]
        [TestCase("Ab")]

        public void Tittle_WhenInvalid_ThrowArgumentExeption(string title)
        {
            //Arrange
            TodoItem todo = new TodoItem(1, "Учебна задача", "", DateTime.Today);

            //Act and Assert

            Assert.Throws<ArgumentException>(() => todo.Title = title);
        }

        [TestCase(-1)]
        [TestCase(0)]
        [TestCase(-10)]
        public void Id_WhenInvalid_ThrowArgumentOutOfRangeException(int id)
        {
            //Act and Assert
            Assert.Throws<ArgumentOutOfRangeException>(
                () =>
            {
                new TodoItem(id, "Учебна задача", "", DateTime.Today);
            }
            );
        }

        [Test]
        public void Completed_WhenActive_MarksAsCompleted()
        {
            //Arrange

            //Act
            todos.Completed();

            //Assert
            Assert.That(todos.IsCompleted, Is.True);
        }

        [Test]
        public void Completed_WhenAlreadyCompleted_ThrowsExceptions()
        {
            //Arrange todo from SetUp
            todos.Completed();

            //Act and Assert
            Assert.Throws<InvalidOperationException>(()=>todos.Completed());
        }
    }
}