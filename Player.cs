using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

//the character that player controls
class Player
{
    private Texture2D texture;
    private Vector2 position;
    private int width;
    private int height;

    private float velocity;
    private float gravity;
    private float jumpStrength;
    private float groundY;
    private bool isOnGround;

    private bool isRolling;
    private int rollHeight;

    private CharacterData character;

    private Animation runAnimation;
    private Animation rollAnimation;

    private AudioManager audio;

    //constructor with parameters

    public Player(Texture2D texture, Vector2 startPosition, float groundY, CharacterData character, AudioManager audio)
    {
        this.texture = texture;
        this.position = startPosition;
        this.groundY = groundY;
        this.character = character;
        this.audio = audio;

        width = 80;
        height = 110;
        velocity = 0;
        gravity = 0.5f;
        jumpStrength = -14f;
        isOnGround = true;

        isRolling = false;
        rollHeight = 55;

        runAnimation = new Animation(character.GetRunStart(), 6, 0.08f);
        rollAnimation = new Animation(character.GetRollStart(), 3, 0.1f);
    }

    public void Update(GameTime gameTime, InputManager input)
    {
        //jump
        if (input.IsJumpPressed() && isOnGround && !isRolling)
        {
            Jump();
        }

        //roll
        bool wasRolling = isRolling;

        if (input.IsRollHeld() && isOnGround)
        {
            isRolling = true;
        }
        else
        {
            isRolling = false;
        }

        // sound only when the roll starts
        if (isRolling && !wasRolling)
        {
            audio.PlayRoll();
        }

        //gravity
        velocity += gravity;
        position.Y += velocity;


        //ground check

        if (position.Y + height > groundY)
        {
            position.Y = groundY - height;
            velocity = 0;
            isOnGround = true;
        }

        //animations
        if (isRolling)
        {
            rollAnimation.Update(gameTime);
        }
        else
        {
            runAnimation.Update(gameTime);
        }
    }

    public void Jump() //negative velocity used for jumping
    {
        velocity = jumpStrength;
        isOnGround = false;
        audio.PlayJump();
    }


    public void Draw(SpriteBatch spriteBatch)
    {
        //choose the frame
        int frame;
        if (isRolling)
        {
            frame = rollAnimation.GetFrame();
        }
        else if (!isOnGround)
        {
            frame = character.GetJumpFrame();
        }
        else
        {
            frame = runAnimation.GetFrame();
        }

        Rectangle source = character.GetSourceRectangle(frame);
        float scale = 2f;
        float footSpace = 12;

        //the lion image is bigger
        if (character.GetName() == "Lion")
        {
            scale = 1.7f;
            footSpace = 19;
        }

        //center the sprite and put its bottom on the ground
        Vector2 drawPosition = new Vector2(
            position.X + width / 2 - source.Width * scale / 2,
            position.Y + height - source.Height * scale + footSpace);

        spriteBatch.Draw(character.GetTexture(), drawPosition, source, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);

        //spriteBatch.Draw(texture, GetBounds(), Color.Red * 0.4f); //for testing, uncomment to see the hitbox
    }

    public Rectangle GetBounds() //collider
    {
        if (isRolling)
        {
            return new Rectangle((int)position.X, (int)position.Y + (height - rollHeight), width, rollHeight); // only upper bound needs to get down
        }

        return new Rectangle((int)position.X, (int)position.Y, width, height);
    }

}