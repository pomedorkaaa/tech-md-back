using System.Threading.Tasks;
using tech_md_back.BusinessLogic.Core.Sandbox;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface ICodeRunnerAction
    {
        Task<CodeRunResult> RunAsyncAction(string code, string input = "");
    }
}
