using TUnit.Core;

namespace TillWhen.Tasks.BddTests.Features;

// The Task Allowance Queue read model is global and its grouping now depends on the
// total scheduled hours across all pending tasks, so scenarios in this feature must not
// run concurrently with each other - otherwise one scenario's tasks could push another
// scenario's tasks into a different day group.
[NotInParallel]
public partial class TaskAllowanceQueueFeature;
