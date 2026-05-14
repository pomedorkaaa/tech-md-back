using System.Diagnostics;

namespace tech_md_back.BusinessLogic.Services
{
    public interface ICodeRunner
    {
        Task<CodeRunResult> RunAsync(string code, string input = "");
    }

    public class CodeRunResult
    {
        public string Output { get; set; } = string.Empty;
        public string? Error { get; set; }
        public bool Success { get; set; }
        public int ExitCode { get; set; }
    }

    public class CodeRunner : ICodeRunner
    {
        public async Task<CodeRunResult> RunAsync(string code, string input = "")
        {
            var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(tempDir);

            try
            {
                var programFile = Path.Combine(tempDir, "Program.cs");
                var projectFile = Path.Combine(tempDir, "TempRunner.csproj");

                File.WriteAllText(programFile, $@"using System;
{code}");

                File.WriteAllText(projectFile, @"<Project Sdk=""Microsoft.NET.Sdk"">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
  </PropertyGroup>
</Project>");

                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "dotnet",
                        Arguments = $"run --project {projectFile}",
                        WorkingDirectory = tempDir,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    }
                };

                if (!string.IsNullOrEmpty(input))
                {
                    process.StartInfo.RedirectStandardInput = true;
                }

                var tcs = new TaskCompletionSource<CodeRunResult>();
                process.EnableRaisingEvents = true;
                process.Exited += (sender, args) =>
                {
                    var result = new CodeRunResult
                    {
                        Output = process.StandardOutput.ReadToEnd(),
                        Error = process.StandardError.ReadToEnd(),
                        ExitCode = process.ExitCode,
                        Success = process.ExitCode == 0
                    };
                    tcs.TrySetResult(result);
                };

                process.Start();

                if (!string.IsNullOrEmpty(input))
                {
                    await process.StandardInput.WriteAsync(input);
                    process.StandardInput.Close();
                }

                return await tcs.Task;
            }
            finally
            {
                Directory.Delete(tempDir, true);
            }
        }
    }
}
