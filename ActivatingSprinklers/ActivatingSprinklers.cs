using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using StardewValley;
using StardewModdingAPI;
using StardewValley.Tools;

namespace ActivatingSprinklers
{
    public class ActivatingSprinklers : Mod
    {
        private ModConfig Config = null!;

        public override void Entry(IModHelper helper)
        {
            this.Config = helper.ReadConfig<ModConfig>();
            helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
        }
        private void OnUpdateTicked(object sender, EventArgs e)
        {
            if (Game1.currentLocation == null) return;
            DoAction();
        }
        private void DoAction()
        {
            if (Helper.Input.GetState(SButton.MouseRight) == SButtonState.Pressed)
            {
                Vector2 tile = Game1.currentCursorTile;
                if (Game1.currentLocation.objects.TryGetValue(tile, out StardewValley.Object check))
                {
                    string sprinklerName = check.name.ToLower();
                    if (sprinklerName.Contains("sprinkler"))
                    {
                        //Determines sprinkler type, adjusts radius from config
                        int sprinklerRadius;
                        if (sprinklerName.Contains("radioactive")) sprinklerRadius = this.Config.RadioactiveSprinklerRadius;
                        else if (sprinklerName.Contains("prismatic")) sprinklerRadius = this.Config.PrismaticSprinklerRadius;
                        else if (sprinklerName.Contains("cobalt")) sprinklerRadius = this.Config.CobaltSprinklerRadius;
                        else if (sprinklerName.Contains("iridium")) sprinklerRadius = this.Config.IridiumSprinklerRadius;
                        else if (sprinklerName.Contains("quality")) sprinklerRadius = this.Config.QualitySprinklerRadius;
                        else sprinklerRadius = this.Config.SprinklerRadius;

                        //Checks for pressure nozzle
                        if (check.heldObject.Value?.QualifiedItemId == "(O)915") sprinklerRadius += this.Config.PressureNozzleBonus;
                        sprinklerRadius = Math.Max(0, sprinklerRadius);
                        //Creates area that needs to be watered
                        List<Vector2> tileNeedWater = MakeVector2TileGrid(tile, sprinklerRadius);
                        //Waters the area specified
                        WateringCan waterCan = new WateringCan
                        {
                            WaterLeft = 100
                        };
                        float stamina = Game1.player.Stamina;
                        foreach (Vector2 waterTile in tileNeedWater)
                        {
                            waterCan.DoFunction(Game1.currentLocation, (int)(waterTile.X * Game1.tileSize), (int)(waterTile.Y * Game1.tileSize), 1, Game1.player);
                            waterCan.WaterLeft++;
                            Game1.player.Stamina = stamina;
                        }
                    }
                }
            }
        }
        //Gets a list of all tiles needed to be watered
        static List<Vector2> MakeVector2TileGrid(Vector2 origin, int size)
        {
            List<Vector2> grid = new List<Vector2>();
            //If it's a normal sprinkler, just water the four adjacent tiles around it
            if (size == 0)
            {
                grid.Add(new Vector2(origin.X + 1, origin.Y));
                grid.Add(new Vector2(origin.X - 1, origin.Y));
                grid.Add(new Vector2(origin.X, origin.Y + 1));
                grid.Add(new Vector2(origin.X, origin.Y - 1));
                return grid;
            }
            //Otherwise, create a square of tiles centered around selected tile to water
            for (int i = 0; i < 2 * size + 1; i++)
            {
                for (int j = 0; j < 2 * size + 1; j++)
                {
                    Vector2 newVec = new Vector2(origin.X - size, origin.Y - size);
                    newVec.X += (float)i;
                    newVec.Y += (float)j;
                    //Don't water the tile that the sprinkler's on
                    if (newVec.X == origin.X && newVec.Y == origin.Y) continue;
                    else grid.Add(newVec);
                }
            }
            return grid;
        }
    }
}