using System.ComponentModel.DataAnnotations;
using CivicConnect.Models.Contracts;

namespace CivicConnect.Models.ViewModels.Common;

// ViewModel for sorting options in a list or table. Includes algorithm, key, and order.
public sealed class SortOptionsVm
{
    [Display(Name = "Algorithm")]
    public SortAlgorithm Algorithm { get; set; } = SortAlgorithm.Bubble;

    [Display(Name = "Sort by")]
    public SortKey Key { get; set; } = SortKey.CreatedAt;

    [Display(Name = "Descending")]
    public bool Descending { get; set; }
}