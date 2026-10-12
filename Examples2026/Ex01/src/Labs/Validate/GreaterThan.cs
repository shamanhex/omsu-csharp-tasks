namespace Labs.Validate;

public class GreaterThan : ExpressionCore<int>
{
    private int expected;

    public GreaterThan(int exp)
    {
        this.expected = exp;
    }

    public override void Validate(int actual)
    {
        if (actual <= this.expected)
        {
            throw new ValidateException(
                string.Format("Value {0} must be greater than {1}", 
                    actual, 
                    this.expected));
        }
    }
}