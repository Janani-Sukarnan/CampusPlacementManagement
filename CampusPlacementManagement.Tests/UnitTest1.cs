
using Moq;
using CampusPlacementManagement.DTOs.Colleges;
using CampusPlacementManagement.Enums;
using CampusPlacementManagement.Models;
using CampusPlacementManagement.Repositories.Interfaces;
using CampusPlacementManagement.Services;

namespace CampusPlacementManagement.Tests;

public class CollegeServiceTests
{
    [Fact]
    public async Task CreateCollegeAsync_ShouldCreateCollegeWithPendingStatus()
    {
        // ARRANGE
        var mockRepository = new Mock<ICollegeRepository>();

        mockRepository
            .Setup(repo => repo.GetCollegeByCodeAsync("SUN001"))
            .ReturnsAsync((College?)null);

        mockRepository
            .Setup(repo => repo.AddCollegeAsync(It.IsAny<College>()))
            .ReturnsAsync((College college) =>
            {
                college.CollegeId = 1;
                return college;
            });

        var service = new CollegeService(mockRepository.Object);

        var request = new CreateCollegeRequest
        {
            CollegeName = "Sunrise College of Technology",
            CollegeCode = "SUN001",
            UniversityName = "Anna University",
            OfficialEmail = "placement@sunrisecollege.edu",
            PhoneNumber = "9876543215",
            Address = "Chennai, Tamil Nadu, India",
            Website = "https://www.sunrisecollege.edu"
        };

        // ACT
        var result = await service.CreateCollegeAsync(request);

        // ASSERT
        Assert.Equal(CollegeStatus.Pending, result.Status);
        Assert.Equal("Sunrise College of Technology", result.CollegeName);
        Assert.Equal("SUN001", result.CollegeCode);
        Assert.Equal(1, result.CollegeId);

        mockRepository.Verify(
            repo => repo.AddCollegeAsync(It.IsAny<College>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateCollegeAsync_ShouldThrowException_WhenCollegeCodeAlreadyExists()
    {
        // ARRANGE
        var mockRepository = new Mock<ICollegeRepository>();

        var existingCollege = new College
        {
            CollegeId = 1,
            CollegeName = "Sunrise College of Technology",
            CollegeCode = "SUN001",
            UniversityName = "Anna University",
            OfficialEmail = "placement@sunrisecollege.edu",
            PhoneNumber = "9876543215",
            Address = "Chennai, Tamil Nadu, India",
            Website = "https://www.sunrisecollege.edu"
        };

        mockRepository
            .Setup(repo => repo.GetCollegeByCodeAsync("SUN001"))
            .ReturnsAsync(existingCollege);

        var service = new CollegeService(mockRepository.Object);

        var request = new CreateCollegeRequest
        {
            CollegeName = "Another College",
            CollegeCode = "SUN001",
            UniversityName = "Anna University",
            OfficialEmail = "another@college.edu",
            PhoneNumber = "9876543215",
            Address = "Chennai, Tamil Nadu, India",
            Website = "https://www.college.edu"
        };

        // ACT
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await service.CreateCollegeAsync(request));

        // ASSERT
        Assert.Equal(
            "A college with this college code already exists.",
            exception.Message);

        mockRepository.Verify(
            repo => repo.AddCollegeAsync(It.IsAny<College>()),
            Times.Never);
    }
}
