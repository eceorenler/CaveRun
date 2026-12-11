using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

class CharacterSelectScreen
{
    private CharacterData[] characters;
    private int selectedIndex;
    private bool isConfirmed;
    private Animation idleAnimation;

   public CharacterSelectScreen(Texture2D cavemanTexture, Texture2D girlTexture, Texture2D lionTexture, Texture2D eggTexture)
    {
        characters = new CharacterData[4];

        
        characters[0] = new CharacterData("Caveman", Color.Orange,  cavemanTexture, 97,  71, 7, 17, 21);
        characters[1] = new CharacterData("Girl",    Color.HotPink, girlTexture,    99,  74, 5, 14, 18);
        characters[2] = new CharacterData("Lion",    Color.Gold,    lionTexture,    120, 83, 5, 14, 18);
        characters[3] = new CharacterData("Egg",     Color.White,   eggTexture,     107, 71, 5, 14, 18);

        selectedIndex = 0;
        isConfirmed = false;

        idleAnimation = new Animation(0, 6, 0.12f); //idle frames

    }

    public void Update(GameTime gameTime, InputManager input)
    {
        idleAnimation.Update(gameTime);

        if (input.IsKeyPressed(Keys.Right))
        {
            selectedIndex++;

            if(selectedIndex >= characters.Length)
            {
                selectedIndex = 0;
            }
        }

        if (input.IsKeyPressed(Keys.Left))
        {
            selectedIndex--;

            if (selectedIndex < 0)
            {
                selectedIndex = characters.Length - 1;
            }

        }

        if (input.IsKeyPressed(Keys.Enter))
        {
            isConfirmed = true;
        }

        
    }

    public bool IsConfirmed()
    {
        return isConfirmed;
    }

    public CharacterData GetSelectedCharacter()
    {
        return characters[selectedIndex];
    }

    public void Reset()
    {
        isConfirmed = false;
    }
    
    public void Draw(SpriteBatch spriteBatch, Texture2D pixel, PixelFont font)
    {
        string title = "CHOOSE YOUR CHARACTER";
        font.DrawString(spriteBatch, title, new Vector2(400 - font.MeasureWidth(title, 1f) / 2, 120), 1f, Color.White);

        int boxWidth = 160;
        int boxHeight = 180;
        int gap = 20;
        int startX = (800 - (4 * boxWidth + 3 * gap)) / 2;
        int y = 190;
        float scale = 1.5f;

        for (int i = 0; i < characters.Length; i++)
        {
            int x = startX + i * (boxWidth + gap);

            if (i == selectedIndex)
            {
                //background frame
                spriteBatch.Draw(pixel, new Rectangle(x - 6, y - 6, boxWidth + 12, boxHeight + 12), Color.Yellow);
            }

            spriteBatch.Draw(pixel, new Rectangle(x, y, boxWidth, boxHeight), Color.Black * 0.5f);
            //only the selected character moves
            int frame = 0;
            if (i == selectedIndex)
            {
                frame = idleAnimation.GetFrame();
            }

            //character in the middle of the box
            Rectangle source = characters[i].GetSourceRectangle(frame);
            Vector2 spritePosition = new Vector2(
                x + boxWidth / 2 - source.Width * scale / 2,
                y + boxHeight - 10 - source.Height * scale);
            spriteBatch.Draw(characters[i].GetTexture(), spritePosition, source, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);

            //name under the box
            string name = characters[i].GetName();
            font.DrawString(spriteBatch, name, new Vector2(x + boxWidth / 2 - font.MeasureWidth(name, 1f) / 2, y + boxHeight + 15), 1f, Color.White);
        }

        string hint = "ARROWS TO CHOOSE, ENTER TO START";
        font.DrawString(spriteBatch, hint, new Vector2(400 - font.MeasureWidth(hint, 1f) / 2, 470), 1f, Color.White);
    }
    
}