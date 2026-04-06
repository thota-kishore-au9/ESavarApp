using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESavarApp.Test.Base
{
    public abstract class BaseServiceTest<TService, TRepo>
        where TRepo : class
    {
        protected Mock<TRepo> RepoMock;
        protected TService Service;

        protected BaseServiceTest(Func<TRepo, TService> serviceFactory)
        {
            RepoMock = new Mock<TRepo>();
            Service = serviceFactory(RepoMock.Object);
        }
    }
}
