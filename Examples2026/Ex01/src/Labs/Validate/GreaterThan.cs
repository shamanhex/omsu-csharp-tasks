namespace Labs.Validate;

public class GreaterThan : ExpressionCore<int>
{
    public const int DEFAULT_EXPECTED = 0;
    public readonly string ERR_MESSAGE = "Value {0} must be greater than {1}";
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
                string.Format(ERR_MESSAGE, 
                    actual, 
                    this.expected));
        }
    }
}