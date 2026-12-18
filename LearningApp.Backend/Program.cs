/*  Method      Intended purpose	            Example in this app
 *  
 *   GET	    Retrieve information	        Retrieve questions
 *   POST	    Submit data for processing	    Submit a completed test
 *   PUT	    Replace a resource	            Replace a user profile
 *   PATCH	    Partially modify a resource	    Change a username
 *   DELETE	    Remove a resource	            Delete a user account
*/

// Using different http method combined with different endpoints
// Enables assigning indivifual handlers, as opposed to unpacking messages manually

// Properties/launchSettings.json

using LearningApp.Backend;
using LearningApp.Backend.Application;
using LearningApp.Backend.Domain;
using LearningApp.Backend.Infrastructure;
using Microsoft.AspNetCore.Identity.UI.Services;
using MySqlConnector;
using System.Diagnostics;
using System.Runtime.InteropServices.Java;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using static LearningApp.Backend.Infrastructure.DatabaseClient;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

String cwd = Directory.GetCurrentDirectory();
String dbInfo = Path.Combine(cwd,"..","Secrets", "LearningApp.Backend","dbinfo.json"); //cross plattform path combination
String config = Path.Combine(cwd, "..", "Secrets", "LearningApp.Backend", "config.json");

Func<String> sayHello = () => "Hello World";
Func<int,int,int> addFromHttp = (x,y) => x + y; //Delegate returning type of last item in header having asigned a lambda

// Acutal endpoints, having handlers assigned to them
app.MapGet("/add/{x}/{y}", addFromHttp); //ASP.NET checks and assigns arguments to the handler
// Lambda functions as handlers: "() here goes a function, returning => this"
app.MapGet("/hello", () => "hello from GET");
app.MapPost("/hello", sayHello);
//HttpRequest Properties:
/*  Property        Contains
 *  
 *  Method	        HTTP method
 *  Path	        Requested path
 *  Headers	        Request headers
 *  ContentType	    Body's content type
 *  ContentLength	Body's length, if known
 *  Body	        Body as a Stream //System.IOStream
*/

app.MapPost("/message", async (HttpRequest request) => //  HttpRequest is also provided by ASP.NET
{   
    // using here is not an import, but ensures the object is disposed of once it's scope ends
    // i'm just using you until i don't need you anymore :(
    using StreamReader reader = new StreamReader(request.Body, leaveOpen: true); // Allows progressive reads until the stream is exhausted
    // Await allows the function to literally wait for the operation to complete,
    // During suspension it doesn't occupy the thread
    String content = await reader.ReadToEndAsync();

    return $"Method :{request.Method}\n" +
           $"Path: {request.Path}\n" +
           $"Content-Type: {request.ContentType}\n" +
           $"Content: {content}"; // String in String, i just like it that way
});

// ASP.NET Core deserializes the JSON request body
// and binds the resulting object to the handler parameter.
// Handler provided as lambda
app.MapPost("/jsonmsg", (JsonCtrls.JsonMessage msg) => 
{
    // ASP.NET Core serializes the returned object
    // into the JSON response body.
    return new JsonCtrls.JsonMessage( 
        content: $"S: {msg.Sender}, C: {msg.Content}"
    );
});

////////////////////////////////////////////////

app.MapGet("/dbtest", async () =>
{
    try
    {
        DatabaseClient databaseClient = new DatabaseClient(sOnly: false);
        databaseClient.ConnectionParams = await JsonCtrls.ReadJsonFromFileStream<DatabaseClient.ConnParams>(dbInfo);
        using MySqlConnection connection = await databaseClient.ConnectAsync();
        return $"CWD: {cwd}\n{connection.Database.ToString()}\n{connection.State.ToString()}";
    }
    catch (Exception ex)
    {
        return ex.Message;
    }
});

app.MapGet("/cp", async () =>
{
    Tokenizer t = new();    

    t = JsonCtrls.ReadJsonFromFile<Tokenizer>(config);

    StringBuilder result = new();
    result.AppendLine(dbInfo);
    result.AppendJoin("\n",JsonCtrls.JsonTraining(dbInfo));
    result.Append(config);
    result.AppendJoin("\n",JsonCtrls.JsonTraining(config));
    result.AppendLine($"asD::: {t.Key}");
    return result.ToString();
});



////////////////////////////////////////////////
app.MapGet("/key", () =>
{
    DisplayStatusMessage(Operation.Account, message: AuthenticationService.generateSecurityKey());
    return Results.NotFound();
});

List<String> getFilesRecurse(String dir, String fileType = "*.*")
{
    List <String> result = new List<String>();

    foreach (String f in Directory.GetFiles(dir, fileType))
        result.Add(f);

    foreach (String d in Directory.GetDirectories(dir))
    {
        result.AddRange(getFilesRecurse(d, fileType));
    }

    return result;
}

