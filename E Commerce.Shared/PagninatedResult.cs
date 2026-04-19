using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Shared
{
    public class PagninatedResult <Tentity>
    {
        public PagninatedResult(int pageIndex, int pageSize, int count, IEnumerable<Tentity> data)
        {
            PageIndex=pageIndex;
            PageSize=pageSize;
            Count=count;
            Data=data;
        }

        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int Count { get; set; }
        public IEnumerable<Tentity> Data { get; set; } = [];

    }
}
