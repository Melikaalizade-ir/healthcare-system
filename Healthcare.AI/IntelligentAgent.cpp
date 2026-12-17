#include <iostream>
#include <string>
#include <vector>
#include <sstream>
#include <limits>

using namespace std;

enum class AgentDecision
{
    AskQuestion,
    Continue,
    Complete,
    Emergency,
    Escalate
};

struct AgentState
{
    string initialSymptoms;

    vector<string> collectedInformation;

    vector<string> missingInformation;

    vector<string> askedQuestions;

    int questionsAsked = 0;

    string urgencyLevel = "Unknown";

    bool informationComplete = false;
};
struct AgentInput
{
    string initialSymptoms;

    vector<string> collectedInformation;

    vector<string> missingInformation;

    vector<string> warningSigns;
};

struct AgentOutput
{
    AgentDecision decision;

    string nextQuestion;

    string conversationStatus;

    string doctorSummary;
};
AgentOutput MakeDecision(AgentInput input, AgentState& state)
{
    AgentOutput output;

    state.initialSymptoms = input.initialSymptoms;
    state.collectedInformation = input.collectedInformation;
    state.missingInformation = input.missingInformation;
    if (!input.warningSigns.empty())
    {
        output.decision = AgentDecision::Emergency;
        output.conversationStatus = "Emergency";
        output.nextQuestion = "";
        output.doctorSummary = "Emergency warning signs detected.";
        return output;
    }
    if (!state.missingInformation.empty())
    {
        if (state.questionsAsked >= 5)
        {
            output.decision = AgentDecision::Escalate;
            output.conversationStatus = "Doctor Review Required";
            output.doctorSummary =
                "Information is incomplete and requires doctor review.";
            return output;
        }
        for (const string& question : state.missingInformation)
        {
            bool alreadyAsked = false;
            for (const string& previousQuestion : state.askedQuestions)
            {
                if (question == previousQuestion)
                {
                    alreadyAsked = true;
                    break;
                }
            }
            if (!alreadyAsked)
            {
                output.decision = AgentDecision::AskQuestion;
                output.nextQuestion = question;
                output.conversationStatus = "Collecting Information";
                state.askedQuestions.push_back(question);
                state.questionsAsked++;
                return output;
            }
        }
        output.decision = AgentDecision::Escalate;
        output.conversationStatus = "Doctor Review Required";
        output.doctorSummary =
            "No new questions available. Doctor review is required.";
        return output;
    }
    state.informationComplete = true;
    output.decision = AgentDecision::Complete;
    output.conversationStatus = "Information Collection Completed";
    output.doctorSummary =
        "Patient information is ready for doctor review.";
    return output;

}
string GetDecisionName(AgentDecision decision)
{
    switch (decision)
    {
    case AgentDecision::AskQuestion:
        return "Ask Question";

    case AgentDecision::Continue:
        return "Continue";

    case AgentDecision::Complete:
        return "Complete";

    case AgentDecision::Emergency:
        return "Emergency";

    case AgentDecision::Escalate:
        return "Escalate";

    default:
        return "Unknown";
    }
}

int main(int argc, char* argv[])
{
    if (argc > 1 && string(argv[1]) == "--agent")
    {
        AgentState state;
        AgentInput input;

        getline(cin, input.initialSymptoms);

        string missingInfo;
        getline(cin, missingInfo);

        if (!missingInfo.empty())
            input.missingInformation.push_back(missingInfo);

        string warningSign;
        getline(cin, warningSign);

        if (!warningSign.empty())
            input.warningSigns.push_back(warningSign);

        string questionsCount;
        getline(cin, questionsCount);

        if (!questionsCount.empty())
            state.questionsAsked = stoi(questionsCount);

        string previousQuestion;

        while (getline(cin, previousQuestion))
        {
            if (previousQuestion == "END")
                break;

            if (!previousQuestion.empty())
                state.askedQuestions.push_back(previousQuestion);
        }

        AgentOutput result = MakeDecision(input, state);

        // Return result to ASP.NET
        cout << "DECISION=" << GetDecisionName(result.decision) << endl;
        cout << "STATUS=" << result.conversationStatus << endl;
        cout << "QUESTION=" << result.nextQuestion << endl;
        cout << "SUMMARY=" << result.doctorSummary << endl;

        return 0;
    }
    AgentState state;

    // Test 1: Missing information
    AgentInput input1;

    input1.initialSymptoms = "Headache";
    input1.missingInformation = {
        "How long have you had the headache?",
        "How severe is the pain?"
    };

    AgentOutput result1 = MakeDecision(input1, state);

    cout << "Test 1: " << GetDecisionName(result1.decision) << endl;
    cout << "Next Question: " << result1.nextQuestion << endl;

    // Test 2: Emergency warning signs
    AgentState emergencyState;
    AgentInput input2;

    input2.initialSymptoms = "Severe headache";
    input2.warningSigns = { "Sudden severe headache" };

    AgentOutput result2 = MakeDecision(input2, emergencyState);

    cout << "\nTest 2: " << GetDecisionName(result2.decision) << endl;

    // Test 3: Complete information
    AgentState completeState;
    AgentInput input3;

    input3.initialSymptoms = "Mild headache";
    input3.collectedInformation = {
        "Duration: 2 hours",
        "Severity: Mild"
    };

    AgentOutput result3 = MakeDecision(input3, completeState);

    cout << "\nTest 3: " << GetDecisionName(result3.decision) << endl;
    // Test 4: Maximum number of questions reached
    AgentState escalateState;
    escalateState.questionsAsked = 5;

    AgentInput input4;
    input4.initialSymptoms = "Persistent headache";
    input4.missingInformation = {
        "Does the patient have nausea?"
    };

    AgentOutput result4 = MakeDecision(input4, escalateState);

    cout << "\nTest 4: " << GetDecisionName(result4.decision) << endl;
    cout << "Status: " << result4.conversationStatus << endl;
    // Test 5: Prevent asking the same question again
    AgentState duplicateState;

    duplicateState.askedQuestions.push_back(
        "How long have you had the headache?"
    );

    AgentInput input5;
    input5.initialSymptoms = "Headache";

    input5.missingInformation = {
        "How long have you had the headache?"
    };

    AgentOutput result5 = MakeDecision(input5, duplicateState);

    cout << "\nTest 5: " << GetDecisionName(result5.decision) << endl;
    cout << "Status: " << result5.conversationStatus << endl;
    return 0;
}