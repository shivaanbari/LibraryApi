using LibraryApi.Controllers;
using LibraryApi.Models;
using LibraryApi.Models.DTOs;
using LibraryApi.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace LibraryApi.Tests
{
    public class BooksControllerTests : Controller
    {
        private readonly Mock<IBookRepository> _repoMock;
        private readonly BooksController _controller;
        public BooksControllerTests()
        {
            _repoMock = new Mock<IBookRepository>();
            _controller = new BooksController(_repoMock.Object);
        }


        [Fact]
        public async Task GetById_ReturnsNotFound_WhenBookDoesNotExist()
        {
            _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((Book?)null);


            var result = await _controller.GetById(1);


            Assert.IsType<NotFoundResult>(result);
        }


        [Fact]
        public async Task Create_ReturnsCreatedAtAction_WhenValid()
        {
            var dto = new CreateBookDto
            {
                Title = "Test",
                Author = "Author",
                PublishedYear = 2024,
                Genre = "Tech"
            };


            _repoMock.Setup(r => r.AddAsync(It.IsAny<Book>()))
            .ReturnsAsync(new Book { BookId = 1, Title = "Test" });


            var result = await _controller.Create(dto);


            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(1, ((Book)createdResult.Value!).BookId);
        }


        [Fact]
        public async Task Update_ReturnsNotFound_WhenBookDoesNotExist()
        {
            _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((Book?)null);


            var dto = new UpdateBookDto
            {
                Title = "Updated",
                Author = "Author",
                PublishedYear = 2024,
                Genre = "Tech"
            };


            var result = await _controller.Update(1, dto);


            Assert.IsType<NotFoundResult>(result);
        }


        [Fact]
        public async Task Delete_ReturnsNoContent_WhenExists()
        {
            _repoMock.Setup(r => r.ExistsAsync(It.IsAny<int>()))
            .ReturnsAsync(true);


            var result = await _controller.Delete(1);


            Assert.IsType<NoContentResult>(result);
        }
    }
}
