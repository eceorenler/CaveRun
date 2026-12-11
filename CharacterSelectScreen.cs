using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

//shows the 4 characters to choose to play
class CharacterSelectScreen
{
    private CharacterData[] characters;
    private int selectedIndex;
    private bool isConfirmed;
    private Animation idleAnimation;

    public CharacterSelectScreen(Texture2D cavemanTexture, Texture2D girlTexture, Texture2D lionTexture, Texture2D eggTexture)
    {
        characters = new CharacterData[4];


        characters[0] = new CharacterData("Caveman", cavemanTexture, 97, 71, 7, 17, 21);
        characters[1] = new CharacterData("Girl", girlTexture, 99, 74, 5, 14, 18);
        characters[2] = new CharacterData("Lion", lionTexture, 120, 83, 5, 14, 18);
        characters[3] = new CharacterData("Egg", eggTexture, 107, 71, 5, 14, 18);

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

            if (selectedIndex >= characters.Length)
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
        //make the whole background darker
        spriteBatch.Draw(pixel, new Rectangle(0, 0, 800, 600), Color.Black * 0.45f);

        string title = "CHOOSE YOUR CHARACTER";
        font.DrawString(spriteBatch, title, new Vector2(400 - font.MeasureWidth(title, 2f) / 2, 80), 2f, Color.White);

        int boxWidth = 170;
        int boxHeight = 210;
        int gap = 15;
        int startX = (800 - (4 * boxWidth + 3 * gap)) / 2;
        int y = 150;

        for (int i = 0; i < characters.Length; i++)
        {
            int x = startX + i * (boxWidth + gap);

            //character box
            spriteBatch.Draw(pixel, new Rectangle(x, y, boxWidth, boxHeight), Color.Black * 0.5f);

            if (i == selectedIndex)
            {
                //defining selected one
                int t = 5;
                spriteBatch.Draw(pixel, new Rectangle(x - t, y - t, boxWidth + 2 * t, t), Color.Yellow);        // top
                spriteBatch.Draw(pixel, new Rectangle(x - t, y + boxHeight, boxWidth + 2 * t, t), Color.Yellow);  // bottom
                spriteBatch.Draw(pixel, new Rectangle(x - t, y, t, boxHeight), Color.Yellow);                     // left
                spriteBatch.Draw(pixel, new Rectangle(x + boxWidth, y, t, boxHeight), Color.Yellow);              // right
            }

            //only the selected character moves
            int frame = 0;
            if (i == selectedIndex)
            {
                frame = idleAnimation.GetFrame();
            }

            //
            Rectangle source = characters[i].GetSourceRectangle(frame);

            float scale = 2.5f;
            float footSpace = 15;


            if (characters[i].GetName() == "Lion")
            {
                scale = 2.1f;
                footSpace = 23;
            }


            Vector2 spritePosition = new Vector2(
                x + boxWidth / 2 - source.Width * scale / 2,
                y + boxHeight - 10 - source.Height * scale + footSpace);
            spriteBatch.Draw(characters[i].GetTexture(), spritePosition, source, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);


            string name = characters[i].GetName();
            Color nameColor = Color.White;
            if (i == selectedIndex)
            {
                nameColor = Color.Yellow;
            }
            font.DrawString(spriteBatch, name, new Vector2(x + boxWidth / 2 - font.MeasureWidth(name, 1f) / 2, y + boxHeight + 15), 1f, nameColor);
        }

        string hint = "ARROWS TO CHOOSE, ENTER TO START";
        font.DrawString(spriteBatch, hint, new Vector2(400 - font.MeasureWidth(hint, 1f) / 2, 470), 1f, Color.White);
    }

}