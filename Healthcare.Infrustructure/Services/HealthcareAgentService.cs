using Healthcare.Application.DTOs;
using Healthcare.Application.Interfaces;
using Healthcare.Domain.Entities;
using System;
using System.Diagnostics;

namespace Healthcare.Infrastructure.Services;

public class HealthcareAgentService : IHealthcareAgentService
{
    public async Task<HealthcareAgentResponse> GetDecisionAsync(
     string symptoms,
     string missingInformation,
     string warningSign,
     List<string> previousQuestions,
     int questionsAsked)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = Path.Combine(
    AppContext.BaseDirectory,
    "Healthcare.AI",
    "Healthcare.AI.exe"
),
            Arguments = "--agent",
            UseShellExecute = false,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        using var process = new Process
        {
            StartInfo = startInfo
        };
        process.Start();
        await process.StandardInput.WriteLineAsync(symptoms);
        await process.StandardInput.WriteLineAsync(missingInformation);
        await process.StandardInput.WriteLineAsync(warningSign);
        await process.StandardInput.WriteLineAsync(questionsAsked.ToString());

        foreach (var question in previousQuestions)
        {
            await process.StandardInput.WriteLineAsync(question);
        }

        await process.StandardInput.WriteLineAsync("END");
        process.StandardInput.Close();
        string output = await process.StandardOutput.ReadToEndAsync();
        string error = await process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();
        if (process.ExitCode != 0)
        {
            throw new Exception($"Healthcare AI execution failed: {error}");
        }
        var response = new HealthcareAgentResponse();
        foreach (var line in output.Split(
            Environment.NewLine,
            StringSplitOptions.RemoveEmptyEntries))
        {
            var separatorIndex = line.IndexOf('=');
            if (separatorIndex < 0)
                continue;
            var key = line[..separatorIndex];
            var value = line[(separatorIndex + 1)..];
            switch (key)
            {
                case "DECISION":
                    response.Decision = value;
                    break;
                case "STATUS":
                    response.Status = value;
                    break;
                case "QUESTION":
                    response.Question = value;
                    break;
                case "SUMMARY":
                    response.Summary = value;
                    break;
            }
        }
        return response;
    }
}