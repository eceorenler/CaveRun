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

        characterSelectScreen = new CharacterSelectScreen();
        currentState = GameState.CharacterSelect; //since there is no main menu, for testing

        scoreFont = Content.Load<SpriteFont>("ScoreFont");
        textFont = new PixelFont(Content.Load<Texture2D>("Fonts/font-20x20"), 20, 20, ' ');
        numberFont = new PixelFont(Content.Load<Texture2D>("Fonts/font-number-40x40"), 40, 40, '0');
        
        gameplayScreen = new GameplayScreen(pixel, groundY, textFont, numberFont);

        
       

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

        

        _spriteBatch.Begin();
        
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
