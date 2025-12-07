using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.Application.Common.Pagination
{
    public abstract record PaginationQuery
    {
        private int _pageSize = 50;

        public int PageSize 
        { get{ return _pageSize;  }
            set { _pageSize = value > _pageSize? _pageSize: value; } 
        }
        public int PageNumber { get; set; }
    }
}
