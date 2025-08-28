using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using PokemonBot_sample.Models;

namespace PokemonBot_sample.Services
{
    public class ImageService
    {
        private readonly HttpClient _httpClient;

        public ImageService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<string> CreateBattleImage(Pokemon playerPokemon, Pokemon opponentPokemon)
        {
            try
            {
                // Dimensions
                int width = 480;
                int height = 320;

                // Load background
                // For now, creating a simple one.
                using var image = new Image<Rgba32>(width, height);
                image.Mutate(ctx => ctx.BackgroundColor(Color.White));
                image.Mutate(ctx => ctx.Fill(Color.LightSkyBlue, new Rectangle(0, 0, width, height / 2)));
                image.Mutate(ctx => ctx.Fill(Color.LightGreen, new Rectangle(0, height / 2, width, height / 2)));


                // Load pokemon sprites
                // Note: PokeAPI doesn't have reliable back sprites for all pokemon in the same style.
                // Using front sprites for both for consistency.
                var opponentSpriteUrl = opponentPokemon.ImageUrl;
                var playerSpriteUrl = $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/back/{playerPokemon.Id}.png";

                var opponentSpriteBytes = await _httpClient.GetByteArrayAsync(opponentSpriteUrl);
                var playerSpriteBytes = await _httpClient.GetByteArrayAsync(playerSpriteUrl);

                using var opponentSprite = Image.Load(opponentSpriteBytes);
                using var playerSprite = Image.Load(playerSpriteBytes);

                // Resize sprites
                opponentSprite.Mutate(ctx => ctx.Resize(160, 160));
                playerSprite.Mutate(ctx => ctx.Resize(160, 160));

                // Composite images
                image.Mutate(ctx => ctx
                    .DrawImage(opponentSprite, new Point(width - 180, 40), 1)
                    .DrawImage(playerSprite, new Point(20, height - 170), 1)
                );

                // Save to a temporary file
                var tempPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.png");
                await image.SaveAsync(tempPath);
                return tempPath;
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine($"Error creating battle image: {ex.Message}");
                return null;
            }
        }
    }
}
