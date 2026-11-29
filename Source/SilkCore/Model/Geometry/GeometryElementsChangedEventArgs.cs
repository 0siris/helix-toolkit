using System.ComponentModel;

namespace HelixToolkit.SharpDX.Core;

/// <summary>
///     Property change of a geometry buffer that names the changed elements. Listeners that do not know this type treat
///     it as a change of the whole buffer.
/// </summary>
/// <param name="propertyName">
///     <see cref="Geometry3D.VertexBuffer" /> for positions and the other vertex values,
///     <see cref="Geometry3D.Colors" /> for vertex colors, or <see cref="Geometry3D.TriangleBuffer" /> for triangles.
/// </param>
/// <param name="elements">Indices of the changed vertices or triangles; the caller hands over the array.</param>
public sealed class GeometryElementsChangedEventArgs(string propertyName, int[] elements)
    : PropertyChangedEventArgs(propertyName) {
    /// <summary>
    ///     Gets the indices of the changed vertices or triangles, in no particular order and possibly repeated.
    /// </summary>
    public IReadOnlyList<int> Elements { get; } = elements;
}
