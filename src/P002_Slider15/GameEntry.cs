using System.Diagnostics;
using System.Globalization;

using Arch.Core;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

using P002_Slider15.Components;

namespace P002_Slider15;

internal sealed class GameEntry : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch? _spriteBatch;
    private Texture2D? _pixel;
    private SpriteFont? _font;
    private int _windowXOffset;
    private int _windowYOffset;
    private readonly World _world;

    private Vector2 ScreenCenter => new(GraphicsDevice.Viewport.Width / 2f, GraphicsDevice.Viewport.Height / 2f);

    public GameEntry()
    {
        Window.Title = "Slider 15 Puzzle";
        Window.AllowUserResizing = true;

        _graphics = new GraphicsDeviceManager(this);
        _graphics.PreferredBackBufferWidth = Globals.WINDOW_WIDTH;
        _graphics.PreferredBackBufferHeight = Globals.WINDOW_HEIGHT;
        Content.RootDirectory = "Assets";

        _world = World.Create();

        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        var display = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;

        _windowXOffset = (display.Width - _graphics.PreferredBackBufferWidth) / 2;
        _windowYOffset = (display.Height - _graphics.PreferredBackBufferHeight) / 2;

        Window.Position = new Point(
            _windowXOffset,
            _windowYOffset
        );

        int r, c;
        for (int i = 0; i < 15; i++)
        {
            r = i / Globals.BOARD_SIZE;
            c = i % Globals.BOARD_SIZE;
            Debug.WriteLine("row: {0}, column: {1}", r, c);
            Debug.WriteLine("[{0}]: Label: {1}", i, i + 1);
            TileFactory.Create(_world, i + 1, r, c);
        }

        base.Initialize();
    }
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _pixel = new Texture2D(_graphics.GraphicsDevice, 1, 1)
        {
            Name = "Pixel"
        };
        _pixel.SetData(new[] { Color.White });
        _font = Content.Load<SpriteFont>("Fonts/Montreal");
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Coral);

        // Board Placement
        Viewport viewport = GraphicsDevice.Viewport;
        int boardWidth = Globals.BOARD_SIZE * Globals.TILE_SIZE;
        int boardHeight = Globals.BOARD_SIZE * Globals.TILE_SIZE;

        int boardOffsetX = (viewport.Width - boardWidth) / 2;
        int boardOffsetY = (viewport.Height - boardHeight) / 2;

        // Cell padding and border
        int padding = 4;        // Gap around each tile (total spacing between neighbors = 2 * padding)
        int borderThickness = 3; // Inside border width

        // Matrix boardTransform = Matrix.CreateTranslation(boardOffsetX, boardOffsetY, 0f);
        // _spriteBatch?.Begin(transformMatrix: boardTransform);
        _spriteBatch?.Begin();

        _world.Query(TileFactory.Query, (ref GridPosition pos, ref TileNumber tile) =>
        {
            int cellX = boardOffsetX + pos.ColumnIndex * Globals.TILE_SIZE;
            int cellY = boardOffsetY + pos.RowIndex * Globals.TILE_SIZE;

            // Outer tile bounds after padding
            Rectangle outer = new Rectangle(
                cellX + padding,
                cellY + padding,
                Globals.TILE_SIZE - padding * 2,
                Globals.TILE_SIZE - padding * 2
            );

            // Inner fill bounds after border
            Rectangle inner = new Rectangle(
                outer.X + borderThickness,
                outer.Y + borderThickness,
                Math.Max(0, outer.Width - borderThickness * 2),
                Math.Max(0, outer.Height - borderThickness * 2)
            );

            // 1. Border 
            Color borderColor = Color.DarkSlateGray;
            _spriteBatch?.Draw(_pixel, new Rectangle(outer.X, outer.Bottom - borderThickness, outer.Width, borderThickness), borderColor); // Bottom
            _spriteBatch?.Draw(_pixel, new Rectangle(outer.Right - borderThickness, outer.Y + borderThickness, borderThickness, Math.Max(0, outer.Height - borderThickness * 2)), borderColor); // Right

            // 2. Tile fill
            _spriteBatch?.Draw(_pixel, inner, Color.Gold);

            // 3. Centred label inside the padded/bordered tile
            string label = tile.Value.ToString(CultureInfo.InvariantCulture);
            Vector2 textSize = _font?.MeasureString(label) ?? Vector2.Zero;
            Vector2 textPosition = new Vector2(
                inner.X + (inner.Width - textSize.X) / 2f,
                inner.Y + (inner.Height - textSize.Y) / 2f
            );
            _spriteBatch?.DrawString(_font, label, textPosition, Color.Black);
        });

        _spriteBatch?.End();

        base.Draw(gameTime);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _graphics?.Dispose();
            _spriteBatch?.Dispose();
            _pixel?.Dispose();
            _world.Dispose();
        }
        base.Dispose(disposing);
    }
}