using Xunit;

// WinForms Application.OpenForms and message pumps are process-wide; run STA UI tests sequentially.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
