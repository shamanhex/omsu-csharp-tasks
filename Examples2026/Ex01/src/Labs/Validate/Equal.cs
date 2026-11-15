namespace Labs.Validate;

public class Equal : ExpressionCore<int>
{
    private int expected;

    public Equal(int exp)
    {
        this.expected = exp;
    }

    public override void Validate(int actual)
    {
        if (actual != this.expected)
        {
            throw new ValidateException(
                string.Format("Value {0} must be equal {1}", 
                    actual, 
                    this.expected));
        }
    }
}