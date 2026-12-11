using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

//draws text with a bitmap font image

class PixelFont
{
    private Texture2D texture;
    private int charWidth;
    private int charHeight;
    private int columns;
    private int rows;
    private char firstChar;
    private int letterWidth;

    public PixelFont(Texture2D texture, int charWidth, int charHeight, int letterWidth, char firstChar)
    {
        this.texture = texture;
        this.charWidth = charWidth;
        this.charHeight = charHeight;
        this.firstChar = firstChar;

        this.letterWidth = letterWidth;

        columns = texture.Width / charWidth;
        rows = texture.Height / charHeight;
    }

    public void DrawString(SpriteBatch spriteBatch, string text, Vector2 position, float scale, Color color)
    {
        for (int i = 0; i < text.Length; i++)
        {
            // which cell of the image is this character
            int index = text[i] - firstChar;

            // skip characters that are not in the image
            if (index < 0 || index >= columns * rows)
            {
                continue;
            }

            int column = index % columns;
            int row = index / columns;
            Rectangle source = new Rectangle(column * charWidth, row * charHeight, charWidth, charHeight);

            //every character moves one cell to the right
            Vector2 charPosition = new Vector2(position.X + i * letterWidth * scale, position.Y);
            spriteBatch.Draw(texture, charPosition, source, color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
        }
    }

    //for aligning
    public float MeasureWidth(string text, float scale)
    {
        return text.Length * letterWidth * scale;
    }
}