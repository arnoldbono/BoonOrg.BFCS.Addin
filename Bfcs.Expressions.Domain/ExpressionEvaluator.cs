// (c) 2018 Roland Boon

using System;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;

using BoonOrg.Identification;
using BoonOrg.Geometry;
using BoonOrg.Functions;
using BoonOrg.Functions.Creators;

namespace Bfcs.Expressions.Domain
{
    internal class ExpressionEvaluator : IExpressionEvaluator
    {
        internal class ExpressionFunction
        {
            public string Name { get; }

            public Term Term { get; }

            public Func<double, double> Function { get; }

            public ExpressionFunction(string name, Term term, Func<double, double> function)
            {
                Name = name;
                Term = term;
                Function = function;
            }

            public override string ToString()
            {
                return (String.Format("({0}, {1})", Name, Term));
            }
        };

        private static ExpressionFunction[] Functions =
        {
            new ExpressionFunction( "ABS", Term.Abs, Math.Abs ),
            new ExpressionFunction( "SQRT", Term.Sqrt, Math.Sqrt ),
            new ExpressionFunction( "\u221A", Term.Sqrt, Math.Sqrt ),
            new ExpressionFunction( "EXP", Term.Exp, Math.Exp ),
            new ExpressionFunction( "LN", Term.Ln, Math.Log ),
            new ExpressionFunction( "SIN", Term.Sin, Math.Sin ),
            new ExpressionFunction( "COS", Term.Cos, Math.Cos ),
            new ExpressionFunction( "TAN", Term.Tan, Math.Tan ),
            new ExpressionFunction( "ASIN", Term.Asin, Math.Asin ),
            new ExpressionFunction( "ACOS", Term.Acos, Math.Acos ),
            new ExpressionFunction( "ATAN", Term.Atan, Math.Atan )
        };

        private readonly List<IExpressionTerm> m_terms = new List<IExpressionTerm>();
        private readonly IParameterCreator m_parameterCreator;

        private IExpression m_expression;
        private int m_position;
        private int m_level;
        private bool m_isValidExpression;
        private int m_currentTerm;
        private Status m_status;

        public ExpressionEvaluator(IParameterCreator parameterCreator)
        {
            m_parameterCreator = parameterCreator;
            m_level = 0;
            m_currentTerm = 0;
            m_status = Status.Initialized;
            m_isValidExpression = true;
        }

        public bool DependsOnPosition =>
            m_terms.Any(t => t.DependsOnPosition);

        public IExpressionTerm AddTerm(Term term)
        {
            var expressionTerm = new ExpressionTerm(term);
            m_terms.Add(expressionTerm);
            return expressionTerm;
        }

        public char GetAtPosition() => m_expression.GetAt(m_position);

        public bool Evaluate(IExpression expression, IPoint location, IIdentifiableContainer container, out double value)
        {
            m_expression = expression;
            value = 0.0;

            if (m_status == Status.Evaluating)
            {
                throw new InvalidOperationException("Cannot evaluate recursively defined variables");
            }

            if (m_terms.Count() == 0)
            {
                SubEvaluate(container);
            }

            if (!m_isValidExpression)
            {
                return false;
            }

            m_status = Status.Evaluating;
            m_currentTerm = 0;

            m_isValidExpression = m_terms.Any() && RecursiveEvaluate(location, container, Priority.Lowest, false, out value);
            m_status = Status.Evaluated;
            return m_isValidExpression;
        }

        public bool SubEvaluate(IExpression expression, IIdentifiableContainer container)
        {
            m_expression = expression;
            return SubEvaluate(container);
        }

        public bool SubEvaluate(IIdentifiableContainer container)
        {
            m_position = 0;
            m_level = 0;
            m_currentTerm = 0;
            m_status = Status.Initialized;
            m_isValidExpression = true;
            return RecursiveSubEvaluate(container, false);
        }

