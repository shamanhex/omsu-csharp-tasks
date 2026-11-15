namespace Labs.Validate;

public class AndExpression<T> : ExpressionCore<T>
{
    private IExpression<T> exp1;
    private IExpression<T> exp2;

    public AndExpression(IExpression<T> expression1, IExpression<T> expression2)
    {
        //this.exp1 = expression1 ?? throw new ArgumentNullException(paramName(expression1), "Value must be not null");;
        if (expression1 == null)
        {
            throw new ArgumentNullException("expression1", "Value must be not null for "+expression1);
        }

        this.exp2 = expression2 ?? throw new ArgumentNullException("expression2", "Value must be not null");;
    
        this.exp2 = expression2 ?? null;        
    }

    public override void Validate(T value)
    {
        this.exp1.Validate(value);
        this.exp2.Validate(value);
    }
}