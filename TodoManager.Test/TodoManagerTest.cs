using NUnit.Framework;
using System.Text.Json;
using TodoManager;

namespace TodoManager.Test
{
    [TestFixture]
    internal class TodoManagerTest
    {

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
    }
}