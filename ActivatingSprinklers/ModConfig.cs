namespace ActivatingSprinklers
{
    /// <summary>The mod configuration model.</summary>
    public sealed class ModConfig
    {
        /// <summary>The watering radius for a regular Sprinkler (0 = 4 adjacent tiles, 1 = 3x3, 2 = 5x5, etc.).</summary>
        public int SprinklerRadius { get; set; } = 0;

        /// <summary>The watering radius for a Quality Sprinkler (1 = 3x3, 2 = 5x5, etc.).</summary>
        public int QualitySprinklerRadius { get; set; } = 1;

        /// <summary>The watering radius for an Iridium Sprinkler (2 = 5x5, 3 = 7x7, etc.).</summary>
        public int IridiumSprinklerRadius { get; set; } = 2;

        /// <summary>The watering radius for a Cobalt Sprinkler.</summary>
        public int CobaltSprinklerRadius { get; set; } = 3;

        /// <summary>The watering radius for a Prismatic Sprinkler.</summary>
        public int PrismaticSprinklerRadius { get; set; } = 4;

        /// <summary>The watering radius for a Radioactive Sprinkler.</summary>
        public int RadioactiveSprinklerRadius { get; set; } = 5;

        /// <summary>The extra radius added when a Pressure Nozzle is attached to a sprinkler.</summary>
        public int PressureNozzleBonus { get; set; } = 1;
    }
}
