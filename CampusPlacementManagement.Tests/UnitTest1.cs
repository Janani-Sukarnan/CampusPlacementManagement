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
    var repository = new FakeCollegeRepository();
    var service = new CollegeService(repository);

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

    // ACT - First registration
    await service.CreateCollegeAsync(request);

    // ASSERT - Second registration with same code
    var exception = await Assert.ThrowsAsync<InvalidOperationException>(
        async () => await service.CreateCollegeAsync(request));

    Assert.Equal(
        "A college with this college code already exists.",
        exception.Message);
}

}

public class FakeCollegeRepository : ICollegeRepository
{
    private readonly List<College> _colleges = new();

    public Task<IEnumerable<College>> GetAllCollegesAsync()
        => Task.FromResult<IEnumerable<College>>(_colleges);

    public Task<College?> GetCollegeByIdAsync(int collegeId)
        => Task.FromResult(_colleges.FirstOrDefault(c => c.CollegeId == collegeId));

    public Task<College?> GetCollegeByCodeAsync(string collegeCode)
        => Task.FromResult(_colleges.FirstOrDefault(c => c.CollegeCode == collegeCode));

    public Task<College> AddCollegeAsync(College college)
    {
        college.CollegeId = 1;
        _colleges.Add(college);
        return Task.FromResult(college);
    }

    public Task<College> UpdateCollegeAsync(College college)
    {
        var index = _colleges.FindIndex(c => c.CollegeId == college.CollegeId);

        if (index >= 0)
            _colleges[index] = college;

        return Task.FromResult(college);
    }

    public Task<bool> DeleteCollegeAsync(int collegeId)
    {
        var college = _colleges.FirstOrDefault(c => c.CollegeId == collegeId);

        if (college == null)
            return Task.FromResult(false);

        _colleges.Remove(college);
        return Task.FromResult(true);
    }

    public Task<IEnumerable<College>> SearchCollegesAsync(string searchTerm)
    {
        var result = _colleges.Where(c =>
            c.CollegeName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));

        return Task.FromResult<IEnumerable<College>>(result);
    }
}
