using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

class CharacterData
{
    private string name;
    private Color color; //for testing
    private Texture2D texture;
    private int frameWidth;
    private int frameHeight;
    private int columns;

    // where the animations start on the sprite sheet
    private int runStart;
    private int jumpFrame;
    private int rollStart;

    public CharacterData(string name, Color color, Texture2D texture, int frameWidth, int frameHeight, int runStart, int jumpFrame, int rollStart)
    {
        this.name = name;
        this.color = color;
        this.texture = texture;
        this.frameWidth = frameWidth;
        this.frameHeight = frameHeight;
        this.runStart = runStart;
        this.jumpFrame = jumpFrame;
        this.rollStart = rollStart;
        columns = texture.Width / frameWidth;
    }

    public string GetName()
    {
        return name;
    }

    public Color GetColor()
    {
        return color;
    }

    public Texture2D GetTexture()
    {
        return texture;
    }

    public int GetRunStart()
    {
        return runStart;
    }

    public int GetJumpFrame()
    {
        return jumpFrame;
    }

    public int GetRollStart()
    {
        return rollStart;
    }

    // part of the sprite sheet for one frame (same idea as PixelFont)
    public Rectangle GetSourceRectangle(int frame)
    {
        int column = frame % columns;
        int row = frame / columns;
        return new Rectangle(column * frameWidth, row * frameHeight, frameWidth, frameHeight);
    }
}