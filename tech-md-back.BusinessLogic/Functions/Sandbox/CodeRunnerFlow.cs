using System.Threading.Tasks;
using tech_md_back.BusinessLogic.Core.Sandbox;
using tech_md_back.BusinessLogic.Interface;

namespace tech_md_back.BusinessLogic.Functions.Sandbox
{
    public class CodeRunnerFlow : CodeRunnerActions, ICodeRunnerAction
    {
        public async Task<CodeRunResult> RunAsyncAction(string code, string input = "")
        {
            return await ExecuteRunAsyncAction(code, input);
        }
    }
}
