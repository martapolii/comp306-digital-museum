using DigitalMuseum.Data.Models;
using DigitalMuseum.Data.Repositories;

namespace DigitalMuseum.Data.DynamoDb;

// Sample exhibits and items for the DynamoDB tables: 6 exhibits (2 per subject) with 2 items each, 12 items in all.
// Each one is added only if its key is not taken yet, so running it again never duplicates or overwrites anything.
public static class SampleData
{
    private static readonly Exhibit[] Exhibits =
    [
        new() { Id = "ukrainian-cossacks", Name = "Ukrainian Cossacks", Subject = "History", Description = "The life, arms and symbols of the Cossacks of the Zaporozhian Sich." },
        new() { Id = "ottoman-empire", Name = "Ottoman Empire", Subject = "History", Description = "Art and objects from the court of the Ottoman sultans." },
        new() { Id = "insects", Name = "Insects", Subject = "Biology", Description = "Insects from around the world." },
        new() { Id = "dinosaurs", Name = "Dinosaurs", Subject = "Biology", Description = "Explore fossils from the Mesozoic Era." },
        new() { Id = "established-artists", Name = "Established Artists", Subject = "Art", Description = "Prints of well-known paintings by famous artists." },
        new() { Id = "emerging-artists", Name = "Emerging Artists", Subject = "Art", Description = "New work by student and local artists." }
    ];

    private static readonly ExhibitItem[] Items =
    [
        new() { ExhibitId = "ukrainian-cossacks", Id = "cossack-sabre", Title = "Cossack sabre", Description = "A curved sabre (shablia) of the kind carried by Cossack horsemen." },
        new() { ExhibitId = "ukrainian-cossacks", Id = "hetman-mace", Title = "Hetman's mace", Description = "A replica bulava, the mace that showed the authority of a Cossack hetman." },
        new() { ExhibitId = "ottoman-empire", Id = "sultan-tughra", Title = "Sultan's tughra", Description = "A copy of a tughra, the decorated calligraphic signature of an Ottoman sultan." },
        new() { ExhibitId = "ottoman-empire", Id = "iznik-tile", Title = "Iznik tile", Description = "A glazed tile in blue, turquoise and red, in the style made in Iznik in the 16th century." },
        new() { ExhibitId = "insects", Id = "atlas-moth", Title = "Atlas moth", Description = "One of the largest moths in the world, with wings over 20 cm across." },
        new() { ExhibitId = "insects", Id = "leafcutter-ants", Title = "Leafcutter ant colony", Description = "A model colony showing how leafcutter ants grow fungus on the leaves they collect." },
        new() { ExhibitId = "dinosaurs", Id = "trex-skull", Title = "Tyrannosaurus rex skull", Description = "A cast of a T. rex skull from the Late Cretaceous period." },
        new() { ExhibitId = "dinosaurs", Id = "triceratops-horn", Title = "Triceratops horn", Description = "A cast of a brow horn from Triceratops, a plant eater of the Late Cretaceous." },
        new() { ExhibitId = "established-artists", Id = "starry-night", Title = "The Starry Night (print)", Description = "A print of the 1889 painting by Vincent van Gogh." },
        new() { ExhibitId = "established-artists", Id = "water-lilies", Title = "Water Lilies (print)", Description = "A print from Claude Monet's series of paintings of his garden pond." },
        new() { ExhibitId = "emerging-artists", Id = "city-at-night", Title = "City at Night", Description = "An acrylic painting of a city skyline by a student artist." },
        new() { ExhibitId = "emerging-artists", Id = "clay-vessel", Title = "Clay Vessel", Description = "A hand-built ceramic vessel by a local artist." }
    ];

    public static async Task AddMissingAsync(IExhibitRepository exhibits, IExhibitItemRepository items)
    {
        foreach (var exhibit in Exhibits)
        {
            await exhibits.AddAsync(exhibit); // false (and nothing changes) if this exhibit is already there
        }

        foreach (var item in Items)
        {
            await items.AddAsync(item);
        }
    }
}
