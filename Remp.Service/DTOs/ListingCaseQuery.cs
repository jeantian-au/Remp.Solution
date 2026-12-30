using Remp.Models.Enums;
using Remp.Common.Pagination;

namespace Remp.Service.DTOs;

public class ListingCaseQuery : PaginationQuery
{
    public ListingCaseStatus? Status { get; set; }
    public PropertyType? PropertyType { get; set; }

}
