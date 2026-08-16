using System;
using System.Threading;
using System.Threading.Tasks;
using InventoryService.Application.DTOs;
using InventoryService.Application.Interfaces;
using InventoryService.Application.Services;
using InventoryService.Domain.Entities;
using InventoryService.Domain.Exceptions;
using Moq;
using Xunit;

namespace InventoryService.Application.Tests
{
    public class InventoryItemServiceTests
    {
        private readonly Mock<IInventoryItemRepository> _repositoryMock;
        private readonly InventoryItemService _sut;

        public InventoryItemServiceTests()
        {
            _repositoryMock = new Mock<IInventoryItemRepository>();
            _sut = new InventoryItemService(_repositoryMock.Object);
        }

        [Fact]
        public async Task CreateAsync_ValidRequest_AddsItemAndReturnsResponse()
        {
            var request = new CreateItemRequest { ItemName = "Widget", Category = "Tools", Quantity = 10 };

            var result = await _sut.CreateAsync(request, CancellationToken.None);

            Assert.Equal("Widget", result.ItemName);
            Assert.Equal(10, result.Quantity);
            Assert.True(result.IsActive);
            _repositoryMock.Verify(r => r.AddAsync(It.IsAny<InventoryItem>(), It.IsAny<CancellationToken>()), Times.Once);
            _repositoryMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_NegativeQuantity_ThrowsArgumentException()
        {
            var request = new CreateItemRequest { ItemName = "Widget", Quantity = -1 };

            await Assert.ThrowsAsync<ArgumentException>(() => _sut.CreateAsync(request, CancellationToken.None));
        }

        [Fact]
        public async Task GetByIdAsync_ItemExists_ReturnsResponse()
        {
            var item = InventoryItem.Create("Bolt", "Hardware", 50);
            _repositoryMock.Setup(r => r.GetByIdAsync(item.ItemId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(item);

            var result = await _sut.GetByIdAsync(item.ItemId, CancellationToken.None);

            Assert.Equal(item.ItemId, result.ItemId);
            Assert.Equal("Bolt", result.ItemName);
        }

        [Fact]
        public async Task GetByIdAsync_ItemMissing_ThrowsNotFoundException()
        {
            _repositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((InventoryItem?)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetByIdAsync(Guid.NewGuid(), CancellationToken.None));
        }

        [Fact]
        public async Task UpdateAsync_ItemExists_UpdatesAndReturnsResponse()
        {
            var item = InventoryItem.Create("Bolt", "Hardware", 50);
            _repositoryMock.Setup(r => r.GetByIdAsync(item.ItemId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(item);

            var request = new UpdateItemRequest { ItemName = "Bolt v2", Category = "Hardware", Quantity = 75, IsActive = true };

            var result = await _sut.UpdateAsync(item.ItemId, request, CancellationToken.None);

            Assert.Equal("Bolt v2", result.ItemName);
            Assert.Equal(75, result.Quantity);
            _repositoryMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ItemMissing_ThrowsNotFoundException()
        {
            _repositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((InventoryItem?)null);

            var request = new UpdateItemRequest { ItemName = "X", Quantity = 1 };

            await Assert.ThrowsAsync<NotFoundException>(() => _sut.UpdateAsync(Guid.NewGuid(), request, CancellationToken.None));
        }

        [Fact]
        public async Task SoftDeleteAsync_ItemExists_SetsIsActiveFalse()
        {
            var item = InventoryItem.Create("Bolt", "Hardware", 50);
            _repositoryMock.Setup(r => r.GetByIdAsync(item.ItemId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(item);

            await _sut.SoftDeleteAsync(item.ItemId, CancellationToken.None);

            Assert.False(item.IsActive);
            _repositoryMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task SoftDeleteAsync_ItemMissing_ThrowsNotFoundException()
        {
            _repositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((InventoryItem?)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _sut.SoftDeleteAsync(Guid.NewGuid(), CancellationToken.None));
        }

        [Fact]
        public async Task ListAsync_NoPagingParams_ReturnsAllWithoutSkipTake()
        {
            _repositoryMock.Setup(r => r.GetPagedAsync(null, null, null, null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PagedQueryResult
                {
                    Items = new() { InventoryItem.Create("A", null, 1), InventoryItem.Create("B", null, 2) },
                    TotalCount = 2
                });

            var result = await _sut.ListAsync(new ListItemsQuery(), CancellationToken.None);

            Assert.Equal(2, result.TotalCount);
            Assert.Equal(2, result.Items.Count);
        }
    }
}