        private bool RecursiveSubEvaluate(IIdentifiableContainer container, bool priorResult)
        {
            int expressionLength = m_expression.Length;
            bool continueEvaluation = true;
            char charAtPosition = '\0';
            while (m_position < expressionLength)
            {
                charAtPosition = m_expression.GetAt(m_position);

                // skip whitespace
                if (charAtPosition == ' ' || charAtPosition == '\t')
                {
                    ++m_position;
                    continue;
                }

                bool recursive = false;

                if ((charAtPosition != '-') && (charAtPosition != '+') &&
                    m_expression.EvaluateAsNumber(m_position, out double value, out int updatedPosition))
                {
                    if (priorResult)
                    {
                        AddTerm(Term.Times);
                    }
                    var term = AddTerm(Term.Const);
                    term.Value = value;
                    priorResult = true;
                    m_position = updatedPosition;
                    continue;
                }

                switch (charAtPosition)
                {
                    case '\0':
                        continueEvaluation = false;
                        break;

                    case '\t':
                    case ' ':
                        ++m_position;
                        break;

                    case '+':
                        if (!priorResult)
                        {
                            continueEvaluation = false;
                        }
                        else
                        {
                            AddTerm(Term.Plus);
                            ++m_position;
                            recursive = true;
                        }
                        priorResult = false;
                        break;

                    case '-':
                        if (priorResult)
                        {
                            AddTerm(Term.Minus);
                            priorResult = false;
                        }
                        else
                        {
                            AddTerm(Term.Neg);
                        }
                        ++m_position;
                        recursive = true;
                        break;

                    case '*':
                        if (!priorResult)
                        {
                            continueEvaluation = false;
                        }
                        else
                        {
                            AddTerm(Term.Times);
                            ++m_position;
                            recursive = true;
                        }
                        priorResult = false;
                        break;

                    case '/':
                        if (!priorResult)
                        {
                            continueEvaluation = false;
                        }
                        else
                        {
                            AddTerm(Term.Div);
                            ++m_position;
                            recursive = true;
                        }
                        priorResult = false;
                        break;

                    case '^':
                        if (!priorResult)
                        {
                            continueEvaluation = false;
                            priorResult = false;
                        }
                        else
                        {
                            ++m_position;
                            if (m_expression.EvaluateAsNumber(m_position, out value, out updatedPosition))
                            {
                                if (value != (double)(int)value)
                                {
                                    continueEvaluation = false;
                                    priorResult = false;
                                    m_isValidExpression = false;
                                }
                                var term = AddTerm(Term.Power);
                                term.Value = value;
                                m_position = updatedPosition;
                            }
                            else
                            {
                                // leave
                                continueEvaluation = false;
                                priorResult = false;
                                m_isValidExpression = false;
                            }
                        }
                        break;

                    case '(':
                        if (priorResult)
                        {
                            AddTerm(Term.Times);
                        }
                        ++m_level;
                        AddTerm(Term.Open);
                        ++m_position;
                        recursive = true;
                        priorResult = false;
                        break;

                    case ')':
                        continueEvaluation = false;
                        Debug.Assert(priorResult);
                        AddTerm(Term.Close);
                        ++m_position;
                        --m_level;
                        break;

                    default:
                        {
                            string temporary = string.Empty;
                            bool parse = true;
                            do
                            {
                                // Stop parsing at end of 'word' or end of string.
                                if (char.IsLetterOrDigit(charAtPosition) || (charAtPosition == '_') ||
                                    (charAtPosition >= '\u0391' && charAtPosition <= '\u03A9') || // Alpha to Omega
                                    (charAtPosition >= '\u03B1' && charAtPosition <= '\u03C9') || // alpha to omega
                                    char.Equals(charAtPosition, '\u221A')) // square-root sign
                                {
                                    ++m_position;
                                    temporary += char.ToUpper(charAtPosition);
                                    parse = (m_position < expressionLength);
                                    if (parse)
                                    {
                                        charAtPosition = m_expression.GetAt(m_position);
                                    }
                                }
                                else
                                {
                                    parse = false;
                                }
                            }
                            while (parse);

                            parse = true;

                            if (string.IsNullOrEmpty(temporary))
                            {
                                continueEvaluation = false;
                                parse = false;
                                priorResult = false;
                            }

                            if (parse && priorResult)
                            {
                                AddTerm(Term.Times);
                            }

                            if (parse)
                            {
                                if (string.Compare(temporary, "X", true) == 0)
                                {
                                    AddTerm(Term.X);
                                    continueEvaluation = true;
                                    priorResult = true;
                                    parse = false;
                                }
                                else if (string.Compare(temporary, "Y", true) == 0)
                                {
                                    AddTerm(Term.Y);
                                    continueEvaluation = true;
                                    priorResult = true;
                                    parse = false;
                                }
                                else if (string.Compare(temporary, "Z", true) == 0)
                                {
                                    AddTerm(Term.Z);
                                    continueEvaluation = true;
                                    priorResult = true;
                                    parse = false;
                                }
                            }

                            if (parse)
                            {
                                int strlen = temporary.Length;
                                Debug.Assert(strlen > 0);
                                int pos = strlen - 1;
                                char ch = temporary[pos];
                                bool isVector = ((ch == 'X') || (ch == 'Y') || (ch == 'Z'));
                                if (isVector)
                                {
                                    var vectorName = temporary.Substring(0, pos);
                                    if (container?.Find(vectorName) is IEVector3D vector)
                                    {
                                        var term = AddTerm(Term.Vector);
                                        term.Expression = vector;
                                        term.Value = (double)((int)ch - (int)'X');
                                        continueEvaluation = false;
                                        continue;
                                    }
                                }

                                if (string.Compare(temporary, @"PI", true) == 0)
                                {
                                    var term = AddTerm(Term.Pi);
                                    term.Value = Math.PI;
                                    priorResult = true;
                                    parse = false;
                                    continue;
                                }

                                if (string.Compare(temporary, @"E", true) == 0)
                                {
                                    var term = AddTerm(Term.E);
                                    term.Value = Math.Exp(1.0);
                                    priorResult = true;
                                    parse = false;
                                    continue;
                                }

                                bool functionMatch = false;
                                for (int i = 0; i < Functions.Length; ++i)
                                {
                                    if (string.Compare(temporary, Functions[i].Name, true) == 0)
                                    {
                                        AddTerm(Functions[i].Term);
                                        recursive = true;
                                        functionMatch = true;
                                        priorResult = false;
                                        break;
                                    }
                                }

                                if (functionMatch)
                                {
                                    continue;
                                }

                                var item = container?.Root.Find(temporary);
                                if (item == null)
                                {
                                    return false;
                                }

                                if (item is IExpression expression)
                                {
                                    var term = AddTerm(Term.Var);
                                    term.Expression = expression;
                                    priorResult = true;
                                    continueEvaluation = true;
                                    continue;
                                }

                                if (item is IParameter parameter)
                                {
                                    var term = AddTerm(Term.Var);
                                    term.Parameter = parameter;
                                    priorResult = true;
                                    continueEvaluation = true;
                                    continue;
                                }

                                return false;
                            }
                        }
                        break;
                }

                if (!continueEvaluation)
                {
                    break;
                }
                
                if (recursive)
                {
                    if (!RecursiveSubEvaluate(container, priorResult))
                    {
                        priorResult = false;
                        break;
                    }
                    priorResult = true;
                }
            }
            return priorResult;
        }

