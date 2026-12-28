using System.Collections.Generic;
namespace AutomaticChiselling;

// Optional web path. The engine keeps one pending build until Run or cancellation.
public interface IBranchGenerator
{
    IBranchBuild Prepare(Dictionary<string, object> values);
}

public interface IBranchBuild
{
    double[] Plan();
    void Apply(byte[] band);
    GeneratedShape Finish();
}
