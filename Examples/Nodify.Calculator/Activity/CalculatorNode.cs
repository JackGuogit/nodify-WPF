using Elsa.Workflows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nodify.Calculator.Activity
{
    public class CalculatorNode : IActivity
    {
        public string Id { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string NodeId { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string? Name { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string Type { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public int Version { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public IDictionary<string, object> CustomProperties { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public IDictionary<string, object> SyntheticProperties { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public IDictionary<string, object> Metadata { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public ValueTask<bool> CanExecuteAsync(ActivityExecutionContext context)
        {
            throw new NotImplementedException();
        }

        public ValueTask ExecuteAsync(ActivityExecutionContext context)
        {
            throw new NotImplementedException();
        }
    }
}
