
using System.ComponentModel.DataAnnotations;
using CampusEvents.Models;
using CampusEvents.Services;
using CampusEvents.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace CampusEvents.Tests;

public class ApplicationBoundaryTests
{
    [Fact]
    public void IdentityPasswordHasher_VerifiesOnlyMatchingPassword()
    {
        var user = new ApplicationUser { UserName = "student@example.test" };
        var hasher = new PasswordHasher<ApplicationUser>();
        const string password = "SampleTestPassword9!";
        var firstHash = hasher.HashPassword(user, password);
        var secondHash = hasher.HashPassword(user, password);

        Assert.NotEqual(password, firstHash);
        Assert.NotEqual(firstHash, secondHash);
        Assert.Equal(PasswordVerificationResult.Success, hasher.VerifyHashedPassword(user, firstHash, password));
        Assert.Equal(PasswordVerificationResult.Failed, hasher.VerifyHashedPassword(user, firstHash, "DifferentPassword9!"));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(7)]
    public void CampusClock_UsesPuertoRicoOffsetInWinterAndSummer(int month)
    {
        var clock = new CampusTimeProvider("America/Puerto_Rico");
        var instant = new DateTimeOffset(2026, month, 15, 16, 0, 0, TimeSpan.Zero);
        var campusTime = TimeZoneInfo.ConvertTime(instant, clock.LocalTimeZone);

        Assert.Equal(TimeSpan.FromHours(-4), campusTime.Offset);
        Assert.Equal(12, campusTime.Hour);
        Assert.False(clock.LocalTimeZone.IsDaylightSavingTime(instant));
    }

    [Theory]
    [InlineData(-1, 30, nameof(EventInputModel.EndDateTime))]
    [InlineData(0, 30, nameof(EventInputModel.EndDateTime))]
    [InlineData(60, 0, nameof(EventInputModel.Capacity))]
    public void EventForm_RejectsInvalidDatesAndCapacity(int duration, int capacity, string invalidField)
    {
        var start = new DateTime(2026, 12, 15, 12, 0, 0);
        var model = new EventInputModel
        {
            Title = "Workshop", Description = "Course workshop", Location = "Library",
            CategoryId = 1, StartDateTime = start, EndDateTime = start.AddMinutes(duration), Capacity = capacity
        };

        var results = new List<ValidationResult>();
        Assert.False(Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true));
        Assert.Contains(results, item => item.MemberNames.Contains(invalidField));
    }
}
