using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace CaveRun;

enum GameState
{
    MainMenu,
    CharacterSelect,
    Playing,
    Win,
    GameOver
}
public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private Texture2D pixel;
    private float groundY = 480;

    private InputManager inputManager;

    private GameplayScreen gameplayScreen;
    private GameState currentState;

    private CharacterSelectScreen characterSelectScreen;
    private SpriteFont scoreFont;

    private PixelFont textFont;
    private PixelFont numberFont;


    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);

        _graphics.PreferredBackBufferWidth = 800;
        _graphics.PreferredBackBufferHeight = 600;

        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        
    }

    protected override void Initialize()
    {
    

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        pixel = new Texture2D(GraphicsDevice, 1, 1); //for prototype
        pixel.SetData(new Color[] { Color.White });

        inputManager = new InputManager();

        characterSelectScreen = new CharacterSelectScreen(
            Content.Load<Texture2D>("Characters/caverman-2"),
            Content.Load<Texture2D>("Characters/girl-2"),
            Content.Load<Texture2D>("Characters/lion-2"),
            Content.Load<Texture2D>("Characters/egg-shell"));

        currentState = GameState.CharacterSelect; //since there is no main menu, for testing

        scoreFont = Content.Load<SpriteFont>("ScoreFont");
        textFont = new PixelFont(Content.Load<Texture2D>("Fonts/font-20x20"), 20, 20, ' ');
        numberFont = new PixelFont(Content.Load<Texture2D>("Fonts/font-number-40x40"), 40, 40, '0');
        

        Texture2D tileset = Content.Load<Texture2D>("Backgrounds/tileset-1");
        
        ObstacleType[] obstacleTypes = new ObstacleType[6];
        obstacleTypes[0] = new ObstacleType(tileset, new Rectangle(551, 150, 25, 42), 1, 1.5f, false, false, 30, 55); // tooth
        obstacleTypes[1] = new ObstacleType(Content.Load<Texture2D>("Items/57"), new Rectangle(0, 0, 38, 29), 1, 1.5f, false, false, 50, 40); // skull
        obstacleTypes[2] = new ObstacleType(Content.Load<Texture2D>("Enemies/turtle-2"), new Rectangle(0, 0, 60, 38), 5, 1.5f, false, false, 70, 45);
        obstacleTypes[3] = new ObstacleType(Content.Load<Texture2D>("Enemies/plant-1"), new Rectangle(0, 0, 135, 85), 6, 1f, false, true, 45, 55);
        obstacleTypes[4] = new ObstacleType(Content.Load<Texture2D>("Enemies/pterodactyl-2"), new Rectangle(126, 226, 126, 113), 2, 1f, true, true, 90, 40);
        obstacleTypes[5] = new ObstacleType(Content.Load<Texture2D>("Enemies/bat-1"), new Rectangle(0, 0, 51, 57), 2, 1.5f, true, false, 50, 45);
        
        gameplayScreen = new GameplayScreen(pixel, groundY, textFont, numberFont, obstacleTypes);

        
       

    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        inputManager.Update();

        if (currentState == GameState.CharacterSelect)
        {
            characterSelectScreen.Update(inputManager);

            if (characterSelectScreen.IsConfirmed())
            {
                gameplayScreen.Start(characterSelectScreen.GetSelectedCharacter());
                currentState = GameState.Playing;
            }
        }
        else if (currentState == GameState.Playing)
        {
            gameplayScreen.Update(gameTime, inputManager);

            if (gameplayScreen.IsGameOver())
            {
                currentState = GameState.GameOver;
            }
            else if (gameplayScreen.HasWon())              // c şıkkı: yeni
            {
                currentState = GameState.Win;
            }
        }
        else if (currentState == GameState.GameOver || currentState == GameState.Win)   // d şıkkı: bu satır değişti
        {
            //for testing, until GameOverScreen is added
            if (inputManager.IsKeyPressed(Keys.R))
            {
                gameplayScreen.Reset();
                currentState = GameState.Playing;
            }
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        if (currentState == GameState.GameOver)
        {
            GraphicsDevice.Clear(Color.DarkRed);
        }
        else if (currentState == GameState.Win)
        {
            GraphicsDevice.Clear(Color.DarkGreen); //testing
        }
        else
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);
        }

        

        _spriteBatch.Begin(samplerState: SamplerState.PointClamp); //for resizing properly
        
        if (currentState == GameState.CharacterSelect)
        {
            characterSelectScreen.Draw(_spriteBatch, pixel);
        }
        else
        {
            gameplayScreen.Draw(_spriteBatch);
        }


        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
