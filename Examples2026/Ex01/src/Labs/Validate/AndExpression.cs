namespace Labs.Validate;

public class AndExpression : ExpressionCore<T>
{
    private ExpressionCore<T> exp1;
    private ExpressionCore<T> exp2;

    public AndExpression(ExpressionCore<T> expression1, ExpressionCore<T> expression2)
    {
        //this.exp1 = expression1 ?? throw new ArgumentNullException(paramName(expression1), "Value must be not null");;
        if (expression1 == null)
        {
            throw new ArgumentNullException(paramName(expression1), "Value must be not null for "+expression1);
        }

        this.exp2 = expression2 ?? throw new ArgumentNullException(paramName(expression2), "Value must be not null");;
    
        this.exp2 = expression2 ?? null;
        int a,b,c;
        c = (a > b) ? a : b;
        
    }

    public override void Validate(T value)
    {
        this.exp1.Validate(value);
        this.exp2.Validate(value);
    }
}