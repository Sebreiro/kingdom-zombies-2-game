using System.Collections.Generic;
using System.Globalization;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Weapons;

namespace KingdomZombies.Game.Bags;

/// <summary>Writes the tip the mouse shows over an item: the full name, the weight and what is in it or left of it.</summary>
internal static class ItemTip
{
    public static string Of(Item item)
    {
        ItemTemplate template = item.Template;
        CultureInfo plain = CultureInfo.InvariantCulture;
        List<string> lines =
        [
            item.Count > 1 ? $"{template.Name} x{item.Count}" : template.Name,
            string.Create(plain, $"{item.TotalWeight:0.00} kg"),
        ];
        if (template.Weapon is not null)
        {
            Item? magazine = WeaponAssembly.MagazineOf(item);
            string rounds = magazine is null ? "No magazine" : $"Magazine {magazine.Rounds.Count} of {magazine.Template.Magazine?.Capacity}";
            string chamber = item.IsJammed ? "jammed" : item.Chambered is null ? "chamber empty" : "one in the chamber";
            lines.Add($"{rounds}, {chamber}");
            lines.Add(string.Create(plain, $"Condition {item.Durability:0}%"));
        }

        if (template.Magazine is MagazineSpec spec)
        {
            string top = item.Rounds.Count > 0 ? $": {item.Rounds[^1].Name}" : "";
            lines.Add($"Rounds {item.Rounds.Count} of {spec.Capacity}{top}");
        }

        if (template.Armor is ArmorSpec armor)
        {
            lines.Add(string.Create(plain, $"Armor class {armor.ArmorClass}, durability {item.Durability:0} of {armor.Durability:0}"));
        }

        if (template.Medical is MedicalSpec medical)
        {
            lines.Add(string.Create(plain, $"Charges {item.Charges:0} of {medical.Charges:0}"));
        }

        if (template.Ammo is AmmoSpec ammo)
        {
            lines.Add(string.Create(plain, $"Damage {ammo.Damage:0}, penetration {ammo.Penetration:0}"));
        }

        return string.Join('\n', lines);
    }
}
