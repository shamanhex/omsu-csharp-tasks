namespace Labs.Validate;

public abstract class ExpressionCore<T> : IExpression<T>
{
    public abstract void Validate(T value);

    public AndExpression<T> And(IExpression<T> exp2)
    {
        return new AndExpression<T>(this, exp2);
    }
}