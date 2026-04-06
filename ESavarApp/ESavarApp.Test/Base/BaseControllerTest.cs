using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESavarApp.Test.Base
{
    public abstract class BaseControllerTest<TController, TService,TRepo>
        where TController : ControllerBase
           where TService : class
        where TRepo : class
    {
        protected Mock<TService> ServiceMock;
        protected Mock<TRepo> RepoMock;
        protected TController Controller;

        protected BaseControllerTest(Func<TService,TRepo, TController> controllerFactory)
        {
            RepoMock = new Mock<TRepo>();
            ServiceMock = new Mock<TService>();
            Controller = controllerFactory(ServiceMock.Object,RepoMock.Object);
        }
    }
}