        private bool RecursiveEvaluate(IPoint location, IIdentifiableContainer container, Priority priority, Func<double, double> func, out double value)
        {
            if (!RecursiveEvaluate(location, container, priority, true, out value))
            {
                return false;
            }
            value = func(value);
            return true;
        }

        private bool RecursiveEvaluate(IPoint location, IIdentifiableContainer container, Term term, out double value)
        {
            foreach (ExpressionFunction function in Functions)
            {
                if (function.Term == term)
                {
                    return RecursiveEvaluate(location, container, Priority.Function, function.Function, out value);
                }
            }
            value = 0.0;
            return false;
        }

        private bool RecursiveEvaluate(IPoint location, IIdentifiableContainer container, Priority priority, bool next, out double value)
        {
            value = 0.0;
            var terms = m_terms.Select(t => (ExpressionTerm)t).ToList();
            while (true)
            {
                if (next)
                {
                    ++m_currentTerm;
                    next = false;
                }

                if (m_currentTerm >= terms.Count())
                {
                    break;
                }

                var t = terms[m_currentTerm];
                Term term = t.Term;

                switch (term)
                {
                    case Term.Open:
                        if (!RecursiveEvaluate(location, container, Priority.Lowest, true, out value))
                        {
                            return false;
                        }
                        next = true; // Skip ')'
                        break;

                    case Term.Close:
                        return true;

                    case Term.Vector:
                        {
                            value = t.Value;
                            int pos = (int)(value);
                            Debug.Assert(value == (double)pos);
                            var vector = (IEVector3D)t.Expression;
                            IExpression expr = vector.GetExpression(pos);
                            if (expr.Evaluate(location, container, out value))
                            {
                                vector.SetExpression(pos, expr);
                                next = true;
                            }
                        }
                        break;

                    case Term.Var:
                        if (t.Expression == null && t.Parameter != null)
                        {
                            // A temporaray parameter does not have its value set.
                            if (t.Parameter.Value == null)
                            {
                                var variable = container?.Find(t.Parameter.Identification.Name);
                                if (variable is IParameter parameterAtDeeperLevel)
                                {
                                    var expression = parameterAtDeeperLevel.Value as IExpression;
                                    if (expression == null)
                                    {
                                        return false;
                                    }
                                    t.Parameter = parameterAtDeeperLevel;
                                    t.Expression = expression;
                                }
                                else if (variable is IExpression expression)
                                {
                                    t.Expression = expression;
                                }
                                else
                                {
                                    return false;
                                }
                            }
                        }

                        if (!(t.Expression is IExpression tExpression) ||
                            !tExpression.Evaluate(location, container, out value))
                        {
                            return false;
                        }

                        next = true;
                        break;

                    case Term.Power:
                        {
                            double dPower = t.Value;
                            int iPower = (int)dPower;
                            Debug.Assert(dPower == (double)iPower);
                            double dTmp = 1.0;
                            while (iPower > 0)
                            {
                                --iPower;
                                dTmp *= value;
                            }
                            while (iPower < 0)
                            {
                                ++iPower;
                                dTmp /= value;
                            }
                            value = dTmp;
                            next = true;
                        }
                        break;

                    case Term.Times:
                        if (priority >= Priority.Times)
                        {
                            return true;
                        }
                        if (!RecursiveEvaluate(location, container, Priority.Times, true, out double factor))
                        {
                            return false;
                        }
                        value *= factor;
                        break;

                    case Term.Div:
                        if (priority >= Priority.Div)
                        {
                            return true;
                        }
                        if (!RecursiveEvaluate(location, container, Priority.Div, true, out double divisor) || divisor == 0.0)
                        {
                            return false;
                        }
                        value /= divisor;
                        break;

                    case Term.Neg:
                        if (!RecursiveEvaluate(location, container, Priority.Negate, (x) => -x, out value))
                        {
                            return false;
                        }
                        break;

                    case Term.Plus:
                        if (priority >= Priority.Plus)
                        {
                            return true;
                        }
                        if (!RecursiveEvaluate(location, container, Priority.Plus, true, out double addition))
                        {
                            return false;
                        }
                        value += addition;
                        break;

                    case Term.Minus:
                        if (priority >= Priority.Minus)
                        {
                            return true;
                        }
                        if (!RecursiveEvaluate(location, container, Priority.Minus, true, out double subtraction))
                        {
                            return false;
                        }
                        value -= subtraction;
                        break;

                    case Term.Const:
                        value = t.Value;
                        next = true;
                        break;

                    case Term.X:
                        value = location[0];
                        next = true;
                        break;

                    case Term.Y:
                        value = location[1];
                        next = true;
                        break;

                    case Term.Z:
                        value = location[2];
                        next = true;
                        break;

                    case Term.Pi:
                        value = t.Value;
                        next = true;
                        break;

                    case Term.E:
                        value = t.Value;
                        next = true;
                        break;

                    case Term.Abs:
                    case Term.Sqrt:
                    case Term.Exp:
                    case Term.Ln:
                    case Term.Sin:
                    case Term.Cos:
                    case Term.Tan:
                    case Term.Asin:
                    case Term.Acos:
                    case Term.Atan:
                        if (!RecursiveEvaluate(location, container, term, out value))
                        {
                            return false;
                        }
                        break;
                }
            }
            return true;
        }
    }
}
