using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

//info about one character: sprite sheet & animations
class CharacterData
{
    private string name;
    private Texture2D texture;
    private int frameWidth;
    private int frameHeight;
    private int columns;

    // where the animations start on the sprite sheet
    private int runStart;
    private int jumpFrame;
    private int rollStart;

    public CharacterData(string name, Texture2D texture, int frameWidth, int frameHeight, int runStart, int jumpFrame, int rollStart)
    {
        this.name = name;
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

    public Rectangle GetSourceRectangle(int frame)
    {
        int column = frame % columns;
        int row = frame / columns;
        return new Rectangle(column * frameWidth, row * frameHeight, frameWidth, frameHeight);
    }
}