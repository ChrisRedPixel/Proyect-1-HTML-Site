using System.Security.Claims;
using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.Security;
using CampusEvents.Services;
using CampusEvents.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Controllers;

[Authorize(Roles = RoleNames.Administrator)]
public class AdminController : Controller
{
	private readonly ApplicationDbContext _context;
	private readonly TimeProvider _timeProvider;
    private readonly ILogger<AdminController> _logger;

	public AdminController(ApplicationDbContext context, TimeProvider timeProvider, ILogger<AdminController> logger)
	{
		_context = context;
		_timeProvider = timeProvider;
        _logger = logger;
	}

	[HttpGet]
	public IActionResult Index() => View();

	[HttpGet]
    public async Task<IActionResult> Events(int page = 1, int pageSize = 10)
    {
        if (pageSize is not (10 or 25 or 50))
        {
            return BadRequest("Choose a page size of 10, 25, or 50.");
        }

        var query = _context.Events.AsNoTracking();
        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        var currentPage = Math.Clamp(page, 1, Math.Max(1, totalPages));
        var events = await query.Include(item => item.Category).Include(item => item.Organizer)
            .OrderBy(item => item.StartDateTime).ThenBy(item => item.Id)
            .Skip((currentPage - 1) * pageSize).Take(pageSize).ToListAsync();

        return View(new AdminEventPageViewModel(events, currentPage, pageSize, totalCount, totalPages));
    }

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> CancelEvent(int id, int page = 1, int pageSize = 10)
	{
        await using var transaction = await _context.Database.BeginTransactionAsync();
		var eventItem = await EventWriteLock.LoadAsync(_context, id);

		if (eventItem is null)
		{
			return NotFound();
		}

		if (eventItem.Status != EventStatus.Published)
		{
			TempData["ErrorMessage"] = "Only a Published Event can be cancelled.";
			return RedirectToAction(nameof(Events), new { page, pageSize });
		}

		if (eventItem.StartDateTime <= _timeProvider.GetLocalNow().DateTime)
		{
			TempData["ErrorMessage"] = "A Published Event can be cancelled only before it starts.";
			return RedirectToAction(nameof(Events), new { page, pageSize });
		}

		eventItem.Status = EventStatus.Cancelled;
		await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        _logger.LogInformation("Administrator {AccountId} cancelled event {EventId}. Trace {TraceId}",
            User.FindFirstValue(ClaimTypes.NameIdentifier), id, HttpContext.TraceIdentifier);
		TempData["StatusMessage"] = $"{eventItem.Title} was cancelled by an Administrator.";
		return RedirectToAction(nameof(Events), new { page, pageSize });
	}
}
