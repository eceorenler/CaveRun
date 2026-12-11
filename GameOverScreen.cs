using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

//screen the player see at the end of the gameplay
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
        return menuPressed;
    }

    public void Draw(SpriteBatch spriteBatch, PixelFont font, Texture2D pixel)
    {
        spriteBatch.Draw(pixel, new Rectangle(0, 0, 800, 600), Color.Black * 0.6f); //panel

        //different title and color for winning and losing
        string title = hasWon ? "YOU MADE IT" : "GAME OVER";
        Color titleColor = hasWon ? Color.Gold : Color.Red;
        float titleX = 400 - font.MeasureWidth(title, 3f) / 2;
        font.DrawString(spriteBatch, title, new Vector2(titleX, 200), 3f, titleColor);

        string scoreText = "SCORE: " + score;
        float scoreX = 400 - font.MeasureWidth(scoreText, 2f) / 2;
        font.DrawString(spriteBatch, scoreText, new Vector2(scoreX, 300), 2f, Color.White);

        string controlsText = "R: PLAY AGAIN   ESC: MAIN MENU";
        float controlsX = 400 - font.MeasureWidth(controlsText, 1f) / 2;
        font.DrawString(spriteBatch, controlsText, new Vector2(controlsX, 400), 1f, Color.White);
    }
}