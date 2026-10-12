namespace Labs.Validate;

public interface IExpression<T>
{
    void Validate(T value);
}