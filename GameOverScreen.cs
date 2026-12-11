using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

class GameOverScreen
{
    private bool hasWon;
    private int score;
    private bool restartPressed;
    private bool menuPressed;
    public GameOverScreen()
    {
        hasWon = false;
        score = 0;
        restartPressed = false;
        menuPressed = false;
    }

    public void SetResult(bool hasWon, int score)
    {
        this.hasWon = hasWon;
        this.score = score;
    }
    public void Update(InputManager input)
    {
        restartPressed = input.IsKeyPressed(Keys.R);
        menuPressed = input.IsKeyPressed(Keys.Escape);
    }
    public bool IsRestartPressed()
    {
        return restartPressed;
    }
    public bool IsMenuPressed()
    {
    // TODO 3
    return menuPressed;
    }
    
    public void Draw(SpriteBatch spriteBatch, SpriteFont font, Texture2D pixel)
    {
        spriteBatch.Draw(pixel, new Rectangle(0, 0, 800, 600), Color.Black * 0.6f);

        string title = hasWon ? " YOU MADE IT " : " GAME OVER "; 
        Color titleColor = hasWon ? Color.Gold : Color.Red;
        float titleScale = 2f;
        float titleX = (800 - font.MeasureString(title).X * titleScale) / 2;
        spriteBatch.DrawString(font, title, new Vector2(titleX, 200), titleColor, 0f, Vector2.Zero, titleScale, SpriteEffects.None, 0f);

        string scoreText = " SCORE: " + score;
        float scoreX = (800 - font.MeasureString(scoreText).X) / 2;
        spriteBatch.DrawString(font, scoreText, new Vector2(scoreX, 300), Color.White);

        string controlsText = "R: play again  Esc: main menu";
        float controlsX = (800 - font.MeasureString(controlsText).X) / 2;
        spriteBatch.DrawString(font, controlsText, new Vector2(controlsX, 400), Color.White);

    }
}