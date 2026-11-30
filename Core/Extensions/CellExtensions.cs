namespace Modo.Core.Extensions;

public static class CellExtensions {
  /// <summary>Determines the element present at the given cell.</summary>
  public static Element Element(this Int32 cell) =>
    Grid.Element[cell];
}