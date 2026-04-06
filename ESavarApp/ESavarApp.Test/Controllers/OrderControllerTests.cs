using ESavarApp.API.Controllers;
using ESavarApp.BusinessLogic.Contracts;
using ESavarApp.BusinessLogic.Implimentation;
using ESavarApp.Models;
using ESavarApp.Test.Base;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace ESavarApp.Test.Controllers
{
    public class OrderControllerTests
     : BaseControllerTest<OrderController, IOrderService,IOrderRepository>
    {
        public OrderControllerTests()
            : base((service,repo) => new OrderController(repo,service))
        {
        }

        [Fact]
        public async Task Get_ReturnsOk_WhenOrderExists()
        {
            ServiceMock.Setup(s => s.GetByIdAsync(1))
                       .ReturnsAsync(new Order());

            var result = await Controller.GetByIdAsync(1);

            ControllerTestHelper.AssertOk(result);
        }

        [Fact]
        public async Task Get_ReturnsNotFound_WhenOrderMissing()
        {
            ServiceMock.Setup(s => s.GetByIdAsync(1))
                       .ReturnsAsync((Order?)null);

            var result = await Controller.GetByIdAsync(1);

            ControllerTestHelper.AssertNotFound(result);
        }

        [Fact]
        public async Task Get_ReturnsBadRequest_WhenInvalidId()
        {
            var result = await Controller.GetByIdAsync(0);

            ControllerTestHelper.AssertBadRequest(result);
        }
    }
}
