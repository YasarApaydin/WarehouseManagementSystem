using Controller.Controllers;
using Entity.Dtos;
using Manager.Features.Company;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Repository.Repositories;
using TS.Result;

namespace AkilliDepoYonetimi.Tests;

public class CompanyControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly CompanyController _controller;

    public CompanyControllerTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _controller = new CompanyController(_mediatorMock.Object);
    }

    [Fact]
    public async Task Create_Should_Return_Ok_When_Success()
    {
       
        var dto = new CreateCompanyRequestDto("Test Company");

        var expectedResult = new Result<string>
        {
            IsSuccessful = true,
            Data = "Şirket Başarıyla Oluşturuldu."
        };

        _mediatorMock
            .Setup(x => x.Send(It.IsAny<CreateCompanyCommand>(), 
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _controller.Create(dto, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var value = Assert.IsType<Result<string>>(okResult.Value);

        Assert.True(value.IsSuccessful);
        Assert.Equal("Şirket Başarıyla Oluşturuldu.", value.Data);
    }



}