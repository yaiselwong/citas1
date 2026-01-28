using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Citas1.Shared.Response
{
    public class ApiErrorResponse
    {
        public int Status { get; set; }
        public string Title { get; set; } = default!;
        public string Detail { get; set; } = default!;
    }
}
