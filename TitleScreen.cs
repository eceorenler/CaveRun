using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

//main menu: game title & press enter
class TitleScreen
{
    private bool startPressed;
    public TitleScreen()
    {
        startPressed = false;
    }

    public void Update(InputManager input)
    {
        startPressed = input.IsKeyPressed(Keys.Enter);
    }

    //Game1 checks this to go to the character select screen
    public bool IsStartPressed()
    {
        return startPressed;

    }

    public void Draw(SpriteBatch spriteBatch, PixelFont font)
    {
        string title = "CAVE RUN"; //big title
        float titleX = 400 - font.MeasureWidth(title, 4f) / 2;
        font.DrawString(spriteBatch, title, new Vector2(titleX, 180), 4f, Color.White);

        string prompt = "PRESS ENTER TO START";
        float promptX = 400 - font.MeasureWidth(prompt, 1f) / 2;
        font.DrawString(spriteBatch, prompt, new Vector2(promptX, 330), 1f, Color.White);
    }
}