using MediatR;
using Microsoft.Extensions.Logging;
using Vehicles.Application.Abstractions;
using Vehicles.Application.PaginationModels;
using Vehicles.Domain.Notifications.Models;
using Vehicles.Domain.Posts.Models;
using Vehicles.Domain.Users.Models;
using Vehicles.Domain.VehicleTypes.Models;

namespace Vehicles.Application.Requests.Posts.Posts.Commands;

public record CreatePost(Post Post) : IRequest<Post>;

public class CreatePostHandler : IRequestHandler<CreatePost, Post>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreatePostHandler> _logger;
    private readonly INotificationSender _notificationSender;

    public CreatePostHandler(IUnitOfWork unitOfWork, ILogger<CreatePostHandler> logger, INotificationSender notificationSender)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        _notificationSender = notificationSender;
    }

    private async Task<Post> CreatePostAsync(CreatePost request, Company company, Vehicle vehicle, List<Category> resolvedCategories)
    {
        request.Post.Company = company;
        request.Post.Vehicle = vehicle;
        request.Post.Categories = resolvedCategories;
        return request.Post;
    }

    /// <summary>
    /// Resolves category names to Category entities from the DB so the many-to-many is wired with tracked entities.
    /// Skips names that don't match an existing category.
    /// </summary>
    private async Task<List<Category>> ResolveCategoriesAsync(IEnumerable<Category>? categoriesFromRequest)
    {
        if (categoriesFromRequest == null || !categoriesFromRequest.Any())
            return new List<Category>();

        var names = categoriesFromRequest.Select(c => c.Name).Where(n => !string.IsNullOrWhiteSpace(n)).Distinct().ToList();
        if (names.Count == 0) return new List<Category>();

        var resolved = await Task.WhenAll(names.Select(name => _unitOfWork.CategoryRepository.GetByNameAsync(name)));
        return resolved.OfType<Category>().ToList();
    }

    public async Task<Post> Handle(CreatePost request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("CreatePost was called");
        ArgumentNullException.ThrowIfNull(request);

        Company? company = await _unitOfWork.CompanyRepository.GetByIdAsync(request.Post.CompanyId);
        Vehicle? vehicle = await _unitOfWork.VehicleRepository.GetByIdAsync<Vehicle>(request.Post.VehicleId);
        if (company is null || vehicle is null)
            throw new NullReferenceException("Both Company and Vehicle are required.");

        var resolvedCategories = await ResolveCategoriesAsync(request.Post.Categories);
        Post post = await CreatePostAsync(request, company, vehicle, resolvedCategories);
        await _unitOfWork.ExecuteTransactionAsync(async () =>
        {
            _unitOfWork.PostRepository.Add<Post>(post);
            await _unitOfWork.SaveAsync();

            //Notifications for subscribers
            var subscriberUserIds = await _unitOfWork.CompanyRepository.GetCompanySubscribers(company.Id);
            if (subscriberUserIds.Any())
            {
                foreach (var userId in subscriberUserIds)
                {
                    var frontendBaseUrl = Environment.GetEnvironmentVariable("FRONTEND_BASE_URL")?.TrimEnd('/') ?? "http://localhost:5173";
                    var postLink = $"{frontendBaseUrl}/post/{post.Id}";
                    var userNotification = new UserNotification
                    {
                        Title = $"New {vehicle.Brand} vehicle was posted!",
                        Body = $"<p>Company <strong>{company.Name}</strong> posted a new vehicle: {vehicle.Brand} {vehicle.Model} {vehicle.Year}.</p> <p><a href='{postLink}'>Click here to view the post</a></p>",
                        UserId = userId
                    };

                    _unitOfWork.NotificationRepository.Add<UserNotification>(userNotification);
                    
                    //sending SignalR notification
                    var unreadCountRequest = new PagedRequest
                    {
                        PageIndex = 0,
                        PageSize = 99,
                        ColumnNameForSorting = "",
                        SortDirection = "asc",
                        RequestFilters = new RequestFilters
                        {
                            Filters = new List<Filter>
                            {
                                new Filter { Path = "userId", Value = userId },
                                new Filter { Path = "isRead", Value = "false" }
                            }
                        }
                    };

                    var resultUnreadCountRequest = await _unitOfWork.NotificationRepository.GetPagedDataAsync<UserNotification>(unreadCountRequest);
                    int unreadCount = resultUnreadCountRequest.Items.Count;
                    await _notificationSender.SendUnreadCountAsync(userId, unreadCount + 1);
                }

                await _unitOfWork.SaveAsync();
            }
        });

        return post;
    }
}