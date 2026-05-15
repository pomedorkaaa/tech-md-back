using tech_md_back.BusinessLogic.Functions.Sandbox;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface ICodeRunner
    {
        System.Threading.Tasks.Task<CodeRunResult> RunAsync(string code, string input = "");
    }
}
