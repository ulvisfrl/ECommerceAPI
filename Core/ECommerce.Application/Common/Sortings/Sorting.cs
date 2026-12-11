using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Common.Sortings
{
    public class Sorting
    {
        public string? SortBy { get; set; } = "name";
        public bool IsDescending { get; set; } = false;
    }
}
