using Google.GenAI;
using Google.GenAI.Types;
using MCPFunctionApp.Models;
using MCPFunctionApp.Services;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

namespace MCPFunctionApp
{
    public class AiCrudFunction
    {
        private readonly ILogger _logger;
        private readonly StudentApiService _studentApi;
        private readonly string _apiKey;

        public AiCrudFunction(ILoggerFactory loggerFactory, StudentApiService studentApi)
        {
            _logger = loggerFactory.CreateLogger<AiCrudFunction>();
            _studentApi = studentApi;
            _apiKey = System.Environment.GetEnvironmentVariable("GEMINI_API_KEY") ?? string.Empty;
        }

        [Function("AiCrudFunction")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequestData req)
        {
            _logger.LogInformation("Processing Gemini request with multi-turn interactive chat tool loop.");

            // 1. Extract JWT Token from Authorization Header or Query string
            string jwt = string.Empty;
            if (req.Headers.TryGetValues("Authorization", out var authValues))
            {
                var authHeader = authValues.FirstOrDefault();
                if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                {
                    jwt = authHeader.Substring("Bearer ".Length).Trim();
                }
            }

            if (string.IsNullOrEmpty(jwt))
            {
                jwt = req.Query["jwt"] ?? string.Empty;
            }

            // 2. Read prompt from query string
            string prompt = req.Query["q"] ?? "";
            _logger.LogInformation("The prompt is: " + prompt);

            try
            {
                // Initialize the official Google GenAI Client
                var client = new Client(apiKey: _apiKey);

                // Define function declarations for all CRUD actions (Kept fully intact)
                var listTool = new FunctionDeclaration
                {
                    Name = "ListStudents",
                    Description = "Retrieves a paginated and searchable list of students.",
                    Parameters = new Schema
                    {
                        Type = Google.GenAI.Types.Type.Object,
                        Properties = new Dictionary<string, Schema>
                        {
                            { "pageNumber", new Schema { Type = Google.GenAI.Types.Type.Integer, Description = "Page number for pagination" } },
                            { "pageSize", new Schema { Type = Google.GenAI.Types.Type.Integer, Description = "Number of items per page" } },
                            { "searchQuery", new Schema { Type = Google.GenAI.Types.Type.String, Description = "Optional search query to filter students by Card ID, Name, Father, or Mother" } }
                        },
                        Required = new List<string>()
                    }
                };

                var getByIdTool = new FunctionDeclaration
                {
                    Name = "GetStudentById",
                    Description = "Retrieves a specific student record by their unique integer ID.",
                    Parameters = new Schema
                    {
                        Type = Google.GenAI.Types.Type.Object,
                        Properties = new Dictionary<string, Schema>
                        {
                            { "id", new Schema { Type = Google.GenAI.Types.Type.Integer, Description = "The unique ID of the student." } }
                        },
                        Required = new List<string> { "id" }
                    }
                };

                var createTool = new FunctionDeclaration
                {
                    Name = "CreateStudent",
                    Description = "Creates a new student record with Card ID, Name, Father's name, Mother's name, and Date of Birth.",
                    Parameters = new Schema
                    {
                        Type = Google.GenAI.Types.Type.Object,
                        Properties = new Dictionary<string, Schema>
                        {
                            { "studetCardID", new Schema { Type = Google.GenAI.Types.Type.String, Description = "Student Card ID" } },
                            { "name", new Schema { Type = Google.GenAI.Types.Type.String, Description = "Student full name" } },
                            { "father", new Schema { Type = Google.GenAI.Types.Type.String, Description = "Father's name" } },
                            { "mother", new Schema { Type = Google.GenAI.Types.Type.String, Description = "Mother's name" } },
                            { "dob", new Schema { Type = Google.GenAI.Types.Type.String, Description = "Date of Birth in YYYY-MM-DD format" } }
                        },
                        Required = new List<string> { "studetCardID", "name", "dob" }
                    }
                };

                var updateTool = new FunctionDeclaration
                {
                    Name = "UpdateStudent",
                    Description = "Updates an existing student's details by their unique ID.",
                    Parameters = new Schema
                    {
                        Type = Google.GenAI.Types.Type.Object,
                        Properties = new Dictionary<string, Schema>
                        {
                            { "id", new Schema { Type = Google.GenAI.Types.Type.Integer, Description = "The ID of the student to update" } },
                            { "studetCardID", new Schema { Type = Google.GenAI.Types.Type.String, Description = "Student Card ID" } },
                            { "name", new Schema { Type = Google.GenAI.Types.Type.String, Description = "Updated student name" } },
                            { "father", new Schema { Type = Google.GenAI.Types.Type.String, Description = "Updated father's name" } },
                            { "mother", new Schema { Type = Google.GenAI.Types.Type.String, Description = "Updated mother's name" } },
                            { "dob", new Schema { Type = Google.GenAI.Types.Type.String, Description = "Date of Birth in YYYY-MM-DD format" } }
                        },
                        Required = new List<string> { "id", "studetCardID", "name", "dob" }
                    }
                };

                var deleteTool = new FunctionDeclaration
                {
                    Name = "DeleteStudent",
                    Description = "Deletes a student record permanently by their unique integer ID.",
                    Parameters = new Schema
                    {
                        Type = Google.GenAI.Types.Type.Object,
                        Properties = new Dictionary<string, Schema>
                        {
                            { "id", new Schema { Type = Google.GenAI.Types.Type.Integer, Description = "The ID of the student to delete" } }
                        },
                        Required = new List<string> { "id" }
                    }
                };

                var toolsList = new List<Tool>
                {
                    new Tool { FunctionDeclarations = new List<FunctionDeclaration> { listTool, getByIdTool, createTool, updateTool, deleteTool } }
                };

                var config = new GenerateContentConfig
                {
                    Tools = toolsList
                };

                // Maintain a rolling history of conversation contents for multi-turn chat interaction
                var contents = new List<Content>
                {
                    new Content
                    {
                        Role = "user",
                        Parts = new List<Part> { new Part { Text = prompt } }
                    }
                };

                List<string> aiReply = new List<string>();
                int maxIterations = 5; // Safety guard against infinite loops

                // Chat-based interactive loop
                while (maxIterations > 0)
                {
                    maxIterations--;

                    var responseContent = await client.Models.GenerateContentAsync(
                        model: "gemini-3.1-flash-lite", // Using a stable model supporting multi-turn tool calling
                        contents: contents,
                        config: config
                    );

                    // If model outputs text directly without tool calls, we capture it and exit loop
                    if (responseContent.FunctionCalls == null || !responseContent.FunctionCalls.Any())
                    {
                        if (!string.IsNullOrEmpty(responseContent.Text))
                        {
                            aiReply.Add(responseContent.Text);
                        }
                        break;
                    }

                    // Append the model's message containing function calls to conversation history
                    if (responseContent.Candidates?.FirstOrDefault()?.Content != null)
                    {
                        contents.Add(responseContent.Candidates.First().Content);
                    }

                    // Execute each triggered tool call
                    foreach (var functionCall in responseContent.FunctionCalls)
                    {
                        _logger.LogInformation($"Gemini triggered tool in chat loop: {functionCall.Name}");
                        string toolResult = string.Empty;
                        var args = functionCall.Args ?? new Dictionary<string, object>();

                        if (functionCall.Name == "ListStudents")
                        {
                            int pageNumber = 1;
                            int pageSize = 10;
                            string? searchQuery = null;

                            if (args.TryGetValue("pageNumber", out var pnObj) && pnObj != null)
                            {
                                if (pnObj is JsonElement je1 && je1.ValueKind == JsonValueKind.Number) pageNumber = je1.GetInt32();
                                else int.TryParse(pnObj.ToString(), out pageNumber);
                            }

                            if (args.TryGetValue("pageSize", out var psObj) && psObj != null)
                            {
                                if (psObj is JsonElement je2 && je2.ValueKind == JsonValueKind.Number) pageSize = je2.GetInt32();
                                else int.TryParse(psObj.ToString(), out pageSize);
                            }

                            if (args.TryGetValue("searchQuery", out var sqObj) && sqObj != null)
                            {
                                searchQuery = sqObj.ToString();
                            }

                            toolResult = _studentApi.ListStudents(jwt, pageNumber, pageSize, searchQuery);
                        }
                        else if (functionCall.Name == "GetStudentById")
                        {
                            int id = 0;
                            if (args.TryGetValue("id", out var idObj) && idObj != null)
                            {
                                if (idObj is JsonElement je && je.ValueKind == JsonValueKind.Number) id = je.GetInt32();
                                else int.TryParse(idObj.ToString(), out id);
                            }

                            toolResult = _studentApi.GetStudentById(jwt, id);
                        }
                        else if (functionCall.Name == "CreateStudent")
                        {
                            string dobStr = args.TryGetValue("dob", out var dobObj) ? dobObj?.ToString() ?? "" : "";
                            DateTime.TryParse(dobStr, out DateTime parsedDob);

                            var student = new Student
                            {
                                StudetCardID = args.TryGetValue("studetCardID", out var scObj) ? scObj?.ToString() ?? "" : "",
                                Name = args.TryGetValue("name", out var nameObj) ? nameObj?.ToString() ?? "" : "",
                                Father = args.TryGetValue("father", out var fatObj) ? fatObj?.ToString() ?? "" : "",
                                Mother = args.TryGetValue("mother", out var motObj) ? motObj?.ToString() ?? "" : "",
                                DOB = parsedDob
                            };
                            toolResult = _studentApi.CreateStudent(jwt, student);
                        }
                        else if (functionCall.Name == "UpdateStudent")
                        {
                            int id = 0;
                            if (args.TryGetValue("id", out var idObj) && idObj != null)
                            {
                                if (idObj is JsonElement je && je.ValueKind == JsonValueKind.Number) id = je.GetInt32();
                                else int.TryParse(idObj.ToString(), out id);
                            }

                            string dobStr = args.TryGetValue("dob", out var dobObj) ? dobObj?.ToString() ?? "" : "";
                            DateTime.TryParse(dobStr, out DateTime parsedDob);

                            var student = new Student
                            {
                                Id = id,
                                StudetCardID = args.TryGetValue("studetCardID", out var scObj) ? scObj?.ToString() ?? "" : "",
                                Name = args.TryGetValue("name", out var nameObj) ? nameObj?.ToString() ?? "" : "",
                                Father = args.TryGetValue("father", out var fatObj) ? fatObj?.ToString() ?? "" : "",
                                Mother = args.TryGetValue("mother", out var motObj) ? motObj?.ToString() ?? "" : "",
                                DOB = parsedDob
                            };
                            toolResult = _studentApi.UpdateStudent(jwt, student);
                        }
                        else if (functionCall.Name == "DeleteStudent")
                        {
                            int id = 0;
                            if (args.TryGetValue("id", out var idObj) && idObj != null)
                            {
                                if (idObj is JsonElement je && je.ValueKind == JsonValueKind.Number) id = je.GetInt32();
                                else int.TryParse(idObj.ToString(), out id);
                            }

                            toolResult = _studentApi.DeleteStudent(jwt, id);
                        }

                        aiReply.Add(toolResult);

                        // Feed the tool output back into the conversation history so Gemini can evaluate it and proceed
                        contents.Add(new Content
                        {
                            Role = "user",
                            Parts = new List<Part>
                            {
                                new Part
                                {
                                    FunctionResponse = new FunctionResponse
                                    {
                                        Name = functionCall.Name,
                                        Response = new Dictionary<string, object> { { "result", toolResult } }
                                    }
                                }
                            }
                        });
                    }
                }

                if (!aiReply.Any())
                {
                    aiReply.Add("Executed successfully.");
                }

                var httpResponse = req.CreateResponse(HttpStatusCode.OK);
                httpResponse.Headers.Add("Content-Type", "application/json; charset=utf-8");

                await httpResponse.WriteStringAsync(JsonSerializer.Serialize(new
                {
                    query = prompt,
                    result = aiReply
                }));

                return httpResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing request");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync($"Error: {ex.Message}");
                return errorResponse;
            }
        }
    }
}