using Elsa.Workflows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Nodify.Calculator.Activity
{
    public class ElsaWorkflow : WorkflowBase
    {
        public ElsaWorkflow()
        {
        }

        protected override ValueTask BuildAsync(IWorkflowBuilder builder, CancellationToken cancellationToken = default)
        {
            return base.BuildAsync(builder, cancellationToken);
        }

        protected override void Build(IWorkflowBuilder builder)
        {
            base.Build(builder);
        }

    }
}
