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
    private AudioManager audioManager;

    private GameplayScreen gameplayScreen;
    private GameState currentState;

    private CharacterSelectScreen characterSelectScreen;
    private SpriteFont scoreFont;

    private PixelFont textFont;
    private PixelFont numberFont;

    private Background background;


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

        audioManager = new AudioManager(Content);
        audioManager.PlayMenuMusic();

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


        gameplayScreen = new GameplayScreen(pixel, groundY, textFont, numberFont, obstacleTypes, tileset, background, audioManager, Content.Load<Texture2D>("Enemies/tyrannosaurus-1"));

        
       

    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        inputManager.Update();

        if (currentState == GameState.CharacterSelect)
        {
            characterSelectScreen.Update(gameTime,inputManager);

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
                currentState = GameState.GameOver;
            }
            else if (gameplayScreen.HasWon())
            {
                audioManager.StopMusic();
                audioManager.PlayWin();
                currentState = GameState.Win;
            }
        }
        else if (currentState == GameState.GameOver || currentState == GameState.Win)
        {
            //for testing, until GameOverScreen is added
            if (inputManager.IsKeyPressed(Keys.R))
            {
                audioManager.PlayGameMusic();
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
            background.Draw(_spriteBatch);
            characterSelectScreen.Draw(_spriteBatch, pixel, textFont);
        }
        else
        {
            gameplayScreen.Draw(_spriteBatch);
        }


        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
