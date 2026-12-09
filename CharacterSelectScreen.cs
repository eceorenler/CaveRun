using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

class CharacterSelectScreen
{
    private CharacterData[] characters;
    private int selectedIndex;
    private bool isConfirmed;

   public CharacterSelectScreen(Texture2D cavemanTexture, Texture2D girlTexture, Texture2D lionTexture, Texture2D eggTexture)
    {
        characters = new CharacterData[4];

        
        characters[0] = new CharacterData("Caveman", Color.Orange,  cavemanTexture, 97,  71, 7, 17, 21);
        characters[1] = new CharacterData("Girl",    Color.HotPink, girlTexture,    99,  74, 5, 14, 18);
        characters[2] = new CharacterData("Lion",    Color.Gold,    lionTexture,    120, 83, 5, 14, 18);
        characters[3] = new CharacterData("Egg",     Color.White,   eggTexture,     107, 71, 5, 14, 18);

        selectedIndex = 0;
        isConfirmed = false;

    }

    public void Update(InputManager input)
    {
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
    
    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        int boxWidth = 120;
        int boxHeight = 160;
        int gap = 40;
        int startX = (800 - (4 * boxWidth + 3 * gap)) / 2;
        int y = 220;

        for (int i = 0; i < characters.Length; i++)
        {
            int x = startX + i * (boxWidth + gap);

            if (i == selectedIndex)
            {
                //background frame
                spriteBatch.Draw(pixel, new Rectangle(x - 6, y - 6, boxWidth + 12, boxHeight + 12), Color.Yellow);
            }

            spriteBatch.Draw(pixel, new Rectangle(x, y, boxWidth, boxHeight), characters[i].GetColor());
        }
    }
    
}