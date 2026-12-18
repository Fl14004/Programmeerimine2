using System.Collections.Generic;

namespace Projektijuhtimine.Application.Infrastructure.Paging
{
    public class PagedResult<T> : PagedResultBase
    {
        public IList<T> Results { get; set; }

        public static PagedResult<T> Empty() => new PagedResult<T>();

        public PagedResult()
        {
            Results = new List<T>();
        }
    }
}