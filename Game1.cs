using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace CaveRun;

enum GameState //screens of the game
{
    MainMenu,
    CharacterSelect,
    Playing,
    Win,
    GameOver
}
public class Game1 : Game //main class: it loads everything
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private Texture2D pixel;
    private float groundY = 480;

    private InputManager inputManager;
    private AudioManager audioManager;

    private GameplayScreen gameplayScreen;
    private GameState currentState;

    private CharacterSelectScreen characterSelectScreen;

    private PixelFont textFont;
    private PixelFont numberFont;

    private Background background;

    private TitleScreen titleScreen;
    private GameOverScreen gameOverScreen;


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

        pixel = new Texture2D(GraphicsDevice, 1, 1); //1x1 white texture, we stretch and color it to draw boxes and panels
        pixel.SetData(new Color[] { Color.White });

        inputManager = new InputManager();

        audioManager = new AudioManager(Content);
        audioManager.PlayMenuMusic();

        characterSelectScreen = new CharacterSelectScreen(
            Content.Load<Texture2D>("Characters/caverman-2"),
            Content.Load<Texture2D>("Characters/girl-2"),
            Content.Load<Texture2D>("Characters/lion-2"),
            Content.Load<Texture2D>("Characters/egg-shell"));

        titleScreen = new TitleScreen();
        gameOverScreen = new GameOverScreen();
        currentState = GameState.MainMenu;

        textFont = new PixelFont(Content.Load<Texture2D>("Fonts/font-20x20"), 20, 20, 16, ' ');
        numberFont = new PixelFont(Content.Load<Texture2D>("Fonts/font-number-40x40"), 40, 40, 36, '0');


        Texture2D tileset = Content.Load<Texture2D>("Backgrounds/tileset-1");


        // obstacle types: texture, first frame, frame count, scale, flying, flipped, hitbox width, hitbox height
        ObstacleType[] obstacleTypes = new ObstacleType[6];
        obstacleTypes[0] = new ObstacleType(tileset, new Rectangle(551, 150, 25, 42), 1, 2f, false, false, 40, 75); // tooth
        obstacleTypes[1] = new ObstacleType(Content.Load<Texture2D>("Items/57"), new Rectangle(0, 0, 38, 29), 1, 2f, false, false, 68, 52); // skull
        obstacleTypes[2] = new ObstacleType(Content.Load<Texture2D>("Enemies/turtle-2"), new Rectangle(0, 0, 60, 38), 5, 2f, false, false, 95, 60);
        obstacleTypes[3] = new ObstacleType(Content.Load<Texture2D>("Enemies/plant-1"), new Rectangle(0, 0, 135, 85), 6, 1.5f, false, true, 60, 75);
        obstacleTypes[4] = new ObstacleType(Content.Load<Texture2D>("Enemies/pterodactyl-2"), new Rectangle(126, 226, 126, 113), 2, 1.5f, true, true, 120, 55);
        obstacleTypes[5] = new ObstacleType(Content.Load<Texture2D>("Enemies/bat-1"), new Rectangle(0, 0, 51, 57), 2, 2f, true, false, 65, 60);


        background = new Background(
        Content.Load<Texture2D>("Backgrounds/sky-1"),
        Content.Load<Texture2D>("Backgrounds/mountain-1"),
        Content.Load<Texture2D>("Backgrounds/forest-1"));


        gameplayScreen = new GameplayScreen(pixel, groundY, textFont, numberFont, obstacleTypes, tileset, background, audioManager, Content.Load<Texture2D>("Enemies/tyrannosaurus-1"), Content.Load<Texture2D>("Items/39"));




    }

    protected override void Update(GameTime gameTime) //every screen checks its own keys and decides which screen comes next
    {
        inputManager.Update();

        if (currentState == GameState.MainMenu)
        {
            titleScreen.Update(inputManager);

            if (titleScreen.IsStartPressed())
            {
                audioManager.PlayMenuConfirm();
                characterSelectScreen.Reset(); //so it does not start the game
                currentState = GameState.CharacterSelect;
            }

            //esc on the main menu closes the game
            if (inputManager.IsKeyPressed(Keys.Escape))
            {
                Exit();
            }
        }
        else if (currentState == GameState.CharacterSelect)
        {
            characterSelectScreen.Update(gameTime, inputManager);

            if (inputManager.IsKeyPressed(Keys.Left) || inputManager.IsKeyPressed(Keys.Right))
            {
                audioManager.PlayMenuMove();
            }

            if (characterSelectScreen.IsConfirmed())
            {
                audioManager.PlayMenuConfirm();
                audioManager.PlayGameMusic();
                gameplayScreen.Start(characterSelectScreen.GetSelectedCharacter());
                currentState = GameState.Playing;
            }

            //back to the main menu
            if (inputManager.IsKeyPressed(Keys.Escape))
            {
                currentState = GameState.MainMenu;
            }
        }
        else if (currentState == GameState.Playing)
        {
            gameplayScreen.Update(gameTime, inputManager);

            if (gameplayScreen.IsGameOver())
            {
                audioManager.StopMusic();
                audioManager.PlayHit();
                audioManager.PlayRoar();
                audioManager.PlayLose();
                gameOverScreen.SetResult(false, gameplayScreen.GetScore());
                currentState = GameState.GameOver;
            }
            else if (gameplayScreen.HasWon())
            {
                audioManager.StopMusic();
                audioManager.PlayWin();
                gameOverScreen.SetResult(true, gameplayScreen.GetScore());
                currentState = GameState.Win;
            }

            //leave the run and go to the main menu
            if (inputManager.IsKeyPressed(Keys.Escape))
            {
                audioManager.PlayMenuMusic();
                currentState = GameState.MainMenu;
            }
        }
        else if (currentState == GameState.GameOver || currentState == GameState.Win)
        {
            gameOverScreen.Update(inputManager);

            if (gameOverScreen.IsRestartPressed())
            {
                audioManager.PlayGameMusic();
                gameplayScreen.Reset();
                currentState = GameState.Playing;
            }

            if (gameOverScreen.IsMenuPressed())
            {
                audioManager.PlayMenuMusic();
                currentState = GameState.MainMenu;
            }
        }

        base.Update(gameTime);
    }
    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        _spriteBatch.Begin(samplerState: SamplerState.PointClamp); // keeps pixel art sharp when scaled

        if (currentState == GameState.MainMenu)
        {
            background.Draw(_spriteBatch);
            titleScreen.Draw(_spriteBatch, textFont);
        }
        else if (currentState == GameState.CharacterSelect)
        {
            background.Draw(_spriteBatch);
            characterSelectScreen.Draw(_spriteBatch, pixel, textFont);
        }
        else
        {
            gameplayScreen.Draw(_spriteBatch);

            // result panel on top of the frozen game
            if (currentState == GameState.GameOver || currentState == GameState.Win)
            {
                gameOverScreen.Draw(_spriteBatch, textFont, pixel);
            }
        }

        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