app.MapGet("/json", () =>
{
    String sResult = "";
    List<String> fResult = new List<string>();
    List<String> lResult = new List<string> {"File list: \n"};
    
    fResult.AddRange(getFilesRecurse(cwd, "*.json"));
    lResult.AddRange(fResult);

    lResult.Add("\nFile contents: \n");

    foreach (String f in fResult)
    {
        lResult.Add($"\nFile contents of {f}: \n");
        lResult.AddRange(JsonCtrls.JsonTraining(f));
    }

    for (int i = 0;i < lResult.Count;i++)
        sResult += $"{lResult[i]}\n";

    return sResult;
});

app.MapGet("/quest", () =>
{
    List<Question> lResult = new List<Question>();
    String report = "";
    StringBuilder sbResult = new StringBuilder();

    Stopwatch sw = Stopwatch.StartNew();
    foreach (String filename in getFilesRecurse(Path.Combine(cwd, "Resources", "fiae_questions")))
    {
        List<Question> cResult = JsonCtrls.JsonTrainingEx(filename, out report);
        lResult.AddRange(cResult);

        sbResult.Append($"{filename}\n{report}\n\n");
        for (int i = 0; i < cResult.Count; i++)
            sbResult.Append($"{cResult[i].ToString()}\n");
    }
    sw.Stop();
    sbResult.Insert(0,$"Operation time: {sw.Elapsed.ToString()}\n\n");
    return sbResult.ToString();
});

app.MapGet("sql2", async () =>
{
    StringBuilder report = new StringBuilder();
    try
    {        

        DatabaseClient databaseClient = new DatabaseClient();
        databaseClient.OnStatusMessagePublished += DisplayStatusMessage;

        Category category = new Category(-1, "Lernfeld 02");
        List<Answer> answers = new List<Answer>
        {
            new Answer("asd", false),
            new Answer("Autos", false),
            new Answer("Ford", true),
            new Answer("Pferd", true)
        };

        Question _question = new Question("asd2", category, answers);

        Question question = JsonCtrls.DeepCopy(_question);

        databaseClient.ConnectionParams = await JsonCtrls.ReadJsonFromFileStream<DatabaseClient.ConnParams>(dbInfo);
        await databaseClient.InsertQuestionModelAsync(question);

        report.AppendLine($"Cat-ID: {question.Category.ID}");
        report.AppendLine($"Cat-Caption: {question.Category.ID}");
        report.AppendLine($"    Question-ID: {question.ID}");
        report.AppendLine($"    Question-Caption: {question.ID}");
        foreach (Answer answer in question.Answers)
        {
            report.AppendLine($"        Answer-ID: {answer.ID}");
            report.AppendLine($"        Answer-Caption: {answer.Caption}");
        }
        return Results.Text($"{report}", statusCode: 200);
    }
    catch (Exception ex)
    {
        return Results.Text(ex.Message, statusCode: 500);
    }
});

app.MapGet("/jsonsql", async () =>
{
    List<Question> questions = new List<Question>();
    String fileReport = "";
    StringBuilder report = new StringBuilder();
    Stopwatch sw = Stopwatch.StartNew();


    DatabaseClient databaseClient = new DatabaseClient();
    databaseClient.OnStatusMessagePublished += DisplayStatusMessage;
        
    foreach (String filename in getFilesRecurse(Path.Combine(cwd, "Resources", "fiae_questions")))
    {
        List<Question> questionsFile = JsonCtrls.JsonTrainingEx(filename, out fileReport);
        questions.AddRange(questionsFile);
        report.Append($"{filename}\n{fileReport}\n\n");
    }

    try
    {
        foreach (Question question in questions)
        {
            databaseClient.ConnectionParams = await JsonCtrls.ReadJsonFromFileStream<DatabaseClient.ConnParams>(dbInfo);

            await databaseClient.InsertQuestionModelAsync(question);

            report.AppendLine($"Cat-ID: {question?.Category?.ID}");
            report.AppendLine($"Cat-Caption: {question?.Category?.Caption}");
            report.AppendLine($"    Question-ID: {question?.ID}");
            report.AppendLine($"    Question-Caption: {question?.Caption}");
            foreach (Answer answer in question.Answers)
            {
                report.AppendLine($"        Answer-ID: {answer.ID}");
                report.AppendLine($"        Answer-Caption: {answer.Caption}");
                report.AppendLine($"        Answer-Value: {answer.IsCorrect}");
            }
        }
    }
    catch (Exception ex)
    {
        report.AppendLine($"[Problem]: {ex.Message}");
    }

    sw.Stop();
    report.Insert(0, $"Operation time: {sw.Elapsed.ToString()}\n\n");
    return report.ToString();
});

