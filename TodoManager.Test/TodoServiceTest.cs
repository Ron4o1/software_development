using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoManager;
using NUnit.Framework;

namespace TodoManager.Test
{
    [TestFixture]
    internal class TodoServiceTest
    {
        private string filePath;
        private TodoService service;

        [SetUp]
        public void SetUp()
        {
            filePath = "test-todos.json";

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            FileStorage fileStorage = new FileStorage(filePath);
            service = new TodoService(fileStorage);
        }

        [Test]

        public void Add_WhenDataValid_AddTodos()
        {
            //Act
            service.Add("Учебна практика","математика",DateTime.Today.AddDays(1));

            var todos = service.GetAll();

            Assert.That(todos.Count, Is.EqualTo(1));
            Assert.That(todos[0].Title, Is.EqualTo("Учебна практика"));
            Assert.That(todos[0].Id, Is.EqualTo(1));
        }

        //[Test]

        //public void TearDown()
        //{
        //    if (File.Exists(filePath))
        //    {
        //        File.Delete(filePath);
        //    }
        //}
    }
}
