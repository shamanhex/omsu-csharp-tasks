Console.WriteLine("sizeof(Point) == {0}", sizeof(Point));

public class MyString
{
    private char* _chFirst;
    private uint _length;

    public uint Length
    {
        get
        {
            return _length;
        }
        protected set
        {
            _length = value;
        }
    }

    public virtual ~MyString()
    {
        _chFirst = null;
    }
}

public class MyOwnString : MyString
{
    private char* _chLast;
    //....
    public virtual ~MyOwnString()
    {
        base();
        _chLast = null;
    }
}

MyString str = (MyString) new MyOwnString();