app.MapGet("/readtest", async () =>
{
    List<Question> questions = new List<Question>();
    String fileReport = "";
    StringBuilder report = new StringBuilder();
    Stopwatch sw = Stopwatch.StartNew();


    DatabaseClient databaseClient = new DatabaseClient();
    databaseClient.OnStatusMessagePublished += DisplayStatusMessage;    

    try
    {
        databaseClient.ConnectionParams = await JsonCtrls.ReadJsonFromFileStream<DatabaseClient.ConnParams>(dbInfo);
        questions = await databaseClient.QuestionFromDatabase();
        
        report.AppendLine($"List-Count: {questions.Count}\n");
        foreach (Question question in questions)
        {        
            report.AppendLine($"Cat-ID: {question?.Category?.ID}");
            report.AppendLine($"Cat-Caption: {question?.Category?.Caption}");
            report.AppendLine($"    Question-ID: {question?.ID}");
            report.AppendLine($"    Question-Caption: {question?.Caption}");
            foreach (Answer answer in question.Answers)
            {
                report.AppendLine($"        Answer-ID: {answer.ID}");
                report.AppendLine($"        Answer-Caption: {answer.Caption}");
                report.AppendLine($"        Answer-Value: {answer.IsCorrect}");
            }
            report.AppendLine("");
        }
    }
    catch (Exception ex)
    {
        report.AppendLine($"[Problem]: {ex.Message}");
    }

    sw.Stop();
    report.Insert(0, $"Operation time: {sw.Elapsed.ToString()}\n");
    return report.ToString();
});

/////////////////////////////////////////// USER CONTROL /////////////////////////////////////////////////////////
app.MapPost("/register", async (/*UserCtrls.RegistrationRequest regRequest*/) =>
{
    StringBuilder report = new ();

    DatabaseClient databaseClient = new DatabaseClient();
    databaseClient.OnStatusMessagePublished += DisplayStatusMessage;

    databaseClient.ConnectionParams = await JsonCtrls.ReadJsonFromFileStream<DatabaseClient.ConnParams>(dbInfo);

    UserCtrls.RegistrationRequest regRequest = new UserCtrls.RegistrationRequest()
    {
        Name = "Son Goku",
        EMail = "Son.Goku@gmail.com",
        Password = "Password1234"
    };
    AuthenticationService authService = new();
    
       
    report.AppendLine($"{(await databaseClient.InsertUserAsync(authService.RequestToUser(regRequest)) != null ? "Registration Successful" : "Registration failed")}");
    authService.AuthenticateUser(authService.RequestToUser(regRequest), "Password1234");
    return report.ToString();
});

app.MapPost("/login", async () =>
{
    UserCtrls.User? user = new("Son Goku", "Son.Goku@gmail.com");
     
    StringBuilder report = new($"Hello {user.Name}, trying to log you in.\n");
    DisplayStatusMessage(Operation.Account, message: $"Login request: {user.Name}, {user.EMail}");

    try
    {
        AuthenticationService authService = new();
        DatabaseClient databaseClient = new DatabaseClient();
        databaseClient.ConnectionParams = await JsonCtrls.ReadJsonFromFileStream<DatabaseClient.ConnParams>(dbInfo);
        databaseClient.OnStatusMessagePublished += DisplayStatusMessage;

        user = await databaseClient.FetchUserAsync(user);
        if ((user != null) && authService.AuthenticateUser(user, "Password1234"))
        {
            DisplayStatusMessage(Operation.Account, message: "Login successful");
            report.AppendLine("Login successful");
            return report.ToString();
        }

        if (user != null) DisplayStatusMessage(Operation.AccountError, message: "Failed: Invalid password");
        report.AppendLine("Something went wrong logging you in");
        return report.ToString();
    }
    catch (Exception ex)
    {
        DisplayStatusMessage(Operation.AccountError, message: $"{ex.Message}");
        report.AppendLine("Something went wrong logging you in");
        return report.ToString();
    }    
});


void DisplayStatusMessage(Operation operation, IDbEntry? entry=null, int? id = null, String message="")
{
    switch(operation)
    {
        case Operation.Validate:
            Console.Write($"[{operation}]: ");

            Console.ForegroundColor = entry?.IsValidEntry ?? false
                ? ConsoleColor.Green
                : ConsoleColor.Red;

            Console.WriteLine(message + entry?.StatusText);
            Console.ResetColor();
            break;

        case Operation.GetID:
            bool isFound = id != null;

            Console.Write($"[{operation}]: ");

            Console.ForegroundColor = isFound
                ? ConsoleColor.Green
                : ConsoleColor.Yellow;

            String status = isFound
                ? $"found at ID: {id}"
                : "not found";

            Console.WriteLine(entry != null
                ? $"{entry} {entry?.Caption} {status}"
                : "ID not found"
            );

            Console.ResetColor();
            break;

        case Operation.Transaction:
        case Operation.Account:
            Console.Write($"[{operation}]: ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(message);
            Console.ResetColor();
            break;

        case Operation.TransactionError:
        case Operation.AccountError:
            Console.Write($"[{operation}]: ");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
            break;

        case Operation.DbRead:
            Console.Write($"[{operation}]: ");

            bool readError = id == null;

            Console.ForegroundColor = readError
                ? ConsoleColor.Red
                : ConsoleColor.Yellow;

            Console.WriteLine(entry == null
                ? message
                : "Read : ");

            Console.ResetColor();
            break;
    }
}

app.Run();