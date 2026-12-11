using CampusEvents.Models;

namespace CampusEvents.ViewModels;

public sealed record AdminEventPageViewModel(
    IReadOnlyList<Event> Events, int CurrentPage, int PageSize, int TotalCount, int TotalPages);
