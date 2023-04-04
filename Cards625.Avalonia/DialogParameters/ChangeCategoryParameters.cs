using System.Collections.Generic;
using Cards625.Core.Models;

namespace Cards625.Avalonia.DialogParameters;
public record ChangeCategoryParameters(IReadOnlyCollection<Category> Categories, Category LastCategory);