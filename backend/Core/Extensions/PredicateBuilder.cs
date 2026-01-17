using System.Linq.Expressions;


namespace Core.Extensions
{
    public static class PredicateBuilder
    {

        public static Expression<Func<T, bool>> AndAlso<T>(
            this Expression<Func<T, bool>> expr1,
            Expression<Func<T, bool>> expr2)
        {
            if (expr1 == null) return expr2;
            if (expr2 == null) return expr1;

            var parameter = Expression.Parameter(typeof(T));

            var body1 = new ReplacingExpressionVisitor(expr1.Parameters[0], parameter).Visit(expr1.Body);
            var body2 = new ReplacingExpressionVisitor(expr2.Parameters[0], parameter).Visit(expr2.Body);

            var combinedBody = Expression.AndAlso(body1, body2);

            return Expression.Lambda<Func<T, bool>>(combinedBody, parameter);
        }

        sealed class ReplacingExpressionVisitor : ExpressionVisitor
        {
            private readonly Expression _oldExpr;
            private readonly Expression _newExpr;
            public ReplacingExpressionVisitor(Expression oldExpr, Expression newExpr)
            {
                _oldExpr = oldExpr;
                _newExpr = newExpr;
            }

            protected override Expression VisitParameter(ParameterExpression node)
            {
                return node == _oldExpr ? _newExpr : node;
            }
        }
    }
}
