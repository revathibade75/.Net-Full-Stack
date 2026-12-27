
using System;

using HttpResponseHandler.Services;
using HttpResponseHandler.Models;
using HttpResponseHandler.Exceptions.Base;
using HttpResponseHandler.Exceptions.ClientErrors;
using HttpResponseHandler.Exceptions.ServerErrors;
using HttpResponseHandler.Exceptions.Redirection;

class Program
{
    static HttpResponseService service = new HttpResponseService();

    static void Main(string[] args)
    {
        int choice;

        do
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("       HTTP RESPONSE HANDLING SYSTEM");
            Console.WriteLine("========================================");

            Console.WriteLine("1. Simulate Successful Response");
            Console.WriteLine("2. Simulate Redirection Response");
            Console.WriteLine("3. Simulate Client-Side Error");
            Console.WriteLine("4. Simulate Server-Side Error");
            Console.WriteLine("5. Enter Custom HTTP Status Code");
            Console.WriteLine("6. Display Request History");
            Console.WriteLine("7. Display Response Statistics");
            Console.WriteLine("8. Exit");

            Console.Write("\nEnter your choice: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Please enter a valid number.");
                continue;
            }

            try
            {
                switch (choice)
                {
                    case 1:
                        SelectAndProcessStatus(
                            "SUCCESSFUL RESPONSES",
                            new int[] { 200, 201, 202, 204 });
                        break;

                    case 2:
                        SelectAndProcessStatus(
                            "REDIRECTION RESPONSES",
                            new int[] { 301, 302, 303, 304, 307, 308 });
                        break;

                    case 3:
                        SelectAndProcessStatus(
                            "CLIENT-SIDE ERRORS",
                            new int[] { 400, 401, 403, 404, 405, 408, 409, 422, 429 });
                        break;

                    case 4:
                        SelectAndProcessStatus(
                            "SERVER-SIDE ERRORS",
                            new int[] { 500, 501, 502, 503, 504 });
                        break;

                    case 5:
                        Console.Write("\nEnter HTTP Status Code: ");

                        if (int.TryParse(Console.ReadLine(), out int code))
                        {
                            ProcessHttpRequest(code);
                        }
                        else
                        {
                            Console.WriteLine("Invalid status code.");
                        }
                        break;

                    case 6:
                        service.DisplayRequestHistory();
                        break;

                    case 7:
                        service.DisplayStatistics();
                        break;

                    case 8:
                        Console.WriteLine("\nThank you for using the application!");
                        break;

                    default:
                        Console.WriteLine("Invalid menu choice. Try again.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Application Error: {ex.Message}");
            }

        } while (choice != 8);
    }

    // ==========================================
    // STATUS CODE SELECTION
    // ==========================================

    static void SelectAndProcessStatus(string title, int[] codes)
    {
        Console.WriteLine($"\n========== {title} ==========");

        Console.WriteLine("Available HTTP Status Codes:");

        foreach (int code in codes)
        {
            Console.WriteLine(code);
        }

        Console.Write("\nEnter Status Code: ");

        if (!int.TryParse(Console.ReadLine(), out int statusCode))
        {
            Console.WriteLine("Invalid status code.");
            return;
        }

        bool validCode = Array.Exists(
            codes,
            code => code == statusCode);

        if (!validCode)
        {
            Console.WriteLine("Please select a code from the displayed category.");
            return;
        }

        ProcessHttpRequest(statusCode);
    }

    // ==========================================
    // PROCESS HTTP REQUEST
    // ==========================================

    static void ProcessHttpRequest(int statusCode)
    {
        try
        {
            ApiResponse response = service.ProcessRequest(statusCode);

            service.DisplayResponse(response);
        }

        // AUTHENTICATION ERROR - 401
        catch (UnauthorizedException ex) when (ex.StatusCode == 401)
        {
            DisplayCustomException(ex);
            Console.WriteLine("Authentication Filter: Access denied.");
        }

        // RATE LIMIT ERROR - 429
        catch (TooManyRequestsException ex) when (ex.StatusCode == 429)
        {
            DisplayCustomException(ex);
            Console.WriteLine("Rate Limit Filter: Too many requests.");
        }

        // TEMPORARY SERVER FAILURE - 503
        catch (ServiceUnavailableException ex) when (ex.StatusCode == 503)
        {
            DisplayCustomException(ex);
            Console.WriteLine("Server Filter: Temporary server failure.");
        }

        // GATEWAY TIMEOUT - 504
        catch (GatewayTimeoutException ex) when (ex.StatusCode == 504)
        {
            DisplayCustomException(ex);
            Console.WriteLine("Gateway Filter: Request timed out.");
        }

        // OTHER SPECIFIC CLIENT EXCEPTIONS
        catch (BadRequestException ex)
        {
            DisplayCustomException(ex);
        }

        catch (ForbiddenException ex)
        {
            DisplayCustomException(ex);
        }

        catch (NotFoundException ex)
        {
            DisplayCustomException(ex);
        }

        catch (MethodNotAllowedException ex)
        {
            DisplayCustomException(ex);
        }

        catch (RequestTimeoutException ex)
        {
            DisplayCustomException(ex);
        }

        catch (ConflictException ex)
        {
            DisplayCustomException(ex);
        }

        catch (UnprocessableContentException ex)
        {
            DisplayCustomException(ex);
        }

        // REDIRECTION EXCEPTIONS
        catch (RedirectionException ex)
        {
            DisplayRedirection(ex);
        }

        // CLIENT-SIDE EXCEPTIONS
        catch (ClientErrorException ex)
        {
            DisplayCustomException(ex);
        }

        // SERVER-SIDE EXCEPTIONS
        catch (ServerErrorException ex)
        {
            DisplayCustomException(ex);
        }

        // BASE HTTP EXCEPTION
        catch (HttpResponseException ex)
        {
            DisplayCustomException(ex);
        }

        // GENERAL EXCEPTION
        catch (Exception ex)
        {
            Console.WriteLine("\n========== GENERAL ERROR ==========");
            Console.WriteLine($"Exception: {ex.GetType().Name}");
            Console.WriteLine($"Message  : {ex.Message}");
        }
    }

    // ==========================================
    // DISPLAY CUSTOM EXCEPTION
    // ==========================================

    static void DisplayCustomException(HttpResponseException ex)
    {
        Console.WriteLine("\n========== HTTP RESPONSE ERROR ==========");

        Console.WriteLine($"Request URL : {ex.RequestUrl}");
        Console.WriteLine($"Status Code : {ex.StatusCode}");
        Console.WriteLine($"Status Name : {ex.StatusName}");
        Console.WriteLine($"Exception   : {ex.GetType().Name}");
        Console.WriteLine($"Message     : {ex.Message}");
        Console.WriteLine($"Timestamp   : {ex.Timestamp}");
    }

    // ==========================================
    // DISPLAY REDIRECTION
    // ==========================================

    static void DisplayRedirection(RedirectionException ex)
    {
        Console.WriteLine("\n========== REDIRECTION RESPONSE ==========");

        Console.WriteLine($"Original URL : {ex.RequestUrl}");
        Console.WriteLine($"Status Code  : {ex.StatusCode}");
        Console.WriteLine($"Status Name  : {ex.StatusName}");
        Console.WriteLine($"Redirect URL : {ex.RedirectUrl}");
        Console.WriteLine($"Message      : {ex.Message}");

        if (ex.StatusCode == 307 || ex.StatusCode == 308)
        {
            Console.WriteLine("HTTP Method  : Preserved");
        }

        Console.WriteLine($"Timestamp    : {ex.Timestamp}");
    }
}
