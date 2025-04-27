using AutoFixture.AutoMoq;
using AutoFixture;
using Moq;
using PromoCodeFactory.Core.Abstractions.Repositories;
using PromoCodeFactory.Core.Domain.PromoCodeManagement;
using PromoCodeFactory.WebHost.Controllers;
using Xunit;
using System.Threading.Tasks;
using System;
using PromoCodeFactory.WebHost.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace PromoCodeFactory.UnitTests.WebHost.Controllers.Partners
{
    public class SetPartnerPromoCodeLimitAsyncTests
    {
        private readonly Mock<IRepository<Partner>> _partnersRepositoryMock;
        private readonly PartnersController _partnersController;

        public SetPartnerPromoCodeLimitAsyncTests()
        {
            var fixture = new Fixture().Customize(new AutoMoqCustomization());
            _partnersRepositoryMock = fixture.Freeze<Mock<IRepository<Partner>>>();
            _partnersController = fixture.Build<PartnersController>().OmitAutoProperties().Create();
        }

        [Fact]
        public async Task SetPartnerPromoCodeLimitAsync_PartnerIsNotFound_ReturnsNotFound()
        {
            // Arrange
            var partnerId = Guid.Parse("aef47943-7aaf-44a1-ae21-05aa4948b165");
            Partner partner = null;

            _partnersRepositoryMock.Setup(_ => _.GetByIdAsync(partnerId))
                .ReturnsAsync(partner);
            var request = new SetPartnerPromoCodeLimitRequest
            {
                EndDate = DateTime.Now,
                Limit = 1
            };

            // Act
            var result = await _partnersController.SetPartnerPromoCodeLimitAsync(partnerId, request);

            // Assert
            result.Should().BeAssignableTo<NotFoundResult>();
        }

        [Fact]
        public async Task SetPartnerPromoCodeLimitAsync_PartnerIsNotActive_ReturnsBadRequest()
        {
            // Arrange
            var partnerId = Guid.Parse("aef47943-7aaf-44a1-ae21-05aa4948b165");
            Partner partner = new Partner
            {
                Name = "123",
                NumberIssuedPromoCodes = 2,
                IsActive = false
            };

            _partnersRepositoryMock.Setup(_ => _.GetByIdAsync(partnerId))
                .ReturnsAsync(partner);
            var request = new SetPartnerPromoCodeLimitRequest
            {
                EndDate = DateTime.Now,
                Limit = 1
            };

            // Act
            var result = await _partnersController.SetPartnerPromoCodeLimitAsync(partnerId, request);

            // Assert
            result.Should().BeAssignableTo<BadRequestObjectResult>();
        }

        [Fact]
        public async Task SetPartnerPromoCodeLimitAsync_LimitIsSetToPartner_NumberIssuedPromoCodesIsZero()
        {
            // Arrange
            var partnerId = Guid.Parse("aef47943-7aaf-44a1-ae21-05aa4948b165");
            var activeLimit = new PartnerPromoCodeLimit
            {
                PartnerId = partnerId,
                CreateDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(5),
                Limit = 15
            };
            var partner = new Partner
            {
                Id = partnerId,
                Name = "123",
                NumberIssuedPromoCodes = 2,
                IsActive = true,
                PartnerLimits = new List<PartnerPromoCodeLimit>() { activeLimit }
            };

            _partnersRepositoryMock.Setup(_ => _.GetByIdAsync(partnerId))
                .ReturnsAsync(partner);

            var request = new SetPartnerPromoCodeLimitRequest
            {
                EndDate = DateTime.Now.AddDays(5),
                Limit = 1
            };

            // Act
            var result = await _partnersController.SetPartnerPromoCodeLimitAsync(partnerId, request);
            result.Should().BeAssignableTo<CreatedAtActionResult>();
            partner.NumberIssuedPromoCodes.Should().Be(0);
        }

        [Fact]
        public async Task SetPartnerPromoCodeLimitAsync_LimitIsNotSetToPartner_NumberIssuedPromoCodesIsNotChanged()
        {
            // Arrange
            var partnerId = Guid.Parse("aef47943-7aaf-44a1-ae21-05aa4948b165");
            var promocodesCount = 2;
            var activeLimit = new PartnerPromoCodeLimit
            {
                PartnerId = partnerId,
                CreateDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(5),
                CancelDate = DateTime.Now.AddDays(-1),
                Limit = 15
            };
            var partner = new Partner
            {
                Id = partnerId,
                Name = "123",
                NumberIssuedPromoCodes = promocodesCount,
                IsActive = true,
                PartnerLimits = new List<PartnerPromoCodeLimit>() { activeLimit }
            };

            _partnersRepositoryMock.Setup(_ => _.GetByIdAsync(partnerId))
                .ReturnsAsync(partner);

            var request = new SetPartnerPromoCodeLimitRequest
            {
                EndDate = DateTime.Now.AddDays(5),
                Limit = 1
            };

            // Act
            var result = await _partnersController.SetPartnerPromoCodeLimitAsync(partnerId, request);
            result.Should().BeAssignableTo<CreatedAtActionResult>();
            partner.NumberIssuedPromoCodes.Should().Be(promocodesCount);
        }

        [Fact]
        public async Task SetPartnerPromoCodeLimitAsync_LimitIsSetToPartner_ResetPreviousLimit()
        {
            // Arrange
            var partnerId = Guid.Parse("aef47943-7aaf-44a1-ae21-05aa4948b165");
            var promocodesCount = 2;
            var activeLimitGuid = Guid.NewGuid();
            var activeLimit = new PartnerPromoCodeLimit
            {
                Id = activeLimitGuid,
                PartnerId = partnerId,
                CreateDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(5),
                Limit = 15
            };
            var partner = new Partner
            {
                Id = partnerId,
                Name = "123",
                NumberIssuedPromoCodes = promocodesCount,
                IsActive = true,
                PartnerLimits = new List<PartnerPromoCodeLimit>() { activeLimit }
            };

            _partnersRepositoryMock.Setup(_ => _.GetByIdAsync(partnerId))
                .ReturnsAsync(partner);

            var request = new SetPartnerPromoCodeLimitRequest
            {
                EndDate = DateTime.Now.AddDays(5),
                Limit = 1
            };

            // Act
            var result = await _partnersController.SetPartnerPromoCodeLimitAsync(partnerId, request);
            result.Should().BeAssignableTo<CreatedAtActionResult>();
            activeLimit.CancelDate.Should().NotBeNull();
        }

        [Fact]
        public async Task SetPartnerPromoCodeLimitAsync_PromocodeLimitIsNegative_ReturnsBadRequest()
        {
            // Arrange
            var partnerId = Guid.Parse("aef47943-7aaf-44a1-ae21-05aa4948b165");
            Partner partner = new Partner
            {
                Name = "123",
                NumberIssuedPromoCodes = 2,
                IsActive = true,
                PartnerLimits = new List<PartnerPromoCodeLimit>() {}
            };

            _partnersRepositoryMock.Setup(_ => _.GetByIdAsync(partnerId))
                .ReturnsAsync(partner);
            var request = new SetPartnerPromoCodeLimitRequest
            {
                EndDate = DateTime.Now,
                Limit = -1
            };

            // Act
            var result = await _partnersController.SetPartnerPromoCodeLimitAsync(partnerId, request);

            // Assert
            result.Should().BeAssignableTo<BadRequestObjectResult>();
        }

        [Fact]
        public async Task SetPartnerPromoCodeLimitAsync_LimitIsSetToPartner_SaveNewLimit()
        {
            // Arrange
            var partnerId = Guid.Parse("aef47943-7aaf-44a1-ae21-05aa4948b165");
            var activeLimit = new PartnerPromoCodeLimit
            {
                PartnerId = partnerId,
                CreateDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(5),
                Limit = 15
            };
            var partner = new Partner
            {
                Id = partnerId,
                Name = "123",
                NumberIssuedPromoCodes = 2,
                IsActive = true,
                PartnerLimits = new List<PartnerPromoCodeLimit>() { activeLimit }
            };

            _partnersRepositoryMock.Setup(_ => _.GetByIdAsync(partnerId))
                .ReturnsAsync(partner);

            var request = new SetPartnerPromoCodeLimitRequest
            {
                EndDate = DateTime.Now.AddDays(5),
                Limit = 1
            };

            // Act
            var result = await _partnersController.SetPartnerPromoCodeLimitAsync(partnerId, request);
            result.Should().BeAssignableTo<CreatedAtActionResult>();
            partner.NumberIssuedPromoCodes.Should().Be(0);
            _partnersRepositoryMock.Verify(repo => repo.UpdateAsync(partner), Times.Once);
        }
    }
}