namespace Modo.Core.Extensions;

public static class DiggableExtensions {
  extension(Diggable dig)
  {
    /// <summary>Determines the cell number that this <see cref="Diggable"/> is targeting.</summary>
    /// <remarks>
    /// Unlike <see cref="Diggable.GetCell"/>, works before <see cref="Diggable.OnSpawn"/> has run.
    /// </remarks>
    public Int32 Cell() {
      // Diggable's GetCell simply returns its cached cell number, so it's a bit more performant than calling
      // Grid.PostToCell every time.
      return dig.GetCell() is var cell and >= 0 ? cell : Grid.PosToCell(dig);
    }

    /// <summary>Determines the element in the cell that this <see cref="Diggable"/> targets.</summary>
    /// <remarks>
    /// Unlike <see cref="Diggable.GetTargetElement"/>, works before <see cref="Diggable.OnSpawn"/> has run.
    /// </remarks>
    public Element Element() => 
      Grid.Element[dig.Cell()];

    /// <summary>Determines whether the target of this <see cref="Diggable"/> is Neutronium.</summary>
    public Boolean IsNeutronium() =>
      dig.Element().IsNeutronium();
  }

}