using Application.Models.Common;
using Application.Models.Request;
using Application.Models.Response;
using FluentAssertions;
using Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WebAPI.Controllers;

namespace ControllerTests;

public class BannerStandardControllerTests
{
    private readonly Mock<IS_Banner> _serviceMock;
    private readonly BannerController _controller;

    public BannerStandardControllerTests()
    {
        _serviceMock = new Mock<IS_Banner>();
        _controller = new BannerController(_serviceMock.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };
    }

    [Fact]
    public async Task Create_ReturnsOkWithResponseData()
    {
        var req = new MReq_Banner { Title = "Promo", DesktopImageUrl = "https://example.com/a.png" };
        var expected = new ResponseData<MRes_Banner>(1, 200, string.Empty)
        {
            data = new MRes_Banner { Id = 1, Title = "Promo", DesktopImageUrl = "https://example.com/a.png" }
        };
        _serviceMock.Setup(s => s.Create(req)).ReturnsAsync(expected);

        var result = await _controller.Create(req);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task Update_ReturnsOkWithResponseData()
    {
        var req = new MReq_Banner { Id = 1, Title = "Promo 2", DesktopImageUrl = "https://example.com/b.png" };
        var expected = new ResponseData<MRes_Banner>(1, 200, string.Empty)
        {
            data = new MRes_Banner { Id = 1, Title = "Promo 2", DesktopImageUrl = "https://example.com/b.png" }
        };
        _serviceMock.Setup(s => s.Update(req)).ReturnsAsync(expected);

        var result = await _controller.Update(req);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task Delete_ReturnsOkWithResponseData()
    {
        var expected = new ResponseData<bool>(1, 200, string.Empty) { data = true };
        _serviceMock.Setup(s => s.Delete(1)).ReturnsAsync(expected);

        var result = await _controller.Delete(1);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task GetById_ReturnsOkWithResponseData()
    {
        var expected = new ResponseData<MRes_Banner>(1, 200, string.Empty)
        {
            data = new MRes_Banner { Id = 1, Title = "Promo", DesktopImageUrl = "https://example.com/a.png" }
        };
        _serviceMock.Setup(s => s.GetById(1)).ReturnsAsync(expected);

        var result = await _controller.GetById(1);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task GetListByFullParam_ReturnsOkWithResponseData()
    {
        var req = new MReq_Banner_FullParam { Placement = "home" };
        var expected = new ResponseData<List<MRes_Banner>>(1, 200, string.Empty)
        {
            data = [new MRes_Banner { Id = 1, Title = "Promo", Placement = "home" }]
        };
        _serviceMock.Setup(s => s.GetListByFullParam(req)).ReturnsAsync(expected);

        var result = await _controller.GetListByFullParam(req);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(expected);
    }
}
