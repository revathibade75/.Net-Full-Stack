
using System;
using System.Collections.Generic;

using HttpResponseHandler.Models;
using HttpResponseHandler.Exceptions.Base;
using HttpResponseHandler.Exceptions.ClientErrors;
using HttpResponseHandler.Exceptions.ServerErrors;
using HttpResponseHandler.Exceptions.Redirection;

namespace HttpResponseHandler.Services
{
    public class HttpResponseService
    {
        // Request URL
        private readonly string requestUrl = "/api/profile";

        // Static counters
        private static int totalRequests = 0;
        private static int successfulResponses = 0;
        private static int redirectionResponses = 0;
        private static int clientErrors = 0;
        private static int serverErrors = 0;

        // Request history
        private static List<string> requestHistory = new List<string>();

        // ==========================================
        // 1. HANDLE HTTP RESPONSES
        // ==========================================

        public ApiResponse HandleResponse(int statusCode)
        {
            switch (statusCode)
            {
                // SUCCESSFUL RESPONSES

                case 200:
                    return CreateResponse(
                        200, "OK",
                        "Request processed successfully.",
                        new { User = "Revathi", Role = "Student" });

                case 201:
                    return CreateResponse(
                        201, "Created",
                        "Resource created successfully.",
                        new { Id = 101 });

                case 202:
                    return CreateResponse(
                        202, "Accepted",
                        "Request accepted for processing.",
                        null);

                case 204:
                    return CreateResponse(
                        204, "No Content",
                        "Request completed successfully.",
                        null);

                // REDIRECTION RESPONSES

                case 301:
                    throw new MovedPermanentlyException(
                        requestUrl, "/api/v2/profile");

                case 302:
                    throw new FoundRedirectException(
                        requestUrl, "/api/new-profile");

                case 303:
                    throw new SeeOtherException(
                        requestUrl, "/api/result");

                case 304:
                    return CreateResponse(
                        304, "Not Modified",
                        "Cached resource has not changed.",
                        "Previously cached response");

                case 307:
                    throw new TemporaryRedirectException(
                        requestUrl, "/api/temp-profile");

                case 308:
                    throw new PermanentRedirectException(
                        requestUrl, "/api/v2/profile");

                // CLIENT-SIDE ERRORS

                case 400:
                    throw new BadRequestException(requestUrl);

                case 401:
                    throw new UnauthorizedException(requestUrl);

                case 403:
                    throw new ForbiddenException(requestUrl);

                case 404:
                    throw new NotFoundException(requestUrl);

                case 405:
                    throw new MethodNotAllowedException(requestUrl);

                case 408:
                    throw new RequestTimeoutException(requestUrl);

                case 409:
                    throw new ConflictException(requestUrl);

                case 422:
                    throw new UnprocessableContentException(requestUrl);

                case 429:
                    throw new TooManyRequestsException(requestUrl);

                // SERVER-SIDE ERRORS

                case 500:
                    throw new InternalServerErrorException(requestUrl);

                case 501:
                    throw new HttpResponseHandler.Exceptions.ServerErrors.NotImplementedException(requestUrl);

                case 502:
                    throw new BadGatewayException(requestUrl);

                case 503:
                    throw new ServiceUnavailableException(requestUrl);

                case 504:
                    throw new GatewayTimeoutException(requestUrl);

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(statusCode),
                        "Unsupported HTTP status code.");
            }
        }

        // ==========================================
        // 2. PROCESS REQUEST
        // ==========================================

        public ApiResponse ProcessRequest(int statusCode)
        {
            Console.WriteLine("\nProcessing HTTP Request...");

            try
            {
                ApiResponse response = HandleResponse(statusCode);

                if (statusCode >= 200 && statusCode < 300)
                {
                    successfulResponses++;
                }
                else if (statusCode >= 300 && statusCode < 400)
                {
                    redirectionResponses++;
                }

                requestHistory.Add(
                    $"{DateTime.Now} | {statusCode} | {response.StatusName} | Success"
                );

                return response;
            }
            catch (HttpResponseException ex)
            {
                if (ex.StatusCode >= 300 && ex.StatusCode < 400)
                {
                    redirectionResponses++;
                }
                else if (ex.StatusCode >= 400 && ex.StatusCode < 500)
                {
                    clientErrors++;
                }
                else if (ex.StatusCode >= 500 && ex.StatusCode < 600)
                {
                    serverErrors++;
                }

                requestHistory.Add(
                    $"{DateTime.Now} | {ex.StatusCode} | {ex.StatusName} | Failed"
                );

                throw;
            }
            catch
            {
                requestHistory.Add(
                    $"{DateTime.Now} | {statusCode} | Unsupported | Failed"
                );

                throw;
            }
            finally
            {
                totalRequests++;

                Console.WriteLine("\nRequest execution completed.");
                Console.WriteLine(
                    $"Request execution timestamp: {DateTime.Now}");

                Console.WriteLine(
                    $"Total processed requests: {totalRequests}");
            }
        }

