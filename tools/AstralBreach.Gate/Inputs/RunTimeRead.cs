namespace AstralBreach.Gate.Inputs;

/// <summary>A path outside its folder that a project's code reads while it runs, which no project file names.</summary>
internal sealed record RunTimeRead(string Project, StepInput Input);
