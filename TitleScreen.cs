using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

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
    public bool IsStartPressed()
    {
        return startPressed;
    
    }
    
    public void Draw(SpriteBatch spriteBatch, SpriteFont font)
    {
        
        string title = "CAVE RUN";
        float titleX = (800 - font.MeasureString(title).X * 3f) / 2;
        spriteBatch.DrawString(font, title, new Vector2(titleX, 180), Color.White, 0f, Vector2.Zero, 3f, SpriteEffects.None, 0f);
        
        string prompt = "Press Enter to start";
        float promptX = (800 - font.MeasureString(prompt).X) / 2;
        spriteBatch.DrawString(font, prompt, new Vector2(promptX, 330), Color.White);
    }
}