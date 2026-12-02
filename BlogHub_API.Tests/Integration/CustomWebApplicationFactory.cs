using Azure.Storage.Blobs;
using BlogHub_API.Data;
using BlogHub_API.Data.Entities;
using BlogHub_API.Data.Interfaces;
using BlogHub_API.Infrastructure.Logging;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;

namespace BlogHub_API.Tests.Integration;

public class CustomWebApplicationFactory
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((context, config) =>
        {
            config.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["Jwt:Key"] =
                        "IntegrationTestOnlySecretKey123456789",
                    ["Jwt:Issuer"] = "BlogHubAPI",
                    ["Jwt:Audience"] = "BlogHubClient",
                    ["Jwt:ExpiresInMinutes"] = "20",

                    ["ConnectionStrings:DefaultConnection"] = "",
                    ["ConnectionStrings:AzureBlobStorage"] = ""
                });
        });

        builder.ConfigureTestServices(services =>
        {
            // Remove real infrastructure dependencies.
            services.RemoveAll<AppDbContext>();
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<BlobServiceClient>();

            services.RemoveAll<ICategoryRepo>();
            services.RemoveAll<IPostRepo>();
            services.RemoveAll<ICommentRepo>();
            services.RemoveAll<IUserRepo>();
            services.RemoveAll<IBlobLoggingService>();

            // Category repository
            var categoryRepoMock = new Mock<ICategoryRepo>();

            categoryRepoMock
                .Setup(repo => repo.GetAllCategoriesAsync())
                .ReturnsAsync(new List<Category>
                {
                    new Category
                    {
                        CategoryID = 4,
                        CategoryName = "Technology"
                    }
                });

            categoryRepoMock
                .Setup(repo => repo.CategoryExistsAsync(4))
                .ReturnsAsync(true);

            // Post repository
            var postRepoMock = new Mock<IPostRepo>();

            postRepoMock
                .Setup(repo => repo.AddPostAsync(It.IsAny<Post>()))
                .Callback<Post>(post => post.PostID = 10)
                .Returns(Task.CompletedTask);

            postRepoMock
                .Setup(repo => repo.SearchByTitleAsync("C#"))
                .ReturnsAsync(new List<Post>
                {
                    new Post
                    {
                        PostID = 10,
                        Title = "Learning C#",
                        Text = "Introduction to C#",
                        CategoryID = 4,
                        UserID = 1
                    }
                });

            // Comment repository
            var commentRepoMock = new Mock<ICommentRepo>();

            // User repository
            var userRepoMock = new Mock<IUserRepo>();

            userRepoMock
                .Setup(repo => repo.LoginAsync(
                    "TestUser",
                    "TestPassword123"))
                .ReturnsAsync(1);

            userRepoMock
                .Setup(repo => repo.LoginAsync(
                    It.IsAny<string>(),
                    It.IsAny<string>()))
                .ReturnsAsync(-1);

            userRepoMock
                .Setup(repo => repo.LoginAsync(
                    "TestUser",
                    "TestPassword123"))
                .ReturnsAsync(1);

            userRepoMock
                .Setup(repo => repo.GetByIdAsync(1))
                .ReturnsAsync(() => new User
                {
                    UserID = 1,
                    UserName = "TestUser",
                    Email = "test@example.com",
                    Password = "TestPassword123"
                });

            userRepoMock
                .Setup(repo => repo.UpdateUserAsync(
                    It.IsAny<User>()))
                .Returns(Task.CompletedTask);

            // Blob logging
            var blobLoggerMock = new Mock<IBlobLoggingService>();

            blobLoggerMock
                .Setup(logger => logger.LogAsync(
                    It.IsAny<string>()))
                .Returns(Task.CompletedTask);

            // Register isolated test dependencies.
            services.AddSingleton<ICategoryRepo>(
                categoryRepoMock.Object);

            services.AddSingleton<IPostRepo>(
                postRepoMock.Object);

            services.AddSingleton<ICommentRepo>(
                commentRepoMock.Object);

            services.AddSingleton<IUserRepo>(
                userRepoMock.Object);

            services.AddSingleton<IBlobLoggingService>(
                blobLoggerMock.Object);
        });
    }
}