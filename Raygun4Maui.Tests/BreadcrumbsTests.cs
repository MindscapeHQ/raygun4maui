using Mindscape.Raygun4Net;
using Mindscape.Raygun4Net.Breadcrumbs;
using Xunit;

namespace Raygun4Maui.Tests
{
    public class BreadcrumbsTests
    {
        [Fact]
        public void Record_RoundTripsThroughInMemoryStorage()
        {
            // AddRaygun wires an InMemoryBreadcrumbStorage in as the global store
            RaygunBreadcrumbs.Storage = new InMemoryBreadcrumbStorage();
            RaygunBreadcrumbs.Clear();

            RaygunBreadcrumbs.Record("First breadcrumb");
            RaygunBreadcrumbs.Record(new RaygunBreadcrumb
            {
                Message = "Second breadcrumb",
                Type = "navigation"
            });

            var breadcrumbs = RaygunBreadcrumbs.ToList();

            Assert.Equal(2, breadcrumbs.Count);
            Assert.Equal("First breadcrumb", breadcrumbs[0].Message);
            Assert.Equal("Second breadcrumb", breadcrumbs[1].Message);
            Assert.Equal("navigation", breadcrumbs[1].Type);

            RaygunBreadcrumbs.Clear();
            Assert.Empty(RaygunBreadcrumbs.ToList());
        }
    }
}
