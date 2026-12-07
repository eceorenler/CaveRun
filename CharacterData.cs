using Microsoft.Xna.Framework;

class CharacterData
{
    private string name;
    private Color color; //for testing

    public CharacterData(string name, Color color)
    {
        this.name = name;
        this.color = color;
    }

    public string GetName()
    {
        return name;
    }

    public Color GetColor()
    {
        return color;
    }
}