        // ==========================================
        // 3. VALIDATE REQUEST
        // ==========================================

        public void ValidateRequest(bool isValid = true)
        {
            if (!isValid)
            {
                throw new BadRequestException(requestUrl);
            }

            Console.WriteLine("Request validation successful.");
        }

        // ==========================================
        // 4. AUTHENTICATE USER
        // ==========================================

        public void AuthenticateUser(bool hasToken = true)
        {
            if (!hasToken)
            {
                throw new UnauthorizedException(requestUrl);
            }

            Console.WriteLine("User authentication successful.");
        }

        // ==========================================
        // 5. AUTHORIZE USER
        // ==========================================

        public void AuthorizeUser(bool hasPermission = true)
        {
            if (!hasPermission)
            {
                throw new ForbiddenException(
                    "/api/admin/dashboard");
            }

            Console.WriteLine("User authorization successful.");
        }

        // ==========================================
        // 6. FIND RESOURCE
        // ==========================================

        public void FindResource(bool resourceExists = true)
        {
            if (!resourceExists)
            {
                throw new NotFoundException(requestUrl);
            }

            Console.WriteLine("Requested resource found.");
        }

        // ==========================================
        // 7. REDIRECT REQUEST
        // ==========================================

        public void RedirectRequest()
        {
            throw new MovedPermanentlyException(
                requestUrl,
                "/api/v2/profile");
        }

        // ==========================================
        // 8. DISPLAY RESPONSE
        // ==========================================

        public void DisplayResponse(ApiResponse response)
        {
            Console.WriteLine("\n========== HTTP RESPONSE ==========");

            Console.WriteLine($"Request URL : {requestUrl}");
            Console.WriteLine($"Status Code : {response.StatusCode}");
            Console.WriteLine($"Status Name : {response.StatusName}");
            Console.WriteLine($"Message     : {response.Message}");
            Console.WriteLine($"Data        : {response.Data ?? "null"}");
            Console.WriteLine($"Timestamp   : {response.Timestamp}");
        }

        // ==========================================
        // 9. GET RESPONSE STATISTICS
        // ==========================================

        public (
            int TotalRequests,
            int SuccessfulResponses,
            int RedirectionResponses,
            int ClientSideErrors,
            int ServerSideErrors
        ) GetResponseStatistics()
        {
            return (
                totalRequests,
                successfulResponses,
                redirectionResponses,
                clientErrors,
                serverErrors
            );
        }

        // ==========================================
        // 10. DISPLAY REQUEST HISTORY
        // ==========================================

        public void DisplayRequestHistory()
        {
            Console.WriteLine("\n========== REQUEST HISTORY ==========");

            if (requestHistory.Count == 0)
            {
                Console.WriteLine("No request history available.");
                return;
            }

            foreach (string request in requestHistory)
            {
                Console.WriteLine(request);
            }
        }

        // ==========================================
        // 11. DISPLAY RESPONSE STATISTICS
        // ==========================================

        public void DisplayStatistics()
        {
            var stats = GetResponseStatistics();

            Console.WriteLine("\n========== RESPONSE STATISTICS ==========");

            Console.WriteLine(
                $"Total Requests          : {stats.TotalRequests}");

            Console.WriteLine(
                $"Successful Responses    : {stats.SuccessfulResponses}");

            Console.WriteLine(
                $"Redirection Responses   : {stats.RedirectionResponses}");

            Console.WriteLine(
                $"Client-Side Errors      : {stats.ClientSideErrors}");

            Console.WriteLine(
                $"Server-Side Errors      : {stats.ServerSideErrors}");
        }

        // ==========================================
        // 12. CREATE API RESPONSE
        // ==========================================

        private ApiResponse CreateResponse(
            int code,
            string name,
            string message,
            object? data)
        {
            return new ApiResponse(
                code,
                name,
                message,
                data,
                DateTime.Now
            );
        }
    }
}
