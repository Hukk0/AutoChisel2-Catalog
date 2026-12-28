using System;
using System.Collections.Generic;
namespace AutomaticChiselling;
public sealed class ModelExtras
{
    /// <summary>Colour → block, as the player (or a palette) assigned them.</summary>
    public MaterialMapping Current;

    /// <summary>The blocks the model came with: a copy from the world, an imported schematic.</summary>
    public MaterialMapping Original;

    /// <summary>Per material: switched off or replaced by another block.</summary>
    public MaterialRuleSet Rules;

    /// <summary>Id in the online catalog of a model downloaded from there, else null.</summary>
    public string CatalogId;

    public bool IsEmpty => (Current == null || Current.IsEmpty) && (Original == null || Original.IsEmpty) && (Rules == null || Rules.IsEmpty) && string.IsNullOrEmpty(CatalogId);

    public ModelExtras Clone()
    {
        return new ModelExtras
        {
            Current = Current?.Clone(),
            Original = Original?.Clone(),
            Rules = Rules?.Clone(),
            CatalogId = CatalogId
        };
    }
}
