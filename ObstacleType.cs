using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

//infoabout one kind of obstacle like CharacterData
class ObstacleType
{
    private Texture2D texture;
    private Rectangle firstFrame; // where the first frame is on the image
    private int frameCount;
    private float scale;
    private bool isFlying;
    private bool isFlipped; // some sprites look to the right, we turn them to the player
    private int hitboxWidth;
    private int hitboxHeight;

    public ObstacleType(Texture2D texture, Rectangle firstFrame, int frameCount, float scale, bool isFlying, bool isFlipped, int hitboxWidth, int hitboxHeight)
    {
        this.texture = texture;
        this.firstFrame = firstFrame;
        this.frameCount = frameCount;
        this.scale = scale;
        this.isFlying = isFlying;
        this.isFlipped = isFlipped;
        this.hitboxWidth = hitboxWidth;
        this.hitboxHeight = hitboxHeight;
    }

    public Texture2D GetTexture()
    {
        return texture;
    }

    public int GetFrameCount()
    {
        return frameCount;
    }

    public float GetScale()
    {
        return scale;
    }

    public bool IsFlying()
    {
        return isFlying;
    }

    public bool IsFlipped()
    {
        return isFlipped;
    }

    public int GetHitboxWidth()
    {
        return hitboxWidth;
    }

    public int GetHitboxHeight()
    {
        return hitboxHeight;
    }

    //the frames are next to each other in one row
    public Rectangle GetSourceRectangle(int frame)
    {
        return new Rectangle(firstFrame.X + frame * firstFrame.Width, firstFrame.Y, firstFrame.Width, firstFrame.Height);
    }
}