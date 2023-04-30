using System.Collections.Generic;
using Cards625.Core.Models;

namespace Cards625.Avalonia.DialogParameters;
public record AddCardParameters(bool IsOnline, IReadOnlyCollection<Category> Categories, Category CurrentCategory);