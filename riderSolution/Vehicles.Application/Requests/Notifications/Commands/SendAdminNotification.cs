using MediatR;
using Microsoft.Extensions.Logging;
using Vehicles.Application.Abstractions;
using Vehicles.Application.PaginationModels;
using Vehicles.Domain.Notifications.Models;

namespace Vehicles.Application.Requests.Notifications.Commands;

public record SendAdminNotification(string Company, string Brand, string Model, int Year): IRequest;

public class SendAdminNotificationHandler : IRequestHandler<SendAdminNotification>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<SendAdminNotificationHandler> _logger;
    private readonly INotificationSender _notificationSender;

    public SendAdminNotificationHandler(IUnitOfWork unitOfWork, ILogger<SendAdminNotificationHandler> logger, INotificationSender notificationSender)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        _notificationSender = notificationSender;
    }

    public async Task Handle(SendAdminNotification request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("SendAdminNotification was called");
        ArgumentNullException.ThrowIfNull(request);

        var admins = await _unitOfWork.AdminRepository.GetAllAsync();
        if (admins.Count == 0)
        {
            _logger.LogWarning("No admins found; admin notification not sent.");
            return;
        }

        await _unitOfWork.ExecuteTransactionAsync(async () =>
        {
            foreach (var admin in admins)
            {
                var adminNotification = new AdminNotification
                {
                    Title = "Request to add new Model.",
                    Body = $"\"{request.Company}\" sent request to add this model: {request.Brand} {request.Model} {request.Year}.",
                    AdminId = admin.Id,
                    Brand = request.Brand,
                    Model = request.Model,
                    Year = request.Year
                };
                _unitOfWork.NotificationRepository.Add<AdminNotification>(adminNotification);
            }
            await _unitOfWork.SaveAsync();
        });

        // Send SignalR unread count to each admin so their UI updates
        foreach (var admin in admins)
        {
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
                        new Filter { Path = "adminId", Value = admin.Id },
                        new Filter { Path = "isRead", Value = "false" }
                    }
                }
            };
            var result = await _unitOfWork.NotificationRepository.GetPagedDataAsync<AdminNotification>(unreadCountRequest);
            await _notificationSender.SendUnreadCountAsync(admin.Id, result.Items.Count);
        }
    }
}