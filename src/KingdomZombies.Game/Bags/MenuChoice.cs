using System;
using System.Collections.Generic;

namespace KingdomZombies.Game.Bags;

/// <summary>One line of the item menu: it does something at once, or opens more lines to choose from.</summary>
internal sealed record MenuChoice(string Text, Action? Run, IReadOnlyList<MenuChoice>? More = null);
