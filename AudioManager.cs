using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Media;

//loads and plays all music and sfx
class AudioManager
{
    //music (only one can play at a time)
    private Song menuMusic;
    private Song gameMusic;

    //short sounds
    private SoundEffect jumpSound;
    private SoundEffect rollSound;
    private SoundEffect hitSound;
    private SoundEffect pickupSound;
    private SoundEffect winSound;
    private SoundEffect loseSound;
    private SoundEffect menuMoveSound;
    private SoundEffect menuConfirmSound;
    private SoundEffect roarSound;

    public AudioManager(ContentManager content)
    {
        menuMusic = content.Load<Song>("Audio/music_menu");
        gameMusic = content.Load<Song>("Audio/music_game");

        jumpSound = content.Load<SoundEffect>("Audio/jump");
        rollSound = content.Load<SoundEffect>("Audio/roll");
        hitSound = content.Load<SoundEffect>("Audio/hit-1");
        roarSound = content.Load<SoundEffect>("Audio/roar");
        pickupSound = content.Load<SoundEffect>("Audio/pickup");
        winSound = content.Load<SoundEffect>("Audio/win");
        loseSound = content.Load<SoundEffect>("Audio/lose");
        menuMoveSound = content.Load<SoundEffect>("Audio/click1");
        menuConfirmSound = content.Load<SoundEffect>("Audio/click2");

        MediaPlayer.IsRepeating = true; //music loops
        MediaPlayer.Volume = 0.5f;      //music should not be louder than the sounds
    }

    private void PlaySong(Song song)
    {
        //stop the old song first
        if (MediaPlayer.State == MediaState.Playing)
        {
            MediaPlayer.Stop();
        }
        MediaPlayer.Play(song);
    }

    public void PlayMenuMusic()
    {
        PlaySong(menuMusic);
    }

    public void PlayGameMusic()
    {
        PlaySong(gameMusic);
    }

    public void StopMusic()
    {
        MediaPlayer.Stop();
    }

    public void PlayJump()
    {
        jumpSound.Play();
    }

    public void PlayRoll()
    {
        rollSound.Play();
    }

    public void PlayHit()
    {
        hitSound.Play();
    }

    public void PlayPickup()
    {
        pickupSound.Play();
    }

    public void PlayWin()
    {
        winSound.Play();
    }

    public void PlayLose()
    {
        loseSound.Play();
    }

    public void PlayMenuMove()
    {
        menuMoveSound.Play();
    }

    public void PlayMenuConfirm()
    {
        menuConfirmSound.Play();
    }

    public void PlayRoar()
    {
        roarSound.Play();
    }
